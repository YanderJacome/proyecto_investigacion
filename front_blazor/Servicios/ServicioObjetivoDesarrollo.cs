using System.Net.Http.Json;
using System.Text.Json;

namespace FrontInvestigacion.Servicios;

public class ServicioObjetivoDesarrollo
{
    private readonly HttpClient _http;

    public ServicioObjetivoDesarrollo(HttpClient http) { _http = http; }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    public class ODS
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";
    }

    public async Task<Resultado<List<ODS>>> ListarAsync()
    {
        try
        {
            var resp = await _http.GetAsync("/api/objetivo_desarrollo_sostenible?limite=1000");
            if (resp.StatusCode == System.Net.HttpStatusCode.NoContent)
                return new(true, new(), new());
            if (!resp.IsSuccessStatusCode) return await Error<List<ODS>>(resp);
            var datos = await resp.Content.ReadFromJsonAsync<Sobre>();
            return new(true, datos?.Datos ?? new(), new());
        }
        catch (HttpRequestException)
        {
            return new(false, null, new() { "El servicio no está disponible. ¿Está arriba la API?" });
        }
    }

    public async Task<Resultado<bool>> CrearAsync(ODS e) => await Post("/api/objetivo_desarrollo_sostenible", e);
    public async Task<Resultado<bool>> ReemplazarAsync(int id, ODS e) => await Put($"/api/objetivo_desarrollo_sostenible/{id}", e);
    public async Task<Resultado<bool>> ActualizarParcialAsync(int id, Dictionary<string, object?> c) => await Patch($"/api/objetivo_desarrollo_sostenible/{id}", c);
    public async Task<Resultado<bool>> EliminarAsync(int id) => await Delete($"/api/objetivo_desarrollo_sostenible/{id}");

    private async Task<Resultado<bool>> Post(string url, object body)
    {
        try { return await SinDatos(await _http.PostAsJsonAsync(url, body)); }
        catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }
    private async Task<Resultado<bool>> Put(string url, object body)
    {
        try { return await SinDatos(await _http.PutAsJsonAsync(url, body)); }
        catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }
    private async Task<Resultado<bool>> Patch(string url, object body)
    {
        try { return await SinDatos(await _http.PatchAsJsonAsync(url, body)); }
        catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }
    private async Task<Resultado<bool>> Delete(string url)
    {
        try { return await SinDatos(await _http.DeleteAsync(url)); }
        catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }
    private async Task<Resultado<bool>> SinDatos(HttpResponseMessage r)
        => r.IsSuccessStatusCode ? new(true, true, new()) : await Error<bool>(r);
    private async Task<Resultado<T>> Error<T>(HttpResponseMessage r)
    {
        try
        {
            var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
            if (doc.RootElement.TryGetProperty("errores", out var errs))
                return new(false, default, errs.EnumerateArray().Select(x => x.GetString() ?? "").ToList());
            var m = doc.RootElement.TryGetProperty("mensaje", out var mm) ? mm.GetString() : "Error";
            var d = doc.RootElement.TryGetProperty("detalle", out var dd) ? dd.GetString() : "";
            return new(false, default, new() { $"{m} {d}".Trim() });
        }
        catch { return new(false, default, new() { $"Error {(int)r.StatusCode}." }); }
    }
    private class Sobre { public List<ODS> Datos { get; set; } = new(); }
}
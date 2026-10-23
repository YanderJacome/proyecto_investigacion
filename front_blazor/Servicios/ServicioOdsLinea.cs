using System.Net.Http.Json;
using System.Text.Json;

namespace FrontInvestigacion.Servicios;

public class ServicioOdsLinea
{
    private readonly HttpClient _http;
    public ServicioOdsLinea(HttpClient http) { _http = http; }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    public class OdsLinea
    {
        public int LineaInvestigacion { get; set; }
        public int Ods { get; set; }
    }

    public async Task<Resultado<List<OdsLinea>>> ListarAsync()
    {
        try
        {
            var resp = await _http.GetAsync("/api/ods_linea?limite=1000");
            if (resp.StatusCode == System.Net.HttpStatusCode.NoContent) return new(true, new(), new());
            if (!resp.IsSuccessStatusCode) return await Error<List<OdsLinea>>(resp);
            var datos = await resp.Content.ReadFromJsonAsync<Sobre>();
            return new(true, datos?.Datos ?? new(), new());
        }
        catch (HttpRequestException) { return new(false, null, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }

    public async Task<Resultado<bool>> CrearAsync(object e) => await Post("/api/ods_linea", e);
    // OJO: En la API, la ruta de borrado es /api/ods_linea/{linea}/{ods}
    public async Task<Resultado<bool>> EliminarAsync(int linea, int ods) => await Delete($"/api/ods_linea/{linea}/{ods}");

    private async Task<Resultado<bool>> Post(string url, object b) { try { return await SinDatos(await _http.PostAsJsonAsync(url, b)); } catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } }
    private async Task<Resultado<bool>> Delete(string url) { try { return await SinDatos(await _http.DeleteAsync(url)); } catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } }
    
    private async Task<Resultado<bool>> SinDatos(HttpResponseMessage r) => r.IsSuccessStatusCode ? new(true, true, new()) : await Error<bool>(r);
    private async Task<Resultado<T>> Error<T>(HttpResponseMessage r)
    {
        try
        {
            var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync());
            if (doc.RootElement.TryGetProperty("errores", out var errs)) return new(false, default, errs.EnumerateArray().Select(x => x.GetString() ?? "").ToList());
            var m = doc.RootElement.TryGetProperty("mensaje", out var mm) ? mm.GetString() : "Error";
            var d = doc.RootElement.TryGetProperty("detalle", out var dd) ? dd.GetString() : "";
            return new(false, default, new() { $"{m} {d}".Trim() });
        }
        catch { return new(false, default, new() { $"Error {(int)r.StatusCode}." }); }
    }
    private class Sobre { public List<OdsLinea> Datos { get; set; } = new(); }
}
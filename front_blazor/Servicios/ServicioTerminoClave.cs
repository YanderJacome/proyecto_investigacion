using System.Net.Http.Json;
using System.Text.Json;

namespace FrontInvestigacion.Servicios;

public class ServicioTerminoClave
{
    private readonly HttpClient _http;
    public ServicioTerminoClave(HttpClient http) { _http = http; }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    // La clase se llama TerminoDTO (no Termino) para que la propiedad
    // pueda llamarse Termino sin colisión con el nombre de la clase.
    public class TerminoDTO
    {
        public string Termino { get; set; } = "";
        public string? TerminoIngles { get; set; }
    }

    public async Task<Resultado<List<TerminoDTO>>> ListarAsync()
    {
        try
        {
            var resp = await _http.GetAsync("/api/termino_clave?limite=1000");
            if (resp.StatusCode == System.Net.HttpStatusCode.NoContent) return new(true, new(), new());
            if (!resp.IsSuccessStatusCode) return await Error<List<TerminoDTO>>(resp);
            var datos = await resp.Content.ReadFromJsonAsync<Sobre>();
            return new(true, datos?.Datos ?? new(), new());
        }
        catch (HttpRequestException) { return new(false, null, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }

    public async Task<Resultado<bool>> CrearAsync(string termino, string? terminoIngles)
        => await Post("/api/termino_clave", new { termino, terminoIngles });
    public async Task<Resultado<bool>> ReemplazarAsync(string termino, string? terminoIngles)
        => await Put($"/api/termino_clave/{Uri.EscapeDataString(termino)}", new { termino, terminoIngles });
    public async Task<Resultado<bool>> ActualizarParcialAsync(string termino, Dictionary<string, object?> c)
        => await Patch($"/api/termino_clave/{Uri.EscapeDataString(termino)}", c);
    public async Task<Resultado<bool>> EliminarAsync(string termino)
        => await Delete($"/api/termino_clave/{Uri.EscapeDataString(termino)}");

    private async Task<Resultado<bool>> Post(string url, object b) { try { return await SinDatos(await _http.PostAsJsonAsync(url, b)); } catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } }
    private async Task<Resultado<bool>> Put(string url, object b) { try { return await SinDatos(await _http.PutAsJsonAsync(url, b)); } catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } }
    private async Task<Resultado<bool>> Patch(string url, object b) { try { return await SinDatos(await _http.PatchAsJsonAsync(url, b)); } catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } }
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
    private class Sobre { public List<TerminoDTO> Datos { get; set; } = new(); }
}
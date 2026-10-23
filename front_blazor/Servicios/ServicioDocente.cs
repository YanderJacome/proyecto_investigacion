using System.Net.Http.Json;
using System.Text.Json;

namespace FrontInvestigacion.Servicios;

public class ServicioDocente
{
    private readonly HttpClient _http;
    public ServicioDocente(HttpClient http) { _http = http; }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    public class Docente
    {
        public int Cedula { get; set; }
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string Genero { get; set; } = "";
        public string Cargo { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public string Correo { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string UrlCvlac { get; set; } = "";
        public DateTime FechaActualizacion { get; set; }
        public string Escalafon { get; set; } = "";
        public string Perfil { get; set; } = "";
        public string? CatMinciencia { get; set; }
        public string ConvMinciencia { get; set; } = "";
        public string Nacionalidaad { get; set; } = "";
        public int? LineaInvestigacionPrincipal { get; set; }
    }

    public async Task<Resultado<List<Docente>>> ListarAsync()
    {
        try
        {
            var resp = await _http.GetAsync("/api/docente?limite=1000");
            if (resp.StatusCode == System.Net.HttpStatusCode.NoContent) return new(true, new(), new());
            if (!resp.IsSuccessStatusCode) return await Error<List<Docente>>(resp);
            var datos = await resp.Content.ReadFromJsonAsync<Sobre>();
            return new(true, datos?.Datos ?? new(), new());
        }
        catch (HttpRequestException) { return new(false, null, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }

    public async Task<Resultado<bool>> CrearAsync(object e) => await Post("/api/docente", e);
    public async Task<Resultado<bool>> ReemplazarAsync(int id, object e) => await Put($"/api/docente/{id}", e);
    public async Task<Resultado<bool>> ActualizarParcialAsync(int id, Dictionary<string, object?> c) => await Patch($"/api/docente/{id}", c);
    public async Task<Resultado<bool>> EliminarAsync(int id) => await Delete($"/api/docente/{id}");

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
    private class Sobre { public List<Docente> Datos { get; set; } = new(); }
}
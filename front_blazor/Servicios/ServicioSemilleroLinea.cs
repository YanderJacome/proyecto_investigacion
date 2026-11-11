using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers; // <-- NUEVO

namespace FrontInvestigacion.Servicios;

public class ServicioSemilleroLinea
{
    private readonly HttpClient _http;
    private readonly EstadoSesion _estado; // <-- NUEVO

    public ServicioSemilleroLinea(HttpClient http, EstadoSesion estado) // <-- NUEVO
    { 
        _http = http; 
        _estado = estado;
    }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    public class SemilleroLinea
    {
        public int Semillero { get; set; }
        public int LineaInvestigacion { get; set; }
    }

    public async Task<Resultado<List<SemilleroLinea>>> ListarAsync()
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Get, "/api/semillero_linea?limite=1000"); // <-- NUEVO
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);

            if (resp.StatusCode == System.Net.HttpStatusCode.NoContent) return new(true, new(), new());
            if (!resp.IsSuccessStatusCode) return await Error<List<SemilleroLinea>>(resp);
            var datos = await resp.Content.ReadFromJsonAsync<Sobre>();
            return new(true, datos?.Datos ?? new(), new());
        }
        catch (HttpRequestException) { return new(false, null, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }

    public async Task<Resultado<bool>> CrearAsync(object e) => await Post("/api/semillero_linea", e);
    public async Task<Resultado<bool>> EliminarAsync(int semillero, int linea) => await Delete($"/api/semillero_linea/{semillero}/{linea}");

    // <-- NUEVO: HttpRequestMessage
    private async Task<Resultado<bool>> Post(string url, object b) 
    { 
        try 
        { 
            var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Content = JsonContent.Create(b);
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            return await SinDatos(resp); 
        } 
        catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } 
    }

    private async Task<Resultado<bool>> Delete(string url) 
    { 
        try 
        { 
            var req = new HttpRequestMessage(HttpMethod.Delete, url);
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            return await SinDatos(resp); 
        } 
        catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } 
    }
    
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
    private class Sobre { public List<SemilleroLinea> Datos { get; set; } = new(); }
}
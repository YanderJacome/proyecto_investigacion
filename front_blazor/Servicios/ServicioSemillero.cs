using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers; // <-- NUEVO

namespace FrontInvestigacion.Servicios;

public class ServicioSemillero
{
    private readonly HttpClient _http;
    private readonly EstadoSesion _estado; // <-- NUEVO

    public ServicioSemillero(HttpClient http, EstadoSesion estado) // <-- NUEVO
    { 
        _http = http; 
        _estado = estado;
    }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    public class Semillero
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public DateTime FechaFundacion { get; set; }
        public int GrupoInvestigacion { get; set; }
    }

    public async Task<Resultado<List<Semillero>>> ListarAsync()
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Get, "/api/semillero?limite=1000"); // <-- NUEVO
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);

            if (resp.StatusCode == System.Net.HttpStatusCode.NoContent) return new(true, new(), new());
            if (!resp.IsSuccessStatusCode) return await Error<List<Semillero>>(resp);
            var datos = await resp.Content.ReadFromJsonAsync<Sobre>();
            return new(true, datos?.Datos ?? new(), new());
        }
        catch (HttpRequestException) { return new(false, null, new() { "El servicio no está disponible. ¿Está arriba la API?" }); }
    }

    public async Task<Resultado<bool>> CrearAsync(object e) => await Post("/api/semillero", e);
    public async Task<Resultado<bool>> ReemplazarAsync(int id, object e) => await Put($"/api/semillero/{id}", e);
    public async Task<Resultado<bool>> ActualizarParcialAsync(int id, Dictionary<string, object?> c) => await Patch($"/api/semillero/{id}", c);
    public async Task<Resultado<bool>> EliminarAsync(int id) => await Delete($"/api/semillero/{id}");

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

    private async Task<Resultado<bool>> Put(string url, object b) 
    { 
        try 
        { 
            var req = new HttpRequestMessage(HttpMethod.Put, url);
            req.Content = JsonContent.Create(b);
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            return await SinDatos(resp); 
        } 
        catch (HttpRequestException) { return new(false, false, new() { "El servicio no está disponible. ¿Está arriba la API?" }); } 
    }

    private async Task<Resultado<bool>> Patch(string url, object b) 
    { 
        try 
        { 
            var req = new HttpRequestMessage(HttpMethod.Patch, url);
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
    private class Sobre { public List<Semillero> Datos { get; set; } = new(); }
}
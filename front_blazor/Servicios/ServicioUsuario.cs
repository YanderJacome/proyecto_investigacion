using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers;

namespace FrontInvestigacion.Servicios;

public class ServicioUsuario
{
    private readonly HttpClient _http;
    private readonly EstadoSesion _estado;

    public ServicioUsuario(HttpClient http, EstadoSesion estado) { _http = http; _estado = estado; }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string? NombreCompleto { get; set; }
        public bool Activo { get; set; }
        public string RolesTexto { get; set; } = "";
    }
    
    public class RolDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
    }

    public async Task<Resultado<List<UsuarioDTO>>> ListarAsync()
{
    try
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/usuario");
        if (!string.IsNullOrEmpty(_estado.Token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

        var resp = await _http.SendAsync(req);
        if (resp.StatusCode == System.Net.HttpStatusCode.NoContent) return new(true, new(), new());
        if (!resp.IsSuccessStatusCode) return new(false, null, new() { $"Error al cargar usuarios (Código: {(int)resp.StatusCode})" });

        var datos = await resp.Content.ReadFromJsonAsync<SobreUsuarios>();
        return new(true, datos?.Datos ?? new(), new());
    }
    catch (Exception ex)
    {
        return new(false, null, new() { $"Error: {ex.Message}" });
    }
}

public async Task<Resultado<List<RolDTO>>> ListarRolesAsync()
{
    try
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/usuario/roles");
        if (!string.IsNullOrEmpty(_estado.Token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

        var resp = await _http.SendAsync(req);
        if (!resp.IsSuccessStatusCode) return new(false, null, new() { $"Error al cargar roles (Código: {(int)resp.StatusCode})" });

        var datos = await resp.Content.ReadFromJsonAsync<SobreRoles>();
        return new(true, datos?.Datos ?? new(), new());
    }
    catch (Exception ex)
    {
        return new(false, null, new() { $"Error: {ex.Message}" });
    }
}

    public async Task<Resultado<bool>> CrearAsync(object peticion)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/usuario");
        req.Content = JsonContent.Create(peticion);
        if (!string.IsNullOrEmpty(_estado.Token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

        var resp = await _http.SendAsync(req);
        
        if (resp.IsSuccessStatusCode) return new(true, true, new());
        
        var json = await resp.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        var m = doc.RootElement.TryGetProperty("mensaje", out var mm) ? mm.GetString() : "Error";
        return new(false, false, new() { m! });
    }

    public async Task<Resultado<bool>> ActualizarAsync(int id, object peticion)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Put, $"/api/usuario/{id}");
            req.Content = JsonContent.Create(peticion);
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            
            if (resp.IsSuccessStatusCode) return new(true, true, new());

            var json = await resp.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);
            var m = doc.RootElement.TryGetProperty("mensaje", out var mm) ? mm.GetString() : "Error al actualizar";
            return new(false, false, new() { m! });
        }
        catch (Exception ex)
        {
            return new(false, false, new() { $"Error: {ex.Message}" });
        }
    }

    public async Task<Resultado<bool>> EliminarAsync(int id)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Delete, $"/api/usuario/{id}");
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            
            if (resp.IsSuccessStatusCode) return new(true, true, new());
            return new(false, false, new() { "Error al inactivar el usuario." });
        }
        catch (Exception ex)
        {
            return new(false, false, new() { $"Error: {ex.Message}" });
        }
    }
    private class SobreUsuarios { public List<UsuarioDTO> Datos { get; set; } = new(); }
    private class SobreRoles { public List<RolDTO> Datos { get; set; } = new(); }
}
using System.Net.Http.Json;
using System.Text.Json;
using FrontInvestigacion.Modelos;

namespace FrontInvestigacion.Servicios;

public class ServicioSesion
{
    private readonly HttpClient _http;
    private readonly EstadoSesion _estado;

    public ServicioSesion(HttpClient http, EstadoSesion estado)
    {
        _http = http;
        _estado = estado;
    }

    /// <summary>Hace login y guarda el token en el EstadoSesion.</summary>
    public async Task<(bool Ok, string? Error)> IniciarSesionAsync(string email, string password)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync("/api/sesion", new { email, password });
            
            if (!resp.IsSuccessStatusCode)
            {
                var json = await resp.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);
                var mensaje = doc.RootElement.TryGetProperty("mensaje", out var m) ? m.GetString() : "Error";
                return (false, mensaje);
            }

            var datos = await resp.Content.ReadFromJsonAsync<RespuestaSesion>();
            if (datos == null || string.IsNullOrEmpty(datos.Token))
                return (false, "Respuesta inválida del servidor.");

            _estado.IniciarSesion(datos.Token, datos.Email, datos.Roles);

            // Ahora pedimos los permisos
            await CargarPermisosAsync();

            return (true, null);
        }
        catch (HttpRequestException)
        {
            return (false, "El servicio no está disponible. ¿Está arriba la API?");
        }
    }

    /// <summary>Pide los permisos al endpoint protegido y los guarda en el EstadoSesion.</summary>
    private async Task CargarPermisosAsync()
{
    if (string.IsNullOrEmpty(_estado.Token)) return;
    try
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/permisos/mios");
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _estado.Token);
        var resp = await _http.SendAsync(req);
        
        // AGREGA ESTO TEMPORALMENTE PARA DEPURAR
        var jsonRaw = await resp.Content.ReadAsStringAsync();
        Console.WriteLine($"[DEBUG] Status de permisos: {resp.StatusCode}, Respuesta: {jsonRaw}");

        if (!resp.IsSuccessStatusCode) return;

        var doc = JsonDocument.Parse(jsonRaw);
        if (doc.RootElement.TryGetProperty("datos", out var datos))
        {
            var permisos = datos.EnumerateArray().Select(x => x.GetString() ?? "").ToList();
            _estado.EstablecerPermisos(permisos);
        }
    }
    catch (Exception ex) 
    { 
        Console.WriteLine($"[DEBUG] Error en CargarPermisos: {ex.Message}");
    }
}

    public void CerrarSesion() => _estado.CerrarSesion();
}
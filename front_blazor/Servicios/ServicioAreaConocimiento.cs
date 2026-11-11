using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers; // <-- NUEVO

namespace FrontInvestigacion.Servicios;

/// <summary>
/// Servicio del FRONT para el recurso area_conocimiento.
/// Habla con la API por HTTP y traduce los errores a mensajes de usuario.
/// NO conoce SQL Server ni la base de datos (Artículo 1.1).
/// </summary>
public class ServicioAreaConocimiento
{
    private readonly HttpClient _http;
    private readonly EstadoSesion _estado; // <-- NUEVO

    public ServicioAreaConocimiento(HttpClient http, EstadoSesion estado) // <-- NUEVO
    {
        _http = http;
        _estado = estado;
    }

    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    public class AreaConocimiento
    {
        public string Id { get; set; } = "";
        public string GranArea { get; set; } = "";
        public string Area { get; set; } = "";
        public string Disciplina { get; set; } = "";
    }

    // -------- Listar --------
    public async Task<Resultado<List<AreaConocimiento>>> ListarAsync()
    {
        try
        {
            // <-- NUEVO
            var req = new HttpRequestMessage(HttpMethod.Get, "/api/area_conocimiento?limite=1000");
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);

            if (resp.StatusCode == System.Net.HttpStatusCode.NoContent)
                return new Resultado<List<AreaConocimiento>>(true, new List<AreaConocimiento>(), new());

            if (!resp.IsSuccessStatusCode)
                return await TraducirError<List<AreaConocimiento>>(resp);

            var datos = await resp.Content.ReadFromJsonAsync<SobreListado>();
            return new Resultado<List<AreaConocimiento>>(true, datos?.Datos ?? new(), new());
        }
        catch (HttpRequestException)
        {
            return new Resultado<List<AreaConocimiento>>(false, null,
                new() { "El servicio no está disponible. ¿Está arriba la API?" });
        }
    }

    // -------- Crear (POST) --------
    public async Task<Resultado<bool>> CrearAsync(AreaConocimiento entidad)
    {
        try
        {
            // <-- NUEVO
            var req = new HttpRequestMessage(HttpMethod.Post, "/api/area_conocimiento");
            req.Content = JsonContent.Create(entidad);
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            return await TraducirSinDatos(resp);
        }
        catch (HttpRequestException)
        {
            return new Resultado<bool>(false, false,
                new() { "El servicio no está disponible. ¿Está arriba la API?" });
        }
    }

    // -------- Reemplazar (PUT: ficha completa) --------
    public async Task<Resultado<bool>> ReemplazarAsync(string id, AreaConocimiento entidad)
    {
        try
        {
            // <-- NUEVO
            var req = new HttpRequestMessage(HttpMethod.Put, $"/api/area_conocimiento/{id}");
            req.Content = JsonContent.Create(entidad);
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            return await TraducirSinDatos(resp);
        }
        catch (HttpRequestException)
        {
            return new Resultado<bool>(false, false,
                new() { "El servicio no está disponible. ¿Está arriba la API?" });
        }
    }

    // -------- Actualizar parcial (PATCH: solo lo cambiado) --------
    public async Task<Resultado<bool>> ActualizarParcialAsync(string id, Dictionary<string, object?> cambios)
    {
        try
        {
            // <-- NUEVO
            var req = new HttpRequestMessage(HttpMethod.Patch, $"/api/area_conocimiento/{id}");
            req.Content = JsonContent.Create(cambios);
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            return await TraducirSinDatos(resp);
        }
        catch (HttpRequestException)
        {
            return new Resultado<bool>(false, false,
                new() { "El servicio no está disponible. ¿Está arriba la API?" });
        }
    }

    // -------- Eliminar (DELETE lógico) --------
    public async Task<Resultado<bool>> EliminarAsync(string id)
    {
        try
        {
            // <-- NUEVO
            var req = new HttpRequestMessage(HttpMethod.Delete, $"/api/area_conocimiento/{id}");
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);
            return await TraducirSinDatos(resp);
        }
        catch (HttpRequestException)
        {
            return new Resultado<bool>(false, false,
                new() { "El servicio no está disponible. ¿Está arriba la API?" });
        }
    }

    // -------- Traducción de errores --------
    private async Task<Resultado<T>> TraducirError<T>(HttpResponseMessage resp)
    {
        try
        {
            var json = await resp.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("errores", out var errores))
            {
                var lista = errores.EnumerateArray().Select(e => e.GetString() ?? "").ToList();
                return new Resultado<T>(false, default, lista);
            }

            var mensaje = doc.RootElement.TryGetProperty("mensaje", out var m) ? m.GetString() : "Error";
            var detalle = doc.RootElement.TryGetProperty("detalle", out var d) ? d.GetString() : "";
            return new Resultado<T>(false, default, new() { $"{mensaje} {detalle}".Trim() });
        }
        catch
        {
            return new Resultado<T>(false, default, new() { $"Error {(int)resp.StatusCode}." });
        }
    }

    private async Task<Resultado<bool>> TraducirSinDatos(HttpResponseMessage resp)
    {
        if (resp.IsSuccessStatusCode)
            return new Resultado<bool>(true, true, new());

        var traducido = await TraducirError<bool>(resp);
        return traducido;
    }

    private class SobreListado
    {
        public List<AreaConocimiento> Datos { get; set; } = new();
    }
}
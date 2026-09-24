using System.Net.Http.Json;
using System.Text.Json;

namespace FrontInvestigacion.Servicios;

/// <summary>
/// Servicio del FRONT para el recurso area_conocimiento.
/// Habla con la API por HTTP y traduce los errores a mensajes de usuario.
/// NO conoce SQL Server ni la base de datos (Artículo 1.1).
/// </summary>
public class ServicioAreaConocimiento
{
    private readonly HttpClient _http;

    public ServicioAreaConocimiento(HttpClient http)
    {
        _http = http;
    }

    /// <summary>Resultado de una operación del front: OK con datos o error con mensajes.</summary>
    public record Resultado<T>(bool Ok, T? Datos, List<string> Errores);

    // Modelo del front (no se comparte con la API — solo el JSON es común)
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
            var resp = await _http.GetAsync("/api/area_conocimiento?limite=1000");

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
            var resp = await _http.PostAsJsonAsync("/api/area_conocimiento", entidad);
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
            var resp = await _http.PutAsJsonAsync($"/api/area_conocimiento/{id}", entidad);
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
            var resp = await _http.PatchAsJsonAsync($"/api/area_conocimiento/{id}", cambios);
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
            var resp = await _http.DeleteAsync($"/api/area_conocimiento/{id}");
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

            // Si viene `errores: [...]` (422), los usamos todos
            if (doc.RootElement.TryGetProperty("errores", out var errores))
            {
                var lista = errores.EnumerateArray().Select(e => e.GetString() ?? "").ToList();
                return new Resultado<T>(false, default, lista);
            }

            // Si viene `mensaje` + `detalle` (400/404/500), los unimos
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

    // Clase interna para parsear el sobre {tabla, limite, total, datos}
    private class SobreListado
    {
        public List<AreaConocimiento> Datos { get; set; } = new();
    }
}
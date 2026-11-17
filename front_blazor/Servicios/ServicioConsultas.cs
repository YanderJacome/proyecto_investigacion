using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers;

namespace FrontInvestigacion.Servicios;

public class ServicioConsultas
{
    private readonly HttpClient _http;
    private readonly EstadoSesion _estado;

    public ServicioConsultas(HttpClient http, EstadoSesion estado)
    {
        _http = http;
        _estado = estado;
    }

    public record Resultado<T>(bool Ok, T? Datos, string? Error);
    public record SobreConsulta<T>(string Consulta, int Total, List<T> Datos);

    // Modelos DTO para el front
    public record DocenteGrupoDto(string Grupo, string Docente, string Rol);
    public record SemilleroGrupoDto(string Grupo, string Semillero, DateTime FechaFundacion);
    public record LineaDocenteDto(string Docente, string Linea);
    public record SemilleroLineaDto(string Linea, string Semillero);
    public record AreaLineaDto(string Linea, string Area, string GranArea);
    public record OdsLineaDto(string Linea, string Ods);
    public record LineaSinDocenteDto(int Id, string Linea, string Descripcion);
    public record GrupoSinSemilleroDto(int Id, string Grupo, string Ambito);
    public record AlcanceUsuarioDto(string Email, int Roles, int Interfaces, string SusRoles);
    public record UniversidadGrupoDto(string Universidad, int TotalGrupos);

    public async Task<Resultado<List<T>>> ObtenerAsync<T>(string ruta)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Get, $"/api/consultas/{ruta}");
            if (!string.IsNullOrEmpty(_estado.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _estado.Token);

            var resp = await _http.SendAsync(req);

            if (!resp.IsSuccessStatusCode)
                return new(false, null, $"Error {(int)resp.StatusCode}: No se pudo cargar la consulta.");

            var sobre = await resp.Content.ReadFromJsonAsync<SobreConsulta<T>>();
            return new(true, sobre?.Datos ?? new(), null);
        }
        catch (Exception ex)
        {
            return new(false, null, $"Error de red: {ex.Message}");
        }
    }
}
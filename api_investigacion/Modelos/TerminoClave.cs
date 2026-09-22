namespace ApiInvestigacion.Modelos;

/// <summary>
/// Entidad que representa un término clave.
/// El id (Termino) es un VARCHAR(30), NO un entero.
/// </summary>
public class TerminoClave
{
    public required string Termino { get; set; }
    public string? TerminoIngles { get; set; }
    public bool Activo { get; set; } = true;
}
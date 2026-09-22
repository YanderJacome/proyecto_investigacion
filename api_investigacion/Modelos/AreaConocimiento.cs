namespace ApiInvestigacion.Modelos;

/// <summary>
/// Entidad que representa una fila de la tabla area_conocimiento.
/// El id es un código de texto (por ejemplo "1A01"), NO un número.
/// </summary>
public class AreaConocimiento
{
    public required string Id { get; set; }
    public required string GranArea { get; set; }
    public required string Area { get; set; }
    public required string Disciplina { get; set; }
    public bool Activo { get; set; } = true;
}
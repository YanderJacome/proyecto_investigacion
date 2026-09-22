namespace ApiInvestigacion.Modelos;

/// <summary>
/// Entidad que representa un ODS (Objetivo de Desarrollo Sostenible).
/// </summary>
public class ObjetivoDesarrolloSostenible
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Categoria { get; set; }
    public bool Activo { get; set; } = true;
}
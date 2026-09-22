namespace ApiInvestigacion.Modelos;

/// <summary>
/// Entidad que representa una línea de investigación.
/// El id es IDENTITY: la base lo genera automáticamente.
/// </summary>
public class LineaInvestigacion
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}
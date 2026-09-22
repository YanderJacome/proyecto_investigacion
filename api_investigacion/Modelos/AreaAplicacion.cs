namespace ApiInvestigacion.Modelos;

/// <summary>
/// Entidad que representa un área de aplicación del conocimiento.
/// </summary>
public class AreaAplicacion
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public bool Activo { get; set; } = true;
}
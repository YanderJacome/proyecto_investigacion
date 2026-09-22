namespace ApiInvestigacion.Modelos;

/// <summary>
/// Entidad que representa una universidad.
/// </summary>
public class Universidad
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Tipo { get; set; }
    public required string Ciudad { get; set; }
    public bool Activo { get; set; } = true;
}
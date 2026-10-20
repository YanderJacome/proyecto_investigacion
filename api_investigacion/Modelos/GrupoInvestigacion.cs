namespace ApiInvestigacion.Modelos;

public class GrupoInvestigacion
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public string? UrlGruplac { get; set; }
    public string? Categoria { get; set; }
    public string? Convocatoria { get; set; }
    public DateTime FechaFundacion { get; set; }
    public int? Universidsad { get; set; }
    public byte Interno { get; set; }
    public required string Ambito { get; set; }
    public int TotalSemilleros { get; set; } // Lo maneja el trigger
    public bool Activo { get; set; } = true;
}
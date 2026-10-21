namespace ApiInvestigacion.Modelos;

public class ParticipaGrupo
{
    public int DocenteCedula { get; set; }
    public int GrupoInvestigacionId { get; set; }
    
    public required string Rol { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    
    public bool Activo { get; set; } = true;
}
namespace ApiInvestigacion.Modelos;
public class AcLinea
{
    public int LineaInvestigacion { get; set; }
    public required string AreaConocimiento { get; set; } 
    public bool Activo { get; set; } = true;
}
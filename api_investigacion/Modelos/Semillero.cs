namespace ApiInvestigacion.Modelos;

public class Semillero
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public DateTime FechaFundacion { get; set; }
    public int GrupoInvestigacion { get; set; } // FK Obligatoria
    public bool Activo { get; set; } = true;
}
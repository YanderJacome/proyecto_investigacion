namespace ApiInvestigacion.Modelos;

public class ParticipaSemillero
{
    public int Docente { get; set; }
    public int Semillero { get; set; }
    public required string Rol { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public bool Activo { get; set; } = true;
}
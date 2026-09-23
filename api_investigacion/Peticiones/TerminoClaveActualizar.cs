using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class TerminoClaveActualizar
{
    [MaxLength(30)]
    public string? TerminoIngles { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class AreaAplicacionActualizar
{
    [MaxLength(150)]
    public string? Nombre { get; set; }
}
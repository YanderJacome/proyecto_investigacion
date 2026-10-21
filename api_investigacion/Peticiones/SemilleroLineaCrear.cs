using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;
public class SemilleroLineaCrear
{
    [Required(ErrorMessage = "El campo semillero es obligatorio.")]
    public int? Semillero { get; set; }
    [Required(ErrorMessage = "El campo linea_investigacion es obligatorio.")]
    public int? LineaInvestigacion { get; set; }
}
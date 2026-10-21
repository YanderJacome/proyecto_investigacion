using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;
public class AaLineaCrear
{
    [Required(ErrorMessage = "El campo area_aplicacion es obligatorio.")]
    public int? AreaAplicacion { get; set; }
    [Required(ErrorMessage = "El campo linea_investigacion es obligatorio.")]
    public int? LineaInvestigacion { get; set; }
}
using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;
public class OdsLineaCrear
{
    [Required(ErrorMessage = "El campo linea_investigacion es obligatorio.")]
    public int? LineaInvestigacion { get; set; }
    [Required(ErrorMessage = "El campo ods es obligatorio.")]
    public int? Ods { get; set; }
}
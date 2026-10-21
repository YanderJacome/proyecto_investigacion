using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;

public class GrupoLineaCrear
{
    [Required(ErrorMessage = "El campo grupo_investigacion es obligatorio.")]
    public int? GrupoInvestigacion { get; set; }

    [Required(ErrorMessage = "El campo linea_investigacion es obligatorio.")]
    public int? LineaInvestigacion { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class AreaAplicacionCrear
{
    [Required(ErrorMessage = "El campo id es obligatorio.")]
    public int? Id { get; set; }

    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [MaxLength(150)]
    public string? Nombre { get; set; }
}
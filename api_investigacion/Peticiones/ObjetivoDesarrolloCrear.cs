using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class ObjetivoDesarrolloCrear
{
    [Required(ErrorMessage = "El campo id es obligatorio.")]
    public int? Id { get; set; }

    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [MaxLength(60)]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "El campo categoria es obligatorio.")]
    [MaxLength(45)]
    public string? Categoria { get; set; }
}
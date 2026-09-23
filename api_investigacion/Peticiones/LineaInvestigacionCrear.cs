using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

/// <summary>
/// Cuerpo del POST /api/linea_investigacion.
/// SIN Id: es IDENTITY, la base lo genera automáticamente.
/// </summary>
public class LineaInvestigacionCrear
{
    [Required(ErrorMessage = "El campo nombre es obligatorio.")]
    [MaxLength(45)]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "El campo descripcion es obligatorio.")]
    [MaxLength(256)]
    public string? Descripcion { get; set; }
}
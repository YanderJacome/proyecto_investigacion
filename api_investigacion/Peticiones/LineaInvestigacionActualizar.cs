using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class LineaInvestigacionActualizar
{
    [MaxLength(45)]
    public string? Nombre { get; set; }

    [MaxLength(256)]
    public string? Descripcion { get; set; }
}
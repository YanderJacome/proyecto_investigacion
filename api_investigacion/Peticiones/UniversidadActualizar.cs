using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class UniversidadActualizar
{
    [MaxLength(60)]
    public string? Nombre { get; set; }

    [MaxLength(45)]
    public string? Tipo { get; set; }

    [MaxLength(45)]
    public string? Ciudad { get; set; }
}
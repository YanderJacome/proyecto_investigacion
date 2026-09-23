using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class ObjetivoDesarrolloActualizar
{
    [MaxLength(60)]
    public string? Nombre { get; set; }

    [MaxLength(45)]
    public string? Categoria { get; set; }
}
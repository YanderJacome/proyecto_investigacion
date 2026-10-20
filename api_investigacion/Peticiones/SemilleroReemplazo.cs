using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;
public class SemilleroReemplazo
{
    [Required] [MaxLength(60)] public string? Nombre { get; set; }
    [Required] public DateTime? FechaFundacion { get; set; }
    [Required] public int? GrupoInvestigacion { get; set; }
}
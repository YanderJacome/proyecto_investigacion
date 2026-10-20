using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;
public class SemilleroActualizar
{
    [MaxLength(60)] public string? Nombre { get; set; }
    public DateTime? FechaFundacion { get; set; }
    public int? GrupoInvestigacion { get; set; }
}
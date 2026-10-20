using System.ComponentModel.DataAnnotations;
namespace ApiInvestigacion.Peticiones;
public class GrupoCrear
{
    [Required] public int? Id { get; set; }
    [Required] [MaxLength(60)] public string? Nombre { get; set; }
    [MaxLength(128)] public string? UrlGruplac { get; set; }
    [MaxLength(10)] public string? Categoria { get; set; }
    [MaxLength(10)] public string? Convocatoria { get; set; }
    [Required] public DateTime? FechaFundacion { get; set; }
    public int? Universidsad { get; set; }
    [Required] public byte? Interno { get; set; }
    [Required] [MaxLength(45)] public string? Ambito { get; set; }
}
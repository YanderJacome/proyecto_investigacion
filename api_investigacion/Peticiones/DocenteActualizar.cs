using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class DocenteActualizar
{
    [MaxLength(60)]
    public string? Nombres { get; set; }

    [MaxLength(60)]
    public string? Apellidos { get; set; }

    [MaxLength(12)]
    public string? Genero { get; set; }

    [MaxLength(30)]
    public string? Cargo { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    [MaxLength(70)]
    public string? Correo { get; set; }

    [MaxLength(20)]
    public string? Telefono { get; set; }

    [MaxLength(128)]
    public string? UrlCvlac { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    [MaxLength(45)]
    public string? Escalafon { get; set; }

    public string? Perfil { get; set; }

    [MaxLength(45)]
    public string? CatMinciencia { get; set; }

    [MaxLength(45)]
    public string? ConvMinciencia { get; set; }

    [MaxLength(45)]
    public string? Nacionalidaad { get; set; }

    public int? LineaInvestigacionPrincipal { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

public class DocenteCrear
{
    [Required(ErrorMessage = "El campo cedula es obligatorio.")]
    public int? Cedula { get; set; }

    [Required(ErrorMessage = "El campo nombres es obligatorio.")]
    [MaxLength(60)]
    public string? Nombres { get; set; }

    [Required(ErrorMessage = "El campo apellidos es obligatorio.")]
    [MaxLength(60)]
    public string? Apellidos { get; set; }

    [Required(ErrorMessage = "El campo genero es obligatorio.")]
    [MaxLength(12)]
    public string? Genero { get; set; }

    [Required(ErrorMessage = "El campo cargo es obligatorio.")]
    [MaxLength(30)]
    public string? Cargo { get; set; }

    [Required(ErrorMessage = "El campo fechaNacimiento es obligatorio.")]
    public DateTime? FechaNacimiento { get; set; }

    [Required(ErrorMessage = "El campo correo es obligatorio.")]
    [MaxLength(70)]
    public string? Correo { get; set; }

    [Required(ErrorMessage = "El campo telefono es obligatorio.")]
    [MaxLength(20)]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "El campo urlCvlac es obligatorio.")]
    [MaxLength(128)]
    public string? UrlCvlac { get; set; }

    [Required(ErrorMessage = "El campo fechaActualizacion es obligatorio.")]
    public DateTime? FechaActualizacion { get; set; }

    [Required(ErrorMessage = "El campo escalafon es obligatorio.")]
    [MaxLength(45)]
    public string? Escalafon { get; set; }

    [Required(ErrorMessage = "El campo perfil es obligatorio.")]
    public string? Perfil { get; set; }

    [MaxLength(45)]
    public string? CatMinciencia { get; set; }

    [Required(ErrorMessage = "El campo convMinciencia es obligatorio.")]
    [MaxLength(45)]
    public string? ConvMinciencia { get; set; }

    [Required(ErrorMessage = "El campo nacionalidaad es obligatorio.")]
    [MaxLength(45)]
    public string? Nacionalidaad { get; set; }

    public int? LineaInvestigacionPrincipal { get; set; }
}
namespace ApiInvestigacion.Modelos;

public class Docente
{
    public int Cedula { get; set; }
    public required string Nombres { get; set; }
    public required string Apellidos { get; set; }
    public required string Genero { get; set; }
    public required string Cargo { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public required string Correo { get; set; }
    public required string Telefono { get; set; }
    public required string UrlCvlac { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public required string Escalafon { get; set; }
    public required string Perfil { get; set; }
    public string? CatMinciencia { get; set; }
    public required string ConvMinciencia { get; set; }
    public required string Nacionalidaad { get; set; }
    public int? LineaInvestigacionPrincipal { get; set; }
    public bool Activo { get; set; } = true;
}
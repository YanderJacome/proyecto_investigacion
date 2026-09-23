using System.ComponentModel.DataAnnotations;

namespace ApiInvestigacion.Peticiones;

/// <summary>
/// Cuerpo del PATCH /api/area_conocimiento/{id}.
/// Todos los campos son opcionales: solo se modifica lo que llegue.
/// </summary>
public class AreaConocimientoActualizar
{
    [MaxLength(60)]
    public string? GranArea { get; set; }

    [MaxLength(60)]
    public string? Area { get; set; }

    [MaxLength(150)]
    public string? Disciplina { get; set; }
}
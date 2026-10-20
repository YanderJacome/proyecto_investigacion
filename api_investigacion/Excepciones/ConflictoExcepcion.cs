namespace ApiInvestigacion.Excepciones;

/// <summary>
/// Excepción que el repositorio lanza cuando la base de datos rechaza una operación
/// por conflicto de estado (ej. clave foránea inexistente → error 547).
/// El controlador la traduce a un 409 Conflict.
/// </summary>
public class ConflictoExcepcion : Exception
{
    public ConflictoExcepcion(string mensaje) : base(mensaje)
    {
    }
}
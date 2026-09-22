namespace ApiInvestigacion.Excepciones;

/// <summary>
/// Excepción que el servicio lanza cuando un recurso no existe.
/// El controlador la traduce a un 404 (Artículo 3 de la constitución).
/// </summary>
public class NoEncontradoExcepcion : Exception
{
    public NoEncontradoExcepcion(string mensaje) : base(mensaje)
    {
    }
}
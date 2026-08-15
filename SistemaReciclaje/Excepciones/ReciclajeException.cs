namespace SistemaReciclaje.Excepciones;

/// <summary>
/// Base de los errores propios del dominio. Sirve para que la capa de presentación
/// pueda separar "el usuario hizo algo inválido" de "se rompió el programa".
/// </summary>
public class ReciclajeException : Exception
{
    public ReciclajeException(string mensaje) : base(mensaje)
    {
    }

    public ReciclajeException(string mensaje, Exception interna) : base(mensaje, interna)
    {
    }
}

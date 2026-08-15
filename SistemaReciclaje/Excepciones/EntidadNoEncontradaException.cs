namespace SistemaReciclaje.Excepciones;

public class EntidadNoEncontradaException : ReciclajeException
{
    public EntidadNoEncontradaException(string entidad, int id)
        : base($"No existe {entidad} con el identificador {id}.")
    {
        Entidad = entidad;
        Id = id;
    }

    public string Entidad { get; }

    public int Id { get; }
}

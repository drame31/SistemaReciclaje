namespace SistemaReciclaje.Modelo;

/// <summary>
/// Todo lo que se guarda en un repositorio necesita un identificador.
/// El repositorio genérico lo usa para asignar el consecutivo y para buscar.
/// </summary>
public interface IIdentificable
{
    int Id { get; set; }
}

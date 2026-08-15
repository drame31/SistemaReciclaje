using SistemaReciclaje.Excepciones;
using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Datos;

/// <summary>
/// Repositorio genérico en memoria. Reemplaza a la base de datos mientras el prototipo
/// corre en consola: la capa de lógica trabaja contra estos métodos, así que el día que
/// se conecte SQL Server solo hay que cambiar esta clase y no los gestores.
/// </summary>
/// <typeparam name="T">Cualquier entidad del modelo que tenga identificador.</typeparam>
public class Repositorio<T> where T : IIdentificable
{
    private readonly List<T> _items = new();
    private int _consecutivo;

    public Repositorio(string nombreEntidad)
    {
        NombreEntidad = nombreEntidad;
    }

    /// <summary>Se usa en los mensajes de error para que digan de qué tabla se habla.</summary>
    public string NombreEntidad { get; }

    public int Cantidad => _items.Count;

    public T Agregar(T item)
    {
        item.Id = ++_consecutivo;
        _items.Add(item);
        return item;
    }

    public List<T> ObtenerTodos() => new(_items);

    public T? BuscarPorId(int id) => _items.FirstOrDefault(x => x.Id == id);

    /// <summary>Igual que BuscarPorId pero revienta en vez de devolver null.</summary>
    public T ObtenerPorId(int id)
        => BuscarPorId(id) ?? throw new EntidadNoEncontradaException(NombreEntidad, id);

    public List<T> Filtrar(Func<T, bool> condicion) => _items.Where(condicion).ToList();

    public bool Eliminar(int id)
    {
        T? item = BuscarPorId(id);
        if (item is null) return false;

        _items.Remove(item);
        return true;
    }
}

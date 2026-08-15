using SistemaReciclaje.Datos;
using SistemaReciclaje.Excepciones;
using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Logica;

public class GestorUsuarios
{
    private readonly ContextoDatos _contexto;

    public GestorUsuarios(ContextoDatos contexto)
    {
        _contexto = contexto;
    }

    public Usuario Registrar(string cedula, string nombre, string correo, string distrito)
    {
        if (ExisteCedula(cedula))
            throw new ReciclajeException($"La cédula {cedula} ya está inscrita en el programa.");

        var usuario = new Usuario(cedula, nombre, correo, distrito);
        return _contexto.Usuarios.Agregar(usuario);
    }

    public bool ExisteCedula(string cedula)
        => _contexto.Usuarios.Filtrar(u => u.Cedula == cedula.Trim()).Count > 0;

    public Usuario ObtenerPorId(int id) => _contexto.Usuarios.ObtenerPorId(id);

    public Usuario? BuscarPorCedula(string cedula)
        => _contexto.Usuarios.Filtrar(u => u.Cedula == cedula.Trim()).FirstOrDefault();

    public List<Usuario> ObtenerTodos() => _contexto.Usuarios.ObtenerTodos();

    /// <summary>Tabla de líderes de la comunidad, ordenada por lo acumulado histórico.</summary>
    public List<Usuario> ObtenerRanking(int cantidad = 5)
        => _contexto.Usuarios
            .ObtenerTodos()
            .OrderByDescending(u => u.PuntosHistoricos)
            .ThenBy(u => u.Nombre)
            .Take(cantidad)
            .ToList();
}

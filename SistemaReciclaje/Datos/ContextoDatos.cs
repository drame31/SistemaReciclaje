using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Datos;

/// <summary>
/// Agrupa los repositorios del sistema. Equivale a la conexión abierta contra la base:
/// un solo objeto que todos los gestores comparten.
/// </summary>
public class ContextoDatos
{
    public Repositorio<Usuario> Usuarios { get; } = new("usuario");

    public Repositorio<Administrador> Administradores { get; } = new("administrador");

    public Repositorio<Material> Materiales { get; } = new("material");

    public Repositorio<CentroAcopio> Centros { get; } = new("centro de acopio");

    public Repositorio<RegistroReciclaje> Registros { get; } = new("registro de reciclaje");

    public Repositorio<Recompensa> Recompensas { get; } = new("recompensa");

    public Repositorio<Canje> Canjes { get; } = new("canje");
}

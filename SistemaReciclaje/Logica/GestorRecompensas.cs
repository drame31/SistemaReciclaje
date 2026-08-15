using SistemaReciclaje.Datos;
using SistemaReciclaje.Excepciones;
using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Logica;

public class GestorRecompensas
{
    private readonly ContextoDatos _contexto;

    public GestorRecompensas(ContextoDatos contexto)
    {
        _contexto = contexto;
    }

    public List<Recompensa> ObtenerCatalogo()
        => _contexto.Recompensas
            .Filtrar(r => r.Activa)
            .OrderBy(r => r.CostoPuntos)
            .ToList();

    /// <summary>Lo que el vecino sí puede pagar hoy con su saldo.</summary>
    public List<Recompensa> ObtenerDisponiblesPara(Usuario usuario)
        => ObtenerCatalogo()
            .Where(r => r.HayDisponible && r.CostoPuntos <= usuario.PuntosDisponibles)
            .ToList();

    /// <summary>
    /// Canje. El orden importa: primero se revisa el stock y después se debita,
    /// para no quitarle puntos a alguien por un premio que ya no existe.
    /// </summary>
    public Canje Canjear(int usuarioId, int recompensaId)
    {
        Usuario usuario = _contexto.Usuarios.ObtenerPorId(usuarioId);
        Recompensa recompensa = _contexto.Recompensas.ObtenerPorId(recompensaId);

        if (!recompensa.Activa)
            throw new ReciclajeException($"La recompensa \"{recompensa.Nombre}\" ya no está en el catálogo.");

        if (!recompensa.HayDisponible)
            throw new RecompensaNoDisponibleException(recompensa.Nombre);

        if (usuario.PuntosDisponibles < recompensa.CostoPuntos)
            throw new PuntosInsuficientesException(usuario.PuntosDisponibles, recompensa.CostoPuntos);

        recompensa.Descontar();
        usuario.Debitar(recompensa.CostoPuntos);

        var canje = new Canje(usuario, recompensa, DateTime.Now);
        return _contexto.Canjes.Agregar(canje);
    }

    public List<Canje> ObtenerPorUsuario(int usuarioId)
        => _contexto.Canjes
            .Filtrar(c => c.Usuario.Id == usuarioId)
            .OrderByDescending(c => c.Fecha)
            .ToList();
}

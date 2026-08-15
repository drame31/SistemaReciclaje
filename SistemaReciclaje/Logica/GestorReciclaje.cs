using SistemaReciclaje.Datos;
using SistemaReciclaje.Excepciones;
using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Logica;

/// <summary>
/// Corazón del sistema: recibe una entrega, calcula lo que corresponde y acredita.
/// </summary>
public class GestorReciclaje
{
    /// <summary>Tope por entrega. Más que esto ya no es un vecino, es un gestor comercial.</summary>
    public const decimal KilosMaximosPorEntrega = 500m;

    private readonly ContextoDatos _contexto;

    public GestorReciclaje(ContextoDatos contexto)
    {
        _contexto = contexto;
    }

    /// <summary>Entrega del día de hoy. Es el caso normal desde el mostrador.</summary>
    public RegistroReciclaje Registrar(int usuarioId, int materialId, decimal kilos, int centroId)
        => Registrar(usuarioId, materialId, kilos, centroId, DateTime.Now);

    /// <summary>
    /// Sobrecarga con fecha explícita, para cuando el encargado digita entregas
    /// de una jornada de recolección que ya pasó.
    /// </summary>
    public RegistroReciclaje Registrar(int usuarioId, int materialId, decimal kilos, int centroId, DateTime fecha)
    {
        if (kilos <= 0)
            throw new ReciclajeException("La cantidad entregada debe ser mayor a cero.");

        if (kilos > KilosMaximosPorEntrega)
            throw new ReciclajeException(
                $"Una entrega individual no puede pasar de {KilosMaximosPorEntrega:0} kg. " +
                "Para volúmenes mayores se usa el convenio con gestores autorizados.");

        if (fecha.Date > DateTime.Now.Date)
            throw new ReciclajeException("No se pueden registrar entregas con fecha futura.");

        Usuario usuario = _contexto.Usuarios.ObtenerPorId(usuarioId);
        Material material = _contexto.Materiales.ObtenerPorId(materialId);
        CentroAcopio centro = _contexto.Centros.ObtenerPorId(centroId);

        if (!material.Activo)
            throw new ReciclajeException($"El material {material.Nombre} no se está recibiendo por el momento.");

        if (!centro.Activo)
            throw new ReciclajeException($"El centro {centro.Nombre} está cerrado.");

        var registro = new RegistroReciclaje(usuario, material, kilos, centro, fecha);
        _contexto.Registros.Agregar(registro);

        usuario.Acreditar(registro.PuntosGenerados, registro.Kilos, registro.Co2Evitado);

        return registro;
    }

    public List<RegistroReciclaje> ObtenerPorUsuario(int usuarioId)
        => _contexto.Registros
            .Filtrar(r => r.Usuario.Id == usuarioId)
            .OrderByDescending(r => r.Fecha)
            .ToList();

    public List<RegistroReciclaje> ObtenerTodos()
        => _contexto.Registros.ObtenerTodos();

    public List<RegistroReciclaje> ObtenerPorRango(DateTime desde, DateTime hasta)
        => _contexto.Registros
            .Filtrar(r => r.Fecha.Date >= desde.Date && r.Fecha.Date <= hasta.Date)
            .OrderBy(r => r.Fecha)
            .ToList();
}

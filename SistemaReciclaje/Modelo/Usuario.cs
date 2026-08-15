namespace SistemaReciclaje.Modelo;

/// <summary>
/// Vecino inscrito en el programa. Acumula puntos y los gasta en recompensas.
/// </summary>
public class Usuario : Persona
{
    private int _puntosDisponibles;

    public Usuario(string cedula, string nombre, string correo, string distrito)
        : base(cedula, nombre, correo)
    {
        Distrito = distrito;
    }

    public string Distrito { get; private set; }

    /// <summary>Saldo que puede canjear hoy.</summary>
    public int PuntosDisponibles => _puntosDisponibles;

    /// <summary>Todo lo que ha ganado desde que se inscribió. Nunca baja, sirve para los niveles.</summary>
    public int PuntosHistoricos { get; private set; }

    public decimal KilosReciclados { get; private set; }

    public decimal Co2Evitado { get; private set; }

    public override string Rol => "Vecino";

    /// <summary>
    /// Nivel calculado, no almacenado. Si mañana cambian los cortes solo se toca aquí.
    /// </summary>
    public string Nivel
    {
        get
        {
            if (PuntosHistoricos >= 5000) return "Oro";
            if (PuntosHistoricos >= 2000) return "Plata";
            if (PuntosHistoricos >= 500) return "Bronce";
            return "Inicial";
        }
    }

    /// <summary>
    /// Suma el resultado de una entrega. Solo la capa de lógica debería llamarlo,
    /// por eso el estado interno no se expone con set público.
    /// </summary>
    public void Acreditar(int puntos, decimal kilos, decimal co2)
    {
        if (puntos < 0) throw new ArgumentException("No se pueden acreditar puntos negativos.");

        _puntosDisponibles += puntos;
        PuntosHistoricos += puntos;
        KilosReciclados += kilos;
        Co2Evitado += co2;
    }

    public void Debitar(int puntos)
    {
        if (puntos <= 0) throw new ArgumentException("El monto a debitar debe ser mayor a cero.");
        if (puntos > _puntosDisponibles)
            throw new Excepciones.PuntosInsuficientesException(_puntosDisponibles, puntos);

        _puntosDisponibles -= puntos;
    }

    public override string GenerarResumen()
        => $"{Nombre} — {Distrito} | nivel {Nivel} | {PuntosDisponibles} pts disponibles " +
           $"| {KilosReciclados:0.##} kg reciclados";
}

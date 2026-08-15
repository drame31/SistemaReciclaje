namespace SistemaReciclaje.Modelo;

/// <summary>
/// Material reciclable aceptado en el programa.
/// Es abstracta porque cada familia de material se paga distinto: el papel premia el volumen,
/// el metal vale más por kilo y los electrónicos se pagan por entrega, no solo por peso.
/// </summary>
public abstract class Material : IIdentificable, IPuntuable, IReportable
{
    private decimal _puntosPorKilo;

    protected Material(string nombre, decimal puntosPorKilo, decimal co2EvitadoPorKilo)
    {
        Nombre = nombre;
        PuntosPorKilo = puntosPorKilo;
        Co2EvitadoPorKilo = co2EvitadoPorKilo;
        Activo = true;
    }

    public int Id { get; set; }

    public string Nombre { get; private set; }

    /// <summary>
    /// Tarifa base. El set es protected: solo las clases hijas pueden ajustarla
    /// (por ejemplo el metal cuando se trata de aluminio).
    /// </summary>
    public decimal PuntosPorKilo
    {
        get => _puntosPorKilo;
        protected set
        {
            if (value <= 0) throw new ArgumentException("La tarifa debe ser mayor a cero.");
            _puntosPorKilo = value;
        }
    }

    /// <summary>Kilos de CO2 equivalente que se evitan por cada kilo recuperado.</summary>
    public decimal Co2EvitadoPorKilo { get; protected set; }

    public bool Activo { get; set; }

    /// <summary>Categoría con la que se agrupa en las estadísticas y en la web.</summary>
    public abstract string Categoria { get; }

    /// <summary>Instrucción corta que ve el vecino antes de entregar.</summary>
    public abstract string Preparacion { get; }

    /// <summary>Cada material resuelve su propia fórmula. Este es el punto de polimorfismo del sistema.</summary>
    public abstract int CalcularPuntos(decimal kilos);

    public virtual decimal CalcularCo2Evitado(decimal kilos)
        => Math.Round(kilos * Co2EvitadoPorKilo, 2);

    public virtual string GenerarResumen()
        => $"{Nombre} ({Categoria}) — {PuntosPorKilo:0.##} pts/kg · evita {Co2EvitadoPorKilo:0.##} kg CO2e por kg";

    public override string ToString() => GenerarResumen();
}

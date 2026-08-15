namespace SistemaReciclaje.Modelo;

/// <summary>
/// Residuo electrónico. Se maneja aparte porque el problema no es el peso sino
/// que no termine en la basura común: una batería o un monitor contaminan mucho más
/// que su equivalente en kilos de cartón. Por eso paga un fijo por entrega más el peso.
/// </summary>
public sealed class Electronico : Material
{
    private const int PuntosPorEntrega = 60;

    public Electronico(string nombre = "Residuo electrónico")
        : base(nombre, puntosPorKilo: 6m, co2EvitadoPorKilo: 1.4m)
    {
    }

    public override string Categoria => "Electrónico";

    public override string Preparacion => "Sin datos personales en el equipo. Las baterías se entregan aparte.";

    public override int CalcularPuntos(decimal kilos)
    {
        decimal puntos = PuntosPorEntrega + (kilos * PuntosPorKilo);
        return (int)Math.Round(puntos, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Mantener un electrónico fuera del relleno evita más emisiones que su peso directo,
    /// porque también se recuperan metales que ya no hay que extraer.
    /// </summary>
    public override decimal CalcularCo2Evitado(decimal kilos)
        => Math.Round(kilos * Co2EvitadoPorKilo * 1.25m, 2);

    public override string GenerarResumen()
        => $"{Nombre} ({Categoria}) — {PuntosPorEntrega} pts por entrega + {PuntosPorKilo:0.##} pts/kg";
}

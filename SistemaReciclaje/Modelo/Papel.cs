namespace SistemaReciclaje.Modelo;

/// <summary>
/// Papel y cartón. Ocupa mucho espacio en el camión, así que se premia
/// al vecino que junta y entrega de una sola vez en lugar de traer un kilo cada semana.
/// </summary>
public sealed class Papel : Material
{
    private const decimal KilosParaBono = 10m;
    private const decimal FactorBono = 1.10m;

    public Papel(string nombre = "Papel y cartón")
        : base(nombre, puntosPorKilo: 5m, co2EvitadoPorKilo: 0.9m)
    {
    }

    public override string Categoria => "Papel";

    public override string Preparacion => "Seco, sin grasa y con las cajas desarmadas.";

    public override int CalcularPuntos(decimal kilos)
    {
        decimal puntos = kilos * PuntosPorKilo;

        if (kilos >= KilosParaBono)
            puntos *= FactorBono;

        return (int)Math.Round(puntos, MidpointRounding.AwayFromZero);
    }
}

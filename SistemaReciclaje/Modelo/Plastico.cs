namespace SistemaReciclaje.Modelo;

/// <summary>
/// Plástico PET y HDPE. El PET limpio se paga completo; si llega sucio el centro
/// tiene que lavarlo antes de venderlo, entonces se reconoce menos.
/// </summary>
public sealed class Plastico : Material
{
    private const decimal FactorSucio = 0.75m;

    public Plastico(string nombre = "Plástico PET")
        : base(nombre, puntosPorKilo: 8m, co2EvitadoPorKilo: 1.5m)
    {
    }

    /// <summary>Lo marca el encargado del centro al recibir la entrega.</summary>
    public bool RequiereLavado { get; set; }

    public override string Categoria => "Plástico";

    public override string Preparacion => "Enjuagado, sin tapa y aplastado.";

    public override int CalcularPuntos(decimal kilos)
    {
        decimal puntos = kilos * PuntosPorKilo;

        if (RequiereLavado)
            puntos *= FactorSucio;

        return (int)Math.Round(puntos, MidpointRounding.AwayFromZero);
    }
}

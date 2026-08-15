namespace SistemaReciclaje.Modelo;

/// <summary>
/// Vidrio. Es pesado y vale poco por kilo, pero se recicla infinitas veces sin perder calidad.
/// </summary>
public sealed class Vidrio : Material
{
    public Vidrio(string nombre = "Vidrio")
        : base(nombre, puntosPorKilo: 4m, co2EvitadoPorKilo: 0.3m)
    {
    }

    public override string Categoria => "Vidrio";

    public override string Preparacion => "Sin tapas ni residuos. No se reciben espejos ni vidrio plano.";

    public override int CalcularPuntos(decimal kilos)
        => (int)Math.Round(kilos * PuntosPorKilo, MidpointRounding.AwayFromZero);
}

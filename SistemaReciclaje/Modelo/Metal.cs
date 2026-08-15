namespace SistemaReciclaje.Modelo;

/// <summary>
/// Chatarra y latas. El aluminio se separa del resto porque reciclarlo usa mucha menos
/// energía que producirlo desde bauxita, y eso se refleja tanto en los puntos como en el CO2.
/// </summary>
public sealed class Metal : Material
{
    public Metal(string nombre, bool esAluminio)
        : base(nombre, puntosPorKilo: 12m, co2EvitadoPorKilo: 1.8m)
    {
        EsAluminio = esAluminio;

        if (esAluminio)
        {
            // Se ajusta la tarifa heredada desde la hija: para eso el set es protected.
            PuntosPorKilo = 18m;
            Co2EvitadoPorKilo = 8.1m;
        }
    }

    public bool EsAluminio { get; private set; }

    public override string Categoria => "Metal";

    public override string Preparacion => "Latas enjuagadas y aplastadas. La chatarra sin aceite ni pintura fresca.";

    public override int CalcularPuntos(decimal kilos)
        => (int)Math.Round(kilos * PuntosPorKilo, MidpointRounding.AwayFromZero);

    public override string GenerarResumen()
        => base.GenerarResumen() + (EsAluminio ? " · aluminio" : string.Empty);
}

namespace SistemaReciclaje.Modelo;

/// <summary>
/// Premio del catálogo. El stock es lo que evita prometer algo que ya no existe.
/// </summary>
public class Recompensa : IIdentificable, IReportable
{
    private int _stock;

    public Recompensa(string nombre, string patrocinador, int costoPuntos, int stock)
    {
        if (costoPuntos <= 0)
            throw new ArgumentException("El costo en puntos debe ser mayor a cero.");

        Nombre = nombre;
        Patrocinador = patrocinador;
        CostoPuntos = costoPuntos;
        _stock = stock;
        Activa = true;
    }

    public int Id { get; set; }

    public string Nombre { get; private set; }

    public string Patrocinador { get; private set; }

    public int CostoPuntos { get; private set; }

    public int Stock => _stock;

    public bool Activa { get; set; }

    public bool HayDisponible => Activa && _stock > 0;

    public void Descontar()
    {
        if (_stock <= 0)
            throw new Excepciones.RecompensaNoDisponibleException(Nombre);

        _stock--;
    }

    public void Reabastecer(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad a reabastecer debe ser mayor a cero.");

        _stock += cantidad;
    }

    public string GenerarResumen()
        => $"{Nombre} — {CostoPuntos} pts · {Patrocinador} · quedan {Stock}";

    public override string ToString() => GenerarResumen();
}

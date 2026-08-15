namespace SistemaReciclaje.Modelo;

/// <summary>
/// Punto físico donde el vecino entrega el material.
/// </summary>
public class CentroAcopio : IIdentificable, IReportable
{
    public CentroAcopio(string nombre, string distrito, string horario)
    {
        Nombre = nombre;
        Distrito = distrito;
        Horario = horario;
        Activo = true;
    }

    public int Id { get; set; }

    public string Nombre { get; private set; }

    public string Distrito { get; private set; }

    public string Horario { get; private set; }

    public bool Activo { get; set; }

    public string GenerarResumen() => $"{Nombre} — {Distrito} ({Horario})";

    public override string ToString() => GenerarResumen();
}

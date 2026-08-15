namespace SistemaReciclaje.Modelo;

/// <summary>
/// Una entrega concreta: quién trajo qué, cuánto, dónde y cuántos puntos generó.
/// Los puntos se guardan en el registro y no se recalculan después, porque si mañana
/// cambia la tarifa no se le puede modificar el historial al vecino.
/// </summary>
public class RegistroReciclaje : IIdentificable, IReportable
{
    public RegistroReciclaje(Usuario usuario, Material material, decimal kilos, CentroAcopio centro, DateTime fecha)
    {
        if (kilos <= 0)
            throw new ArgumentException("La cantidad entregada debe ser mayor a cero.");

        Usuario = usuario;
        Material = material;
        Kilos = kilos;
        Centro = centro;
        Fecha = fecha;

        // Aquí actúa el polimorfismo: la variable es de tipo Material,
        // pero se ejecuta la fórmula de la clase concreta que se recibió.
        PuntosGenerados = material.CalcularPuntos(kilos);
        Co2Evitado = material.CalcularCo2Evitado(kilos);
    }

    public int Id { get; set; }

    public Usuario Usuario { get; private set; }

    public Material Material { get; private set; }

    public decimal Kilos { get; private set; }

    public CentroAcopio Centro { get; private set; }

    public DateTime Fecha { get; private set; }

    public int PuntosGenerados { get; private set; }

    public decimal Co2Evitado { get; private set; }

    public string GenerarResumen()
        => $"{Fecha:dd/MM/yyyy} · {Material.Nombre} · {Kilos:0.##} kg · +{PuntosGenerados} pts · {Centro.Nombre}";

    public override string ToString() => GenerarResumen();
}

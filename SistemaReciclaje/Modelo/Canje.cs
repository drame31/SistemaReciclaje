namespace SistemaReciclaje.Modelo;

/// <summary>
/// Comprobante de que un vecino cambió puntos por una recompensa.
/// El código es lo que presenta en el comercio patrocinador.
/// </summary>
public class Canje : IIdentificable, IReportable
{
    public Canje(Usuario usuario, Recompensa recompensa, DateTime fecha)
    {
        Usuario = usuario;
        Recompensa = recompensa;
        Fecha = fecha;
        PuntosDebitados = recompensa.CostoPuntos;
        Codigo = GenerarCodigo(usuario, fecha);
    }

    public int Id { get; set; }

    public Usuario Usuario { get; private set; }

    public Recompensa Recompensa { get; private set; }

    public DateTime Fecha { get; private set; }

    public int PuntosDebitados { get; private set; }

    public string Codigo { get; private set; }

    private static string GenerarCodigo(Usuario usuario, DateTime fecha)
    {
        string iniciales = usuario.Nombre.Length >= 2
            ? usuario.Nombre[..2].ToUpperInvariant()
            : "XX";

        return $"RC-{iniciales}{fecha:yyMMdd}-{Random.Shared.Next(100, 999)}";
    }

    public string GenerarResumen()
        => $"{Codigo} · {Recompensa.Nombre} · -{PuntosDebitados} pts · {Fecha:dd/MM/yyyy}";

    public override string ToString() => GenerarResumen();
}

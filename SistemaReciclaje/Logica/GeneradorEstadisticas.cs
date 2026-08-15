using System.Text;
using SistemaReciclaje.Datos;
using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Logica;

/// <summary>
/// Arma los reportes de la comunidad. Implementa IReportable igual que las entidades,
/// así la capa de presentación llama siempre al mismo método sin importar qué le pase.
/// </summary>
public class GeneradorEstadisticas : IReportable
{
    private readonly ContextoDatos _contexto;

    public GeneradorEstadisticas(ContextoDatos contexto)
    {
        _contexto = contexto;
    }

    public decimal TotalKilos()
        => _contexto.Registros.ObtenerTodos().Sum(r => r.Kilos);

    public decimal TotalCo2Evitado()
        => _contexto.Registros.ObtenerTodos().Sum(r => r.Co2Evitado);

    public int TotalEntregas() => _contexto.Registros.Cantidad;

    public int TotalPuntosOtorgados()
        => _contexto.Registros.ObtenerTodos().Sum(r => r.PuntosGenerados);

    /// <summary>
    /// Agrupa por categoría en vez de por material puntual: al vecino le sirve más
    /// saber que "el 40% es papel" que ver periódico y cartón separados.
    /// </summary>
    public List<ResumenMaterial> ResumenPorCategoria()
    {
        List<RegistroReciclaje> registros = _contexto.Registros.ObtenerTodos();
        decimal total = registros.Sum(r => r.Kilos);

        return registros
            .GroupBy(r => r.Material.Categoria)
            .Select(g => new ResumenMaterial
            {
                Categoria = g.Key,
                Kilos = g.Sum(r => r.Kilos),
                Entregas = g.Count(),
                Puntos = g.Sum(r => r.PuntosGenerados),
                Co2Evitado = g.Sum(r => r.Co2Evitado),
                Porcentaje = total == 0 ? 0 : Math.Round(g.Sum(r => r.Kilos) / total * 100, 1)
            })
            .OrderByDescending(x => x.Kilos)
            .ToList();
    }

    public List<ResumenMaterial> ResumenPorCentro()
    {
        List<RegistroReciclaje> registros = _contexto.Registros.ObtenerTodos();
        decimal total = registros.Sum(r => r.Kilos);

        return registros
            .GroupBy(r => r.Centro.Nombre)
            .Select(g => new ResumenMaterial
            {
                Categoria = g.Key,
                Kilos = g.Sum(r => r.Kilos),
                Entregas = g.Count(),
                Puntos = g.Sum(r => r.PuntosGenerados),
                Co2Evitado = g.Sum(r => r.Co2Evitado),
                Porcentaje = total == 0 ? 0 : Math.Round(g.Sum(r => r.Kilos) / total * 100, 1)
            })
            .OrderByDescending(x => x.Kilos)
            .ToList();
    }

    public string GenerarResumen()
    {
        var texto = new StringBuilder();

        texto.AppendLine($"Entregas registradas: {TotalEntregas()}");
        texto.AppendLine($"Material recuperado: {TotalKilos():0.##} kg");
        texto.AppendLine($"Emisiones evitadas (estimado): {TotalCo2Evitado():0.##} kg CO2e");
        texto.Append($"Puntos otorgados: {TotalPuntosOtorgados()}");

        return texto.ToString();
    }
}

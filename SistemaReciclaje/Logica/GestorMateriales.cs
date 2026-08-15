using SistemaReciclaje.Datos;
using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Logica;

public class GestorMateriales
{
    private readonly ContextoDatos _contexto;

    public GestorMateriales(ContextoDatos contexto)
    {
        _contexto = contexto;
    }

    public List<Material> ObtenerActivos()
        => _contexto.Materiales.Filtrar(m => m.Activo);

    public Material ObtenerPorId(int id) => _contexto.Materiales.ObtenerPorId(id);

    public List<CentroAcopio> ObtenerCentrosActivos()
        => _contexto.Centros.Filtrar(c => c.Activo);

    public CentroAcopio ObtenerCentroPorId(int id) => _contexto.Centros.ObtenerPorId(id);

    /// <summary>
    /// Simulación previa para que el vecino sepa cuánto va a recibir antes de entregar.
    /// No toca ningún dato, solo consulta la fórmula del material.
    /// </summary>
    public int Simular(int materialId, decimal kilos)
    {
        Material material = ObtenerPorId(materialId);
        return material.CalcularPuntos(kilos);
    }
}

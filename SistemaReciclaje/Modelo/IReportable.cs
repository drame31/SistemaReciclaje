namespace SistemaReciclaje.Modelo;

/// <summary>
/// Objetos capaces de describirse en texto para mostrarlos en pantalla o en un reporte.
/// </summary>
public interface IReportable
{
    string GenerarResumen();
}

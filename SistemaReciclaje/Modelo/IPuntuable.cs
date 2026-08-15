namespace SistemaReciclaje.Modelo;

/// <summary>
/// Contrato para cualquier cosa que otorgue puntos según una cantidad entregada.
/// Hoy solo lo implementan los materiales, pero deja la puerta abierta a que
/// después se premien otras acciones (asistir a una jornada, llevar el envase propio, etc.).
/// </summary>
public interface IPuntuable
{
    int CalcularPuntos(decimal cantidad);
}

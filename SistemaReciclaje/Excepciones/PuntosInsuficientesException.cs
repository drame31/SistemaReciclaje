namespace SistemaReciclaje.Excepciones;

public class PuntosInsuficientesException : ReciclajeException
{
    public PuntosInsuficientesException(int disponibles, int requeridos)
        : base($"Te faltan {requeridos - disponibles} puntos. Tenés {disponibles} y el canje pide {requeridos}.")
    {
        Disponibles = disponibles;
        Requeridos = requeridos;
    }

    public int Disponibles { get; }

    public int Requeridos { get; }
}

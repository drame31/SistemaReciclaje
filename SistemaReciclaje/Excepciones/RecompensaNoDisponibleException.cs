namespace SistemaReciclaje.Excepciones;

public class RecompensaNoDisponibleException : ReciclajeException
{
    public RecompensaNoDisponibleException(string nombreRecompensa)
        : base($"La recompensa \"{nombreRecompensa}\" ya no tiene existencias.")
    {
        NombreRecompensa = nombreRecompensa;
    }

    public string NombreRecompensa { get; }
}

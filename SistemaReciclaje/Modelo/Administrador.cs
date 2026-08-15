namespace SistemaReciclaje.Modelo;

/// <summary>
/// Encargado del centro de acopio o de la municipalidad.
/// No acumula puntos: su trabajo es habilitar materiales, recompensas y revisar estadísticas.
/// </summary>
public class Administrador : Persona
{
    public Administrador(string cedula, string nombre, string correo, string institucion)
        : base(cedula, nombre, correo)
    {
        Institucion = institucion;
    }

    public string Institucion { get; private set; }

    public override string Rol => "Administrador";

    public override string GenerarResumen()
        => $"{Nombre} — {Rol} de {Institucion}";
}

namespace SistemaReciclaje.Modelo;

/// <summary>
/// Clase base abstracta de las personas del sistema.
/// No tiene sentido instanciar una "Persona" suelta: siempre es un vecino o un administrador.
/// </summary>
public abstract class Persona : IIdentificable, IReportable
{
    private string _cedula = string.Empty;
    private string _nombre = string.Empty;

    protected Persona(string cedula, string nombre, string correo)
    {
        Cedula = cedula;
        Nombre = nombre;
        Correo = correo;
        FechaRegistro = DateTime.Now;
    }

    public int Id { get; set; }

    // La validación vive en el set, así ninguna capa puede meter una cédula vacía.
    public string Cedula
    {
        get => _cedula;
        private set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 9)
                throw new ArgumentException("La cédula debe tener al menos 9 dígitos.");
            _cedula = value.Trim();
        }
    }

    public string Nombre
    {
        get => _nombre;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre no puede quedar vacío.");
            _nombre = value.Trim();
        }
    }

    public string Correo { get; private set; }

    public DateTime FechaRegistro { get; private set; }

    /// <summary>Cada hija dice qué papel cumple dentro del programa.</summary>
    public abstract string Rol { get; }

    public virtual string GenerarResumen() => $"{Nombre} — {Rol} (cédula {Cedula})";

    public override string ToString() => GenerarResumen();
}

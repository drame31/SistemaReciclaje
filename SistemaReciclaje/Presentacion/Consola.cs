namespace SistemaReciclaje.Presentacion;

/// <summary>
/// Utilidades de entrada y salida. Están aparte para que el menú no se llene
/// de validaciones repetidas de Console.ReadLine.
/// </summary>
public static class Consola
{
    /// <summary>
    /// Console.Clear() revienta si la salida está redirigida a un archivo o a otro proceso.
    /// Cuando eso pasa se separa con líneas en blanco y el programa sigue.
    /// </summary>
    public static void Limpiar()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            Console.WriteLine();
            Console.WriteLine();
        }
    }

    public static void Titulo(string texto)
    {
        Console.WriteLine();
        Console.WriteLine(texto.ToUpperInvariant());
        Console.WriteLine(new string('-', texto.Length));
    }

    public static void Exito(string texto) => Escribir(texto, ConsoleColor.Green);

    public static void Error(string texto) => Escribir(texto, ConsoleColor.Red);

    public static void Aviso(string texto) => Escribir(texto, ConsoleColor.Yellow);

    private static void Escribir(string texto, ConsoleColor color)
    {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(texto);
        Console.ForegroundColor = original;
    }

    public static string LeerTexto(string etiqueta)
    {
        while (true)
        {
            Console.Write($"{etiqueta}: ");
            string? valor = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(valor))
                return valor.Trim();

            Error("No puede quedar vacío.");
        }
    }

    public static int LeerEntero(string etiqueta)
    {
        while (true)
        {
            Console.Write($"{etiqueta}: ");

            if (int.TryParse(Console.ReadLine(), out int valor))
                return valor;

            Error("Digite un número entero.");
        }
    }

    public static decimal LeerDecimal(string etiqueta)
    {
        while (true)
        {
            Console.Write($"{etiqueta}: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal valor))
                return valor;

            Error("Digite un número. Para decimales use coma o punto según su configuración.");
        }
    }

    public static bool Confirmar(string pregunta)
    {
        Console.Write($"{pregunta} (s/n): ");
        string? respuesta = Console.ReadLine();
        return respuesta?.Trim().ToLowerInvariant() is "s" or "si" or "sí";
    }

    public static void Pausa()
    {
        Console.WriteLine();
        Console.Write("Enter para continuar...");
        Console.ReadLine();
    }
}

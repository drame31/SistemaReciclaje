using System.Text;
using SistemaReciclaje.Datos;
using SistemaReciclaje.Excepciones;
using SistemaReciclaje.Logica;
using SistemaReciclaje.Modelo;
using SistemaReciclaje.Presentacion;

namespace SistemaReciclaje;

/// <summary>
/// Punto de entrada. Solo arma el menú y traduce lo que el usuario digita
/// en llamadas a los gestores; ninguna regla de negocio vive aquí.
/// </summary>
internal class Program
{
    private static readonly ContextoDatos Contexto = new();

    private static readonly GestorUsuarios Usuarios = new(Contexto);
    private static readonly GestorMateriales Materiales = new(Contexto);
    private static readonly GestorReciclaje Reciclaje = new(Contexto);
    private static readonly GestorRecompensas Recompensas = new(Contexto);
    private static readonly GeneradorEstadisticas Estadisticas = new(Contexto);

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        DatosIniciales.Cargar(Contexto);

        bool salir = false;

        while (!salir)
        {
            MostrarMenu();
            string opcion = Consola.LeerTexto("Opción");

            try
            {
                switch (opcion)
                {
                    case "1": RegistrarUsuario(); break;
                    case "2": ListarMateriales(); break;
                    case "3": RegistrarEntrega(); break;
                    case "4": VerEstadoDeCuenta(); break;
                    case "5": VerCatalogo(); break;
                    case "6": CanjearRecompensa(); break;
                    case "7": VerEstadisticas(); break;
                    case "8": VerRanking(); break;
                    case "0": salir = true; break;
                    default:
                        Consola.Error("Esa opción no está en el menú.");
                        break;
                }
            }
            catch (ReciclajeException ex)
            {
                // Errores esperados del dominio: se le explican al usuario y el programa sigue.
                Consola.Error(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Consola.Error(ex.Message);
            }

            if (!salir) Consola.Pausa();
        }

        Console.WriteLine();
        Console.WriteLine("Programa cerrado.");
    }

    private static void MostrarMenu()
    {
        Consola.Limpiar();
        Console.WriteLine("=========================================");
        Console.WriteLine("  PROGRAMA COMUNAL DE RECICLAJE");
        Console.WriteLine("=========================================");
        Console.WriteLine(" 1. Inscribir vecino");
        Console.WriteLine(" 2. Materiales que se reciben");
        Console.WriteLine(" 3. Registrar una entrega");
        Console.WriteLine(" 4. Estado de cuenta de un vecino");
        Console.WriteLine(" 5. Catálogo de recompensas");
        Console.WriteLine(" 6. Canjear puntos");
        Console.WriteLine(" 7. Estadísticas de la comunidad");
        Console.WriteLine(" 8. Vecinos con más puntos");
        Console.WriteLine(" 0. Salir");
        Console.WriteLine();
    }

    private static void RegistrarUsuario()
    {
        Consola.Titulo("Inscripción de vecino");

        string cedula = Consola.LeerTexto("Cédula");
        string nombre = Consola.LeerTexto("Nombre completo");
        string correo = Consola.LeerTexto("Correo");
        string distrito = Consola.LeerTexto("Distrito");

        Usuario usuario = Usuarios.Registrar(cedula, nombre, correo, distrito);

        Consola.Exito($"Listo. Código de vecino: {usuario.Id}");
    }

    private static void ListarMateriales()
    {
        Consola.Titulo("Materiales aceptados");

        // La lista es de Material, pero cada GenerarResumen() que se ejecuta
        // es el de la clase concreta. Eso es polimorfismo en tiempo de ejecución.
        foreach (Material material in Materiales.ObtenerActivos())
        {
            Console.WriteLine($"[{material.Id}] {material.GenerarResumen()}");
            Console.WriteLine($"     Preparación: {material.Preparacion}");
        }
    }

    private static void RegistrarEntrega()
    {
        Consola.Titulo("Registro de entrega");

        Usuario usuario = PedirUsuario();

        Console.WriteLine();
        foreach (Material material in Materiales.ObtenerActivos())
            Console.WriteLine($"  [{material.Id}] {material.Nombre}");

        int materialId = Consola.LeerEntero("Código de material");
        decimal kilos = Consola.LeerDecimal("Kilos entregados");

        // Se le muestra el cálculo antes de confirmar, para que no haya reclamos después.
        int estimado = Materiales.Simular(materialId, kilos);
        Consola.Aviso($"Esta entrega otorga {estimado} puntos.");

        if (!Consola.Confirmar("¿Confirma el registro?"))
        {
            Consola.Aviso("Registro cancelado.");
            return;
        }

        Console.WriteLine();
        foreach (CentroAcopio centro in Materiales.ObtenerCentrosActivos())
            Console.WriteLine($"  [{centro.Id}] {centro.GenerarResumen()}");

        int centroId = Consola.LeerEntero("Código del centro");

        RegistroReciclaje registro = Reciclaje.Registrar(usuario.Id, materialId, kilos, centroId);

        Consola.Exito($"Registrado: {registro.GenerarResumen()}");
        Console.WriteLine($"Saldo actual: {usuario.PuntosDisponibles} puntos (nivel {usuario.Nivel})");
    }

    private static void VerEstadoDeCuenta()
    {
        Consola.Titulo("Estado de cuenta");

        Usuario usuario = PedirUsuario();

        Console.WriteLine();
        Console.WriteLine(usuario.GenerarResumen());
        Console.WriteLine($"Emisiones evitadas: {usuario.Co2Evitado:0.##} kg CO2e");

        List<RegistroReciclaje> registros = Reciclaje.ObtenerPorUsuario(usuario.Id);

        Console.WriteLine();
        Console.WriteLine($"Entregas ({registros.Count}):");

        if (registros.Count == 0)
            Console.WriteLine("  Todavía no tiene entregas registradas.");

        foreach (RegistroReciclaje registro in registros)
            Console.WriteLine($"  {registro.GenerarResumen()}");

        List<Canje> canjes = Recompensas.ObtenerPorUsuario(usuario.Id);

        if (canjes.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine($"Canjes ({canjes.Count}):");

            foreach (Canje canje in canjes)
                Console.WriteLine($"  {canje.GenerarResumen()}");
        }
    }

    private static void VerCatalogo()
    {
        Consola.Titulo("Catálogo de recompensas");

        foreach (Recompensa recompensa in Recompensas.ObtenerCatalogo())
        {
            string etiqueta = recompensa.HayDisponible ? string.Empty : "  (agotada)";
            Console.WriteLine($"[{recompensa.Id}] {recompensa.GenerarResumen()}{etiqueta}");
        }
    }

    private static void CanjearRecompensa()
    {
        Consola.Titulo("Canje de puntos");

        Usuario usuario = PedirUsuario();
        Console.WriteLine($"Saldo: {usuario.PuntosDisponibles} puntos");

        List<Recompensa> disponibles = Recompensas.ObtenerDisponiblesPara(usuario);

        if (disponibles.Count == 0)
        {
            Consola.Aviso("Con el saldo actual todavía no alcanza para ninguna recompensa.");
            return;
        }

        Console.WriteLine();
        foreach (Recompensa recompensa in disponibles)
            Console.WriteLine($"  [{recompensa.Id}] {recompensa.GenerarResumen()}");

        int recompensaId = Consola.LeerEntero("Código de recompensa");

        Canje canje = Recompensas.Canjear(usuario.Id, recompensaId);

        Consola.Exito($"Canje confirmado: {canje.GenerarResumen()}");
        Console.WriteLine($"Saldo restante: {usuario.PuntosDisponibles} puntos");
        Console.WriteLine("Presente el código en el comercio patrocinador.");
    }

    private static void VerEstadisticas()
    {
        Consola.Titulo("Estadísticas de la comunidad");

        Console.WriteLine(Estadisticas.GenerarResumen());

        Console.WriteLine();
        Console.WriteLine("Por categoría de material:");
        Console.WriteLine($"{"Categoría",-14}{"Kilos",10}{"Entregas",10}{"% del total",13}");

        foreach (ResumenMaterial fila in Estadisticas.ResumenPorCategoria())
        {
            Console.WriteLine(
                $"{fila.Categoria,-14}{fila.Kilos,10:0.##}{fila.Entregas,10}{fila.Porcentaje,12:0.#}%");
            Console.WriteLine($"  {Barra(fila.Porcentaje)}");
        }

        Console.WriteLine();
        Console.WriteLine("Por centro de acopio:");

        foreach (ResumenMaterial fila in Estadisticas.ResumenPorCentro())
            Console.WriteLine($"  {fila.Categoria,-38}{fila.Kilos,8:0.##} kg  ({fila.Porcentaje:0.#}%)");
    }

    private static void VerRanking()
    {
        Consola.Titulo("Vecinos con más puntos");

        int posicion = 1;

        foreach (Usuario usuario in Usuarios.ObtenerRanking())
        {
            Console.WriteLine($"{posicion}. {usuario.Nombre} — {usuario.PuntosHistoricos} pts (nivel {usuario.Nivel})");
            posicion++;
        }
    }

    /// <summary>
    /// Deja identificar al vecino por cédula o por su código, porque en el mostrador
    /// nadie se acuerda del consecutivo pero la cédula siempre la trae.
    /// </summary>
    private static Usuario PedirUsuario()
    {
        string entrada = Consola.LeerTexto("Cédula o código del vecino");

        Usuario? usuario = Usuarios.BuscarPorCedula(entrada);

        if (usuario is null && int.TryParse(entrada, out int id))
            usuario = Usuarios.ObtenerPorId(id);

        if (usuario is null)
            throw new ReciclajeException("Ese vecino no está inscrito en el programa.");

        return usuario;
    }

    private static string Barra(decimal porcentaje)
    {
        int bloques = (int)Math.Round(porcentaje / 4);
        return new string('#', Math.Max(bloques, 1));
    }
}

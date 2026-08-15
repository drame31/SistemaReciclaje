using SistemaReciclaje.Modelo;

namespace SistemaReciclaje.Datos;

/// <summary>
/// Carga de arranque. Sin esto el programa abre vacío y no se puede probar nada.
/// Es el mismo contenido que el script 03_DatosIniciales.sql.
/// </summary>
public static class DatosIniciales
{
    public static void Cargar(ContextoDatos contexto)
    {
        CargarMateriales(contexto);
        CargarCentros(contexto);
        CargarRecompensas(contexto);
        CargarPersonas(contexto);
    }

    private static void CargarMateriales(ContextoDatos contexto)
    {
        // La lista es de Material (el tipo base) aunque cada elemento sea de una hija distinta.
        contexto.Materiales.Agregar(new Papel());
        contexto.Materiales.Agregar(new Papel("Periódico"));
        contexto.Materiales.Agregar(new Plastico());
        contexto.Materiales.Agregar(new Plastico("Plástico HDPE"));
        contexto.Materiales.Agregar(new Vidrio());
        contexto.Materiales.Agregar(new Metal("Lata de aluminio", esAluminio: true));
        contexto.Materiales.Agregar(new Metal("Chatarra ferrosa", esAluminio: false));
        contexto.Materiales.Agregar(new Electronico());
    }

    private static void CargarCentros(ContextoDatos contexto)
    {
        contexto.Centros.Agregar(new CentroAcopio("Centro de Acopio Municipal", "San Rafael", "L-V 8:00 a 16:00"));
        contexto.Centros.Agregar(new CentroAcopio("Escuela República de Panamá", "Concepción", "Sábados 8:00 a 12:00"));
        contexto.Centros.Agregar(new CentroAcopio("Plaza de deportes", "San Juan", "Último domingo del mes"));
    }

    private static void CargarRecompensas(ContextoDatos contexto)
    {
        contexto.Recompensas.Agregar(new Recompensa("Bolsa reutilizable", "Municipalidad", 300, 40));
        contexto.Recompensas.Agregar(new Recompensa("Descuento 10% en feria del agricultor", "Feria local", 500, 25));
        contexto.Recompensas.Agregar(new Recompensa("Abono orgánico 5 kg", "Vivero municipal", 800, 15));
        contexto.Recompensas.Agregar(new Recompensa("Rebaja de ¢5.000 en tributos municipales", "Municipalidad", 2500, 10));
        contexto.Recompensas.Agregar(new Recompensa("Árbol frutal", "Vivero municipal", 1200, 0));
    }

    private static void CargarPersonas(ContextoDatos contexto)
    {
        contexto.Administradores.Agregar(
            new Administrador("112340567", "Marcela Rojas", "mrojas@muni.go.cr", "Municipalidad"));

        Usuario ana = contexto.Usuarios.Agregar(
            new Usuario("108970342", "Ana Solís", "ana.solis@correo.cr", "San Rafael"));

        Usuario luis = contexto.Usuarios.Agregar(
            new Usuario("205670881", "Luis Vargas", "lvargas@correo.cr", "Concepción"));

        contexto.Usuarios.Agregar(
            new Usuario("304450219", "Karla Méndez", "kmendez@correo.cr", "San Juan"));

        // Historial de los últimos meses. Sin esto las estadísticas arrancan en cero
        // y no se puede probar el canje, que es lo que pide saldo acumulado.
        RegistrarHistorico(contexto, ana, materialId: 5, kilos: 22.0m, centroId: 1, diasAtras: 62);
        RegistrarHistorico(contexto, ana, materialId: 1, kilos: 20.0m, centroId: 1, diasAtras: 45);
        RegistrarHistorico(contexto, ana, materialId: 8, kilos: 6.0m, centroId: 2, diasAtras: 40);
        RegistrarHistorico(contexto, ana, materialId: 6, kilos: 9.5m, centroId: 1, diasAtras: 34);
        RegistrarHistorico(contexto, ana, materialId: 3, kilos: 14.0m, centroId: 1, diasAtras: 28);
        RegistrarHistorico(contexto, ana, materialId: 1, kilos: 12.5m, centroId: 1, diasAtras: 21);
        RegistrarHistorico(contexto, ana, materialId: 6, kilos: 3.2m, centroId: 1, diasAtras: 14);
        RegistrarHistorico(contexto, ana, materialId: 3, kilos: 5.0m, centroId: 2, diasAtras: 5);

        RegistrarHistorico(contexto, luis, materialId: 7, kilos: 20.0m, centroId: 3, diasAtras: 50);
        RegistrarHistorico(contexto, luis, materialId: 2, kilos: 15.0m, centroId: 2, diasAtras: 33);
        RegistrarHistorico(contexto, luis, materialId: 4, kilos: 6.0m, centroId: 2, diasAtras: 17);
        RegistrarHistorico(contexto, luis, materialId: 5, kilos: 18.0m, centroId: 2, diasAtras: 10);
        RegistrarHistorico(contexto, luis, materialId: 8, kilos: 4.5m, centroId: 1, diasAtras: 3);

        // Karla se acaba de inscribir: sirve para ver cómo se comporta la pantalla sin datos.
    }

    private static void RegistrarHistorico(
        ContextoDatos contexto, Usuario usuario, int materialId, decimal kilos, int centroId, int diasAtras)
    {
        Material material = contexto.Materiales.ObtenerPorId(materialId);
        CentroAcopio centro = contexto.Centros.ObtenerPorId(centroId);

        var registro = new RegistroReciclaje(usuario, material, kilos, centro, DateTime.Now.AddDays(-diasAtras));

        contexto.Registros.Agregar(registro);
        usuario.Acreditar(registro.PuntosGenerados, registro.Kilos, registro.Co2Evitado);
    }
}

# Conceptos de POO aplicados

Dónde está cada concepto dentro del proyecto y por qué se usó ahí. No se agregó ninguno
solo por cumplir: cada uno resuelve algo concreto del enunciado.

| Concepto | Dónde | Qué resuelve |
| --- | --- | --- |
| Abstracción | `Modelo/Persona.cs`, `Modelo/Material.cs` | No existe "un material" genérico ni "una persona" suelta |
| Herencia | `Usuario`/`Administrador`, y las 5 hijas de `Material` | Comparten datos y comportamiento sin repetir código |
| Polimorfismo | `CalcularPuntos`, `GenerarResumen` | Cada material se paga distinto sin un `switch` gigante |
| Encapsulamiento | Propiedades con `private set` y campos privados | El saldo no se puede alterar desde afuera |
| Interfaces | `IIdentificable`, `IPuntuable`, `IReportable` | Contratos que cruzan jerarquías distintas |
| Sobrecarga | `GestorReciclaje.Registrar` | Dos formas de registrar: con fecha y sin ella |
| Genéricos | `Datos/Repositorio<T>` | Un solo repositorio para las siete entidades |
| Excepciones propias | `Excepciones/` | Separar error del usuario de error del programa |
| Miembros estáticos | `DatosIniciales`, `Consola` | Utilidades que no necesitan instancia |
| Composición | `RegistroReciclaje` | Une usuario, material y centro en un hecho |

---

## 1. Abstracción

`Material` es abstracta porque no tiene sentido instanciarla: siempre se recibe papel,
plástico, vidrio, metal o electrónicos, y cada uno se paga con una regla distinta.

```csharp
public abstract class Material : IIdentificable, IPuntuable, IReportable
{
    public abstract string Categoria { get; }
    public abstract string Preparacion { get; }
    public abstract int CalcularPuntos(decimal kilos);

    public virtual decimal CalcularCo2Evitado(decimal kilos)
        => Math.Round(kilos * Co2EvitadoPorKilo, 2);
}
```

La diferencia entre `abstract` y `virtual` acá es intencional:

- `CalcularPuntos` es **abstracto**: no hay una fórmula por defecto que sirva, cada hija
  está obligada a definir la suya.
- `CalcularCo2Evitado` es **virtual**: la fórmula general (kilos × factor) sirve para
  cuatro de los cinco materiales, y solo `Electronico` la sobrescribe.

Lo mismo pasa con `Persona`: nadie es "una persona" en el sistema, es vecino o
administrador.

## 2. Herencia

Dos jerarquías:

```
Persona (abstracta)
├── Usuario          → acumula puntos, tiene distrito y nivel
└── Administrador    → tiene institución, no acumula puntos

Material (abstracta)
├── Papel            → bono del 10% si entrega 10 kg o más
├── Plastico         → penalización del 25% si llega sin enjuagar
├── Vidrio           → tarifa plana
├── Metal            → tarifa distinta si es aluminio
└── Electronico      → fijo por entrega + peso
```

Cédula, nombre, correo y fecha de registro se escriben **una sola vez**, en `Persona`.
Las hijas solo agregan lo suyo y llaman al constructor de la base:

```csharp
public Usuario(string cedula, string nombre, string correo, string distrito)
    : base(cedula, nombre, correo)
{
    Distrito = distrito;
}
```

`Metal` muestra otro uso de la herencia: ajusta desde la hija una propiedad heredada,
que es posible porque el `set` es `protected`.

```csharp
public Metal(string nombre, bool esAluminio)
    : base(nombre, puntosPorKilo: 12m, co2EvitadoPorKilo: 1.8m)
{
    EsAluminio = esAluminio;

    if (esAluminio)
    {
        PuntosPorKilo = 18m;
        Co2EvitadoPorKilo = 8.1m;
    }
}
```

Las cinco hijas de `Material` son `sealed`: no hay razón para heredar de `Papel`, y
cerrarlas deja claro dónde termina la jerarquía.

## 3. Polimorfismo

Es el concepto que sostiene el diseño. En `RegistroReciclaje` la variable es de tipo
`Material` —el tipo base—, pero en tiempo de ejecución se ejecuta la fórmula de la clase
concreta que se recibió:

```csharp
public RegistroReciclaje(Usuario usuario, Material material, decimal kilos, ...)
{
    PuntosGenerados = material.CalcularPuntos(kilos);
    Co2Evitado = material.CalcularCo2Evitado(kilos);
}
```

Ese constructor no sabe ni le importa si le llegó `Papel` o `Electronico`. Sin
polimorfismo esto sería un `switch` por tipo de material que habría que tocar cada vez
que se agregue uno nuevo; así, **agregar un material es crear una clase y nada más**.

Se ve igual al listar el catálogo, donde cada `GenerarResumen()` que se ejecuta es el de
su propia clase:

```csharp
foreach (Material material in Materiales.ObtenerActivos())
    Console.WriteLine($"[{material.Id}] {material.GenerarResumen()}");
```

`Metal` además reutiliza la implementación del padre y le agrega algo, en vez de
reescribirla:

```csharp
public override string GenerarResumen()
    => base.GenerarResumen() + (EsAluminio ? " · aluminio" : string.Empty);
```

## 4. Encapsulamiento

El saldo de puntos es el dato más delicado del sistema, así que no se expone:

```csharp
private int _puntosDisponibles;

public int PuntosDisponibles => _puntosDisponibles;

public void Debitar(int puntos)
{
    if (puntos <= 0) throw new ArgumentException("El monto a debitar debe ser mayor a cero.");
    if (puntos > _puntosDisponibles)
        throw new PuntosInsuficientesException(_puntosDisponibles, puntos);

    _puntosDisponibles -= puntos;
}
```

No hay forma de escribir `usuario.PuntosDisponibles = 99999`. La única puerta son
`Acreditar` y `Debitar`, y las dos validan antes de tocar el campo.

La validación también vive dentro de las propiedades, no en quien las llama:

```csharp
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
```

Así ninguna capa —consola, lógica o datos— puede meter una cédula inválida, aunque se
les olvide revisarla.

Los tres niveles de acceso se usan con intención:

| Modificador | Ejemplo | Por qué |
| --- | --- | --- |
| `private` | `_puntosDisponibles` | Solo la clase lo toca |
| `protected` | `set` de `PuntosPorKilo` | Las hijas lo ajustan, nadie más |
| `public` | `CalcularPuntos` | Es la operación que ofrece el objeto |

## 5. Propiedades calculadas

`Nivel` y `HayDisponible` no se guardan: se derivan cuando se piden.

```csharp
public string Nivel
{
    get
    {
        if (PuntosHistoricos >= 5000) return "Oro";
        if (PuntosHistoricos >= 2000) return "Plata";
        if (PuntosHistoricos >= 500) return "Bronce";
        return "Inicial";
    }
}
```

Si se guardara como campo habría que recalcularlo en cada entrega y quedaría
desactualizado apenas cambien los cortes.

## 6. Interfaces

Tres contratos pequeños, cada uno con un propósito:

```csharp
public interface IIdentificable { int Id { get; set; } }
public interface IPuntuable     { int CalcularPuntos(decimal cantidad); }
public interface IReportable    { string GenerarResumen(); }
```

La ventaja frente a la herencia es que cruzan jerarquías distintas. `IReportable` lo
implementan `Persona`, `Material`, `RegistroReciclaje`, `Recompensa`, `Canje`,
`CentroAcopio` y también `GeneradorEstadisticas`, que no es una entidad sino un servicio.
La capa de presentación puede llamar `GenerarResumen()` sobre cualquiera de ellos sin
saber qué es.

`IPuntuable` está separado de `Material` a propósito: hoy solo puntúan los materiales,
pero si mañana se premia asistir a una jornada de limpieza, esa clase implementa la
interfaz y el resto del sistema no cambia.

## 7. Genéricos

Un solo repositorio sirve para las siete entidades, gracias a la restricción de tipo:

```csharp
public class Repositorio<T> where T : IIdentificable
{
    private readonly List<T> _items = new();
    private int _consecutivo;

    public T Agregar(T item)
    {
        item.Id = ++_consecutivo;
        _items.Add(item);
        return item;
    }

    public T ObtenerPorId(int id)
        => BuscarPorId(id) ?? throw new EntidadNoEncontradaException(NombreEntidad, id);
}
```

El `where T : IIdentificable` es lo que permite escribir `item.Id` dentro de una clase
genérica: sin esa restricción el compilador no sabría que `T` tiene esa propiedad.

## 8. Sobrecarga de métodos

`Registrar` tiene dos firmas. La corta es el caso normal en el mostrador; la larga se usa
cuando el encargado digita entregas de una jornada que ya pasó.

```csharp
public RegistroReciclaje Registrar(int usuarioId, int materialId, decimal kilos, int centroId)
    => Registrar(usuarioId, materialId, kilos, centroId, DateTime.Now);

public RegistroReciclaje Registrar(int usuarioId, int materialId, decimal kilos, int centroId, DateTime fecha)
{
    // validaciones y registro
}
```

La primera no duplica lógica: llama a la segunda con la fecha de hoy.

## 9. Excepciones personalizadas

Hay una jerarquía propia que hereda de `Exception`:

```
Exception
└── ReciclajeException
    ├── PuntosInsuficientesException
    ├── RecompensaNoDisponibleException
    └── EntidadNoEncontradaException
```

Sirve para que la capa de presentación distinga un error del usuario de un error del
programa, y siga corriendo en el primer caso:

```csharp
catch (ReciclajeException ex)
{
    Consola.Error(ex.Message);
}
```

Las excepciones llevan datos, no solo texto, por si quien las captura necesita actuar:

```csharp
public PuntosInsuficientesException(int disponibles, int requeridos)
    : base($"Te faltan {requeridos - disponibles} puntos. ...")
{
    Disponibles = disponibles;
    Requeridos = requeridos;
}
```

## 10. Composición y asociación

`RegistroReciclaje` no guarda IDs sueltos: guarda las referencias a los objetos.

```csharp
public Usuario Usuario { get; private set; }
public Material Material { get; private set; }
public CentroAcopio Centro { get; private set; }
```

Por eso el constructor puede llamar `material.CalcularPuntos(kilos)` directamente. En la
base de datos esas referencias se convierten en llaves foráneas.

`ContextoDatos` es composición pura: agrupa los siete repositorios y los gestores lo
comparten, igual que compartirían una conexión abierta.

## 11. Miembros estáticos y constantes

`DatosIniciales` y `Consola` son clases estáticas: son utilidades, no tiene sentido
instanciarlas. Y los números que definen las reglas están como constantes con nombre, no
sueltos en medio del código:

```csharp
private const decimal KilosParaBono = 10m;
private const decimal FactorBono = 1.10m;
public const decimal KilosMaximosPorEntrega = 500m;
```

Así el `if (kilos >= KilosParaBono)` se lee solo, y cambiar la regla es tocar una línea.

---

## Arquitectura en capas

Los conceptos anteriores se sostienen sobre una separación en cuatro capas, la misma
idea que se usa en un proyecto web con `Modelo` / `Logica` / `Datos`:

```
Presentacion  →  Program.cs, Consola.cs
                 Solo muestra y lee. Ninguna regla de negocio.
      ↓
Logica        →  GestorUsuarios, GestorMateriales, GestorReciclaje,
                 GestorRecompensas, GeneradorEstadisticas
                 Valida y coordina. No sabe cómo se guardan los datos.
      ↓
Datos         →  Repositorio<T>, ContextoDatos, DatosIniciales
                 Guarda y busca. Hoy en memoria; cambiarlo por SQL Server
                 significa reescribir solo esta capa.
      ↓
Modelo        →  Persona, Material y sus hijas, RegistroReciclaje,
                 Recompensa, Canje, CentroAcopio
                 Las entidades y sus reglas propias.
```

La prueba de que la separación funciona: `Program.cs` no calcula puntos en ninguna línea,
y los gestores no saben si los datos están en una `List<T>` o en una tabla.

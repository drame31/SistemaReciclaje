# Diagrama de flujo y pseudocódigo

Se documentan los dos procesos que concentran la lógica del sistema: **registrar una
entrega** (donde se calculan los puntos) y **canjear una recompensa** (donde se descuentan).
El resto de opciones del menú son consultas sin decisiones de negocio.

---

## 1. Flujo general del sistema

```mermaid
flowchart TD
    A([Inicio]) --> B[Cargar materiales, centros,<br/>recompensas y vecinos]
    B --> C[/Mostrar menú/]
    C --> D[/Leer opción/]

    D --> E{¿Qué opción?}
    E -->|1| F[Inscribir vecino]
    E -->|2| G[Listar materiales]
    E -->|3| H[Registrar entrega]
    E -->|4| I[Estado de cuenta]
    E -->|5| J[Ver catálogo]
    E -->|6| K[Canjear puntos]
    E -->|7| L[Estadísticas]
    E -->|8| M[Ranking de vecinos]
    E -->|0| N([Fin])
    E -->|otra| O[/Mostrar: opción inválida/]

    F --> C
    G --> C
    H --> C
    I --> C
    J --> C
    K --> C
    L --> C
    M --> C
    O --> C
```

---

## 2. Registrar una entrega

Es el proceso principal. Nótese que el cálculo de puntos se muestra **antes** de
confirmar: en el mostrador el vecino tiene que poder decir que no si no está de acuerdo.

```mermaid
flowchart TD
    A([Inicio]) --> B[/Leer cédula o código del vecino/]
    B --> C{¿Vecino<br/>inscrito?}
    C -->|No| Z1[/Error: no está inscrito/]
    Z1 --> F([Fin])

    C -->|Sí| D[/Leer materialId y kilos/]
    D --> E{¿kilos > 0?}
    E -->|No| Z2[/Error: debe ser mayor a cero/]
    Z2 --> F

    E -->|Sí| G{¿kilos <= 500?}
    G -->|No| Z3[/Error: excede el tope por entrega/]
    Z3 --> F

    G -->|Sí| H[puntos = CalcularPuntos material, kilos]
    H --> I[/Mostrar: esta entrega otorga N puntos/]
    I --> J{¿Confirma?}
    J -->|No| Z4[/Registro cancelado/]
    Z4 --> F

    J -->|Sí| K[/Leer centroId/]
    K --> L{¿Material y centro<br/>activos?}
    L -->|No| Z5[/Error: no disponible/]
    Z5 --> F

    L -->|Sí| M[co2 = CalcularCO2 material, kilos]
    M --> N[Crear RegistroReciclaje]
    N --> O[Guardar registro]
    O --> P[saldo = saldo + puntos<br/>historico = historico + puntos<br/>kilosAcumulados = kilosAcumulados + kilos]
    P --> Q[/Mostrar comprobante y saldo/]
    Q --> F
```

### Cálculo de puntos según el material

Este es el punto donde el sistema deja de tratar todo igual. En C# cada clase hija de
`Material` sobrescribe `CalcularPuntos`, así que la decisión no está escrita como un
`switch`: la resuelve el polimorfismo. El diagrama muestra la lógica equivalente.

```mermaid
flowchart TD
    A([CalcularPuntos]) --> B{¿Tipo de<br/>material?}

    B -->|Papel| C[puntos = kilos * 5]
    C --> D{¿kilos >= 10?}
    D -->|Sí| E[puntos = puntos * 1.10]
    D -->|No| F[ ]
    E --> G[Redondear]
    F --> G

    B -->|Plástico| H[puntos = kilos * 8]
    H --> I{¿Requiere<br/>lavado?}
    I -->|Sí| J[puntos = puntos * 0.75]
    I -->|No| K[ ]
    J --> G
    K --> G

    B -->|Vidrio| L[puntos = kilos * 4] --> G
    B -->|Metal| M{¿Es aluminio?}
    M -->|Sí| N[puntos = kilos * 18] --> G
    M -->|No| O[puntos = kilos * 12] --> G

    B -->|Electrónico| P[puntos = 60 + kilos * 6] --> G

    G --> Q([Retornar puntos])
```

---

## 3. Canjear una recompensa

El orden de las validaciones importa: primero se revisa el stock y después se debita.
Al revés, un vecino podría quedarse sin puntos y sin premio.

```mermaid
flowchart TD
    A([Inicio]) --> B[/Leer vecino y recompensaId/]
    B --> C{¿Recompensa<br/>activa?}
    C -->|No| Z1[/Error: fuera del catálogo/]
    Z1 --> F([Fin])

    C -->|Sí| D{¿Stock > 0?}
    D -->|No| Z2[/Error: agotada/]
    Z2 --> F

    D -->|Sí| E{¿saldo >=<br/>costoPuntos?}
    E -->|No| Z3[/Error: faltan N puntos/]
    Z3 --> F

    E -->|Sí| G[stock = stock - 1]
    G --> H[saldo = saldo - costoPuntos]
    H --> I[codigo = GenerarCodigo]
    I --> J[Crear y guardar Canje]
    J --> K[/Mostrar código y saldo restante/]
    K --> F
```

---

## 4. Pseudocódigo

### Proceso principal

```
ALGORITMO SistemaReciclaje

VARIABLES
    entero   opcion
    logico   salir

INICIO
    CargarDatosIniciales()
    salir <- FALSO

    MIENTRAS salir = FALSO HACER
        MostrarMenu()
        LEER opcion

        SEGUN opcion HACER
            1: InscribirVecino()
            2: ListarMateriales()
            3: RegistrarEntrega()
            4: MostrarEstadoCuenta()
            5: MostrarCatalogo()
            6: CanjearRecompensa()
            7: MostrarEstadisticas()
            8: MostrarRanking()
            0: salir <- VERDADERO
            DE OTRO MODO:
                ESCRIBIR "Esa opción no está en el menú."
        FIN SEGUN
    FIN MIENTRAS

    ESCRIBIR "Programa cerrado."
FIN
```

### Registrar entrega

```
ALGORITMO RegistrarEntrega

CONSTANTES
    KILOS_MAXIMOS = 500

VARIABLES
    cadena   entrada
    entero   materialId, centroId, puntosGenerados
    real     kilos, co2Evitado
    logico   confirma
    Usuario  vecino
    Material material
    Centro   centro

INICIO
    ESCRIBIR "Cédula o código del vecino:"
    LEER entrada
    vecino <- BuscarVecino(entrada)

    SI vecino = NULO ENTONCES
        ESCRIBIR "Ese vecino no está inscrito en el programa."
        RETORNAR
    FIN SI

    ListarMateriales()
    ESCRIBIR "Código de material:"
    LEER materialId
    ESCRIBIR "Kilos entregados:"
    LEER kilos

    SI kilos <= 0 ENTONCES
        ESCRIBIR "La cantidad entregada debe ser mayor a cero."
        RETORNAR
    FIN SI

    SI kilos > KILOS_MAXIMOS ENTONCES
        ESCRIBIR "Una entrega individual no puede pasar de 500 kg."
        RETORNAR
    FIN SI

    material <- BuscarMaterial(materialId)
    puntosGenerados <- material.CalcularPuntos(kilos)

    ESCRIBIR "Esta entrega otorga ", puntosGenerados, " puntos."
    ESCRIBIR "¿Confirma el registro? (s/n)"
    LEER confirma

    SI confirma = FALSO ENTONCES
        ESCRIBIR "Registro cancelado."
        RETORNAR
    FIN SI

    ListarCentros()
    ESCRIBIR "Código del centro:"
    LEER centroId
    centro <- BuscarCentro(centroId)

    SI material.Activo = FALSO O centro.Activo = FALSO ENTONCES
        ESCRIBIR "El material o el centro no está disponible."
        RETORNAR
    FIN SI

    co2Evitado <- material.CalcularCO2Evitado(kilos)

    GuardarRegistro(vecino, material, centro, kilos, puntosGenerados, co2Evitado, FechaActual())

    vecino.PuntosDisponibles  <- vecino.PuntosDisponibles + puntosGenerados
    vecino.PuntosHistoricos   <- vecino.PuntosHistoricos + puntosGenerados
    vecino.KilosReciclados    <- vecino.KilosReciclados + kilos
    vecino.Co2Evitado         <- vecino.Co2Evitado + co2Evitado

    ESCRIBIR "Registrado. Saldo actual: ", vecino.PuntosDisponibles, " puntos."
FIN
```

### Cálculo de puntos (versión desarrollada)

En el programa esta decisión no existe como tal: cada clase trae su fórmula y el
`SEGUN` lo resuelve el polimorfismo. Se escribe aquí de forma explícita para dejar la
lógica visible.

```
FUNCION CalcularPuntos(material, kilos) : entero

CONSTANTES
    KILOS_PARA_BONO   = 10
    FACTOR_BONO       = 1.10
    FACTOR_SUCIO      = 0.75
    FIJO_ELECTRONICO  = 60

VARIABLES
    real puntos

INICIO
    SEGUN material.Categoria HACER

        "Papel":
            puntos <- kilos * material.PuntosPorKilo
            SI kilos >= KILOS_PARA_BONO ENTONCES
                puntos <- puntos * FACTOR_BONO
            FIN SI

        "Plástico":
            puntos <- kilos * material.PuntosPorKilo
            SI material.RequiereLavado ENTONCES
                puntos <- puntos * FACTOR_SUCIO
            FIN SI

        "Electrónico":
            puntos <- FIJO_ELECTRONICO + (kilos * material.PuntosPorKilo)

        DE OTRO MODO:
            puntos <- kilos * material.PuntosPorKilo

    FIN SEGUN

    RETORNAR Redondear(puntos)
FIN
```

### Canjear recompensa

```
ALGORITMO CanjearRecompensa

VARIABLES
    entero     recompensaId
    cadena     codigo
    Usuario    vecino
    Recompensa recompensa

INICIO
    vecino <- PedirVecino()
    ESCRIBIR "Saldo: ", vecino.PuntosDisponibles, " puntos"

    MostrarRecompensasDisponiblesPara(vecino)
    ESCRIBIR "Código de recompensa:"
    LEER recompensaId
    recompensa <- BuscarRecompensa(recompensaId)

    SI recompensa.Activa = FALSO ENTONCES
        ESCRIBIR "La recompensa ya no está en el catálogo."
        RETORNAR
    FIN SI

    SI recompensa.Stock <= 0 ENTONCES
        ESCRIBIR "La recompensa ya no tiene existencias."
        RETORNAR
    FIN SI

    SI vecino.PuntosDisponibles < recompensa.CostoPuntos ENTONCES
        ESCRIBIR "Te faltan ", recompensa.CostoPuntos - vecino.PuntosDisponibles, " puntos."
        RETORNAR
    FIN SI

    // Primero se aparta el premio y después se debita
    recompensa.Stock          <- recompensa.Stock - 1
    vecino.PuntosDisponibles  <- vecino.PuntosDisponibles - recompensa.CostoPuntos

    codigo <- GenerarCodigo(vecino, FechaActual())
    GuardarCanje(vecino, recompensa, recompensa.CostoPuntos, codigo, FechaActual())

    ESCRIBIR "Canje confirmado: ", codigo
    ESCRIBIR "Saldo restante: ", vecino.PuntosDisponibles
FIN
```

### Estadísticas por categoría

```
ALGORITMO GenerarEstadisticas

VARIABLES
    real   totalKilos, porcentaje
    entero i
    arreglo registros, categorias

INICIO
    registros  <- ObtenerTodosLosRegistros()
    totalKilos <- 0

    PARA i <- 1 HASTA Longitud(registros) HACER
        totalKilos <- totalKilos + registros[i].Kilos
    FIN PARA

    SI totalKilos = 0 ENTONCES
        ESCRIBIR "Todavía no hay entregas registradas."
        RETORNAR
    FIN SI

    categorias <- AgruparPorCategoria(registros)

    PARA i <- 1 HASTA Longitud(categorias) HACER
        porcentaje <- (categorias[i].Kilos / totalKilos) * 100
        ESCRIBIR categorias[i].Nombre, " · ",
                 categorias[i].Kilos, " kg · ",
                 Redondear(porcentaje, 1), "%"
    FIN PARA
FIN
```

---

## 5. Variables y constantes principales

| Nombre | Tipo | Dónde vive | Para qué |
| --- | --- | --- | --- |
| `kilos` | `decimal` | `RegistroReciclaje` | Cantidad entregada. Decimal y no entero: casi nadie entrega kilos exactos |
| `puntosGenerados` | `int` | `RegistroReciclaje` | Resultado del cálculo. Se guarda, no se recalcula |
| `co2Evitado` | `decimal` | `RegistroReciclaje` | Estimación de emisiones evitadas |
| `PuntosDisponibles` | `int` | `Usuario` | Saldo canjeable. Nunca puede quedar negativo |
| `PuntosHistoricos` | `int` | `Usuario` | Acumulado que nunca baja. Define el nivel |
| `Nivel` | `string` | `Usuario` | Propiedad calculada, no almacenada |
| `Stock` | `int` | `Recompensa` | Existencias. Se descuenta antes de debitar puntos |
| `KilosMaximosPorEntrega` | `const decimal` = 500 | `GestorReciclaje` | Tope por entrega |
| `KilosParaBono` | `const decimal` = 10 | `Papel` | Umbral del 10% extra |
| `FactorBono` | `const decimal` = 1.10 | `Papel` | Multiplicador del bono |
| `FactorSucio` | `const decimal` = 0.75 | `Plastico` | Penalización si llega sin enjuagar |
| `PuntosPorEntrega` | `const int` = 60 | `Electronico` | Fijo por entrega, aparte del peso |

## 6. Condicionales que definen el comportamiento

| Condición | Dónde | Qué pasa si no se cumple |
| --- | --- | --- |
| `kilos > 0` | `GestorReciclaje.Registrar` | `ReciclajeException` |
| `kilos <= 500` | `GestorReciclaje.Registrar` | `ReciclajeException` |
| `fecha <= hoy` | `GestorReciclaje.Registrar` | `ReciclajeException` |
| `material.Activo` y `centro.Activo` | `GestorReciclaje.Registrar` | `ReciclajeException` |
| `kilos >= 10` | `Papel.CalcularPuntos` | No aplica el bono del 10% |
| `EsAluminio` | `Metal` (constructor) | Tarifa de 12 pts/kg en vez de 18 |
| `recompensa.Stock > 0` | `GestorRecompensas.Canjear` | `RecompensaNoDisponibleException` |
| `saldo >= costo` | `GestorRecompensas.Canjear` | `PuntosInsuficientesException` |
| `PuntosHistoricos >= 500 / 2000 / 5000` | `Usuario.Nivel` | Se queda en el nivel anterior |
| `cedula.Length >= 9` | `Persona.Cedula` (set) | `ArgumentException` |

# Modelado de entidades y diagrama E-R

## Cómo salieron las entidades del enunciado

El enunciado pide cuatro cosas: registrar **tipos de materiales reciclables**, registrar
**la cantidad reciclada por cada usuario**, generar **estadísticas** y **asignar puntos
canjeables por recompensas**. Subrayando los sustantivos del enunciado salen los
candidatos, y después toca decidir cuáles son entidades de verdad y cuáles son atributos
o datos derivados.

| Del enunciado | ¿Entidad? | Decisión |
| --- | --- | --- |
| Material reciclable | Sí | `Material`, con su `CategoriaMaterial` aparte |
| Usuario | Sí | `Persona` → `Usuario` |
| Cantidad reciclada | Sí | `RegistroReciclaje`: es el hecho que une usuario, material, centro y fecha |
| Puntos | No | Atributo de `Usuario` (saldo) y de `RegistroReciclaje` (lo que generó cada entrega) |
| Recompensa | Sí | `Recompensa` |
| Canje | Sí | `Canje`, para dejar comprobante y no solo restar el saldo |
| Estadísticas | No | Se calculan con consultas sobre `RegistroReciclaje`; no se guardan |
| Centro de acopio | Sí | No está literal en el enunciado, pero sin él no se sabe dónde se recibió |
| Administrador | Sí | Alguien tiene que digitar la entrega y habilitar recompensas |

Dos decisiones que vale la pena explicar:

**Las estadísticas no son una tabla.** Guardar totales sería duplicar información que ya
está en los registros, y obligaría a mantener los dos lados sincronizados. Se calculan
con `GROUP BY` (vista `vw_EstadisticasPorCategoria`).

**El nivel del vecino tampoco.** Bronce, Plata y Oro salen de comparar
`PuntosHistoricos` contra unos cortes. Si se guardara, habría que recalcularlo en cada
entrega y quedaría desactualizado apenas cambien los cortes.

La única excepción a esa regla es el **saldo de puntos** (`PuntosDisponibles`), que sí se
guarda aunque se podría derivar. La razón es práctica: se consulta en cada canje y en
cada entrega, y recorrer todo el historial cada vez no tiene sentido. Los procedimientos
almacenados son los que lo mantienen al día dentro de una transacción.

---

## Diagrama entidad-relación

```mermaid
erDiagram
    DISTRITO ||--o{ USUARIO : "reside en"
    DISTRITO ||--o{ CENTRO_ACOPIO : "se ubica en"

    PERSONA ||--o| USUARIO : "es un"
    PERSONA ||--o| ADMINISTRADOR : "es un"

    CATEGORIA_MATERIAL ||--o{ MATERIAL : "agrupa"

    USUARIO ||--o{ REGISTRO_RECICLAJE : "entrega"
    MATERIAL ||--o{ REGISTRO_RECICLAJE : "se recibe como"
    CENTRO_ACOPIO ||--o{ REGISTRO_RECICLAJE : "recibe en"
    ADMINISTRADOR ||--o{ REGISTRO_RECICLAJE : "digita"

    USUARIO ||--o{ CANJE : "solicita"
    RECOMPENSA ||--o{ CANJE : "se entrega como"

    DISTRITO {
        int DistritoID PK
        varchar Nombre
        varchar Canton
    }

    PERSONA {
        int PersonaID PK
        varchar Cedula UK
        varchar Nombre
        varchar Correo
        datetime2 FechaRegistro
        bit Activo
    }

    USUARIO {
        int PersonaID PK "tambien FK hacia PERSONA"
        int DistritoID FK
        int PuntosDisponibles
        int PuntosHistoricos
    }

    ADMINISTRADOR {
        int PersonaID PK "tambien FK hacia PERSONA"
        varchar Institucion
    }

    CATEGORIA_MATERIAL {
        int CategoriaID PK
        varchar Nombre UK
        varchar Descripcion
    }

    MATERIAL {
        int MaterialID PK
        int CategoriaID FK
        varchar Nombre UK
        decimal PuntosPorKilo
        decimal Co2EvitadoPorKilo
        varchar Preparacion
        bit Activo
    }

    CENTRO_ACOPIO {
        int CentroID PK
        int DistritoID FK
        varchar Nombre
        varchar Horario
        bit Activo
    }

    REGISTRO_RECICLAJE {
        int RegistroID PK
        int UsuarioID FK
        int MaterialID FK
        int CentroID FK
        int RegistradoPor FK
        decimal Kilos
        int PuntosGenerados
        decimal Co2Evitado
        datetime2 Fecha
    }

    RECOMPENSA {
        int RecompensaID PK
        varchar Nombre
        varchar Patrocinador
        int CostoPuntos
        int Stock
        bit Activa
    }

    CANJE {
        int CanjeID PK
        int UsuarioID FK
        int RecompensaID FK
        int PuntosDebitados
        varchar Codigo UK
        varchar Estado
        datetime2 Fecha
    }
```

---

## Entidades y atributos

### Persona (entidad padre)

Vecino y administrador comparten cédula, nombre, correo y fecha de registro. En vez de
repetir esas cuatro columnas en dos tablas, van en `Personas` y cada especialización
guarda lo suyo usando el mismo `PersonaID` como llave primaria y foránea a la vez. Es la
misma idea que la clase abstracta `Persona` del programa en C#.

| Atributo | Tipo | Notas |
| --- | --- | --- |
| PersonaID | INT IDENTITY | PK |
| Cedula | VARCHAR(15) | UNIQUE, mínimo 9 caracteres. Va como texto y no como número porque puede llevar ceros a la izquierda y guiones |
| Nombre | VARCHAR(100) | |
| Correo | VARCHAR(120) | CHECK de formato básico |
| FechaRegistro | DATETIME2 | DEFAULT `SYSDATETIME()` |
| Activo | BIT | Baja lógica: no se borra a alguien que ya tiene historial |

### Usuario

| Atributo | Tipo | Notas |
| --- | --- | --- |
| PersonaID | INT | PK y FK hacia `Personas` |
| DistritoID | INT | FK |
| PuntosDisponibles | INT | CHECK >= 0 |
| PuntosHistoricos | INT | CHECK >= PuntosDisponibles. Nunca baja: es la base del nivel |

### Administrador

| Atributo | Tipo | Notas |
| --- | --- | --- |
| PersonaID | INT | PK y FK hacia `Personas` |
| Institucion | VARCHAR(100) | Municipalidad, escuela, asociación de desarrollo |

### Material

| Atributo | Tipo | Notas |
| --- | --- | --- |
| MaterialID | INT IDENTITY | PK |
| CategoriaID | INT | FK |
| Nombre | VARCHAR(80) | UNIQUE |
| PuntosPorKilo | DECIMAL(6,2) | CHECK > 0. `DECIMAL` y no `FLOAT`: son tarifas, no se admite error de redondeo binario |
| Co2EvitadoPorKilo | DECIMAL(6,2) | Factor de referencia por material |
| Preparacion | VARCHAR(200) | Instrucción que ve el vecino |
| Activo | BIT | Permite dejar de recibir un material sin borrar su historial |

### CategoriaMaterial

Papel, Plástico, Vidrio, Metal y Electrónico. Está aparte porque es el nivel al que se
agrupan las estadísticas y porque, si fuera texto suelto dentro de `Materiales`, bastaría
un "Plastico" sin tilde para partir un grupo en dos.

### CentroAcopio

| Atributo | Tipo | Notas |
| --- | --- | --- |
| CentroID | INT IDENTITY | PK |
| Nombre | VARCHAR(100) | |
| DistritoID | INT | FK |
| Horario | VARCHAR(80) | Texto libre: los horarios reales no calzan en un formato fijo |
| Activo | BIT | |

### RegistroReciclaje

Es la entidad central: cada fila es una entrega y relaciona usuario, material, centro y
—opcionalmente— el administrador que la digitó.

| Atributo | Tipo | Notas |
| --- | --- | --- |
| RegistroID | INT IDENTITY | PK |
| UsuarioID / MaterialID / CentroID | INT | FK |
| RegistradoPor | INT NULL | FK a `Administradores`. Nulo si el vecino se registra solo |
| Kilos | DECIMAL(8,2) | CHECK > 0 y <= 500 |
| PuntosGenerados | INT | Se **guarda**, no se recalcula |
| Co2Evitado | DECIMAL(8,2) | Igual que los puntos |
| Fecha | DATETIME2 | |

Sobre guardar los puntos en lugar de calcularlos al consultar: parece redundante, pero es
correcto. Si mañana sube la tarifa del aluminio y los puntos se recalcularan al vuelo, a
todos los vecinos les cambiaría el historial de entregas que ya hicieron. El dato
guardado es el valor que tenía la transacción **en el momento en que ocurrió**, igual que
el precio en una factura.

### Recompensa y Canje

`Canje` no es una tabla intermedia común: además de unir usuario con recompensa, guarda
`PuntosDebitados`, `Codigo` y `Estado`. Se guarda el costo del momento porque el precio
en puntos puede cambiar después, y el código es lo que el vecino presenta en el comercio.

| Atributo | Tipo | Notas |
| --- | --- | --- |
| CanjeID | INT IDENTITY | PK |
| UsuarioID / RecompensaID | INT | FK |
| PuntosDebitados | INT | CHECK > 0 |
| Codigo | VARCHAR(30) | UNIQUE |
| Estado | VARCHAR(15) | CHECK IN ('Pendiente', 'Entregado', 'Vencido') |
| Fecha | DATETIME2 | |

---

## Normalización

**Primera forma normal.** Toda columna guarda un solo valor. No hay campos con listas:
por eso los materiales de una jornada se registran como varias filas de
`RegistrosReciclaje` y no como un texto separado por comas.

**Segunda forma normal.** Todas las tablas tienen llave primaria simple (un `IDENTITY` o
el `PersonaID` heredado), así que no puede haber dependencias parciales de una llave
compuesta.

**Tercera forma normal.** No hay atributos que dependan de otro atributo no clave:

- El cantón se sacó a `Distritos`. Si estuviera en `Usuarios`, dependería del distrito y
  no de la persona, y cambiar el cantón de un distrito obligaría a tocar cada vecino.
- La categoría se sacó a `CategoriasMaterial` por la misma razón.
- El nivel (Bronce/Plata/Oro) no se guarda: depende de `PuntosHistoricos`.
- `PuntosPorKilo` vive en `Materiales`, no repetido en cada registro de entrega.

La excepción consciente son `PuntosGenerados`, `Co2Evitado` y `PuntosDisponibles`. Los
dos primeros no son en realidad una violación —son el valor histórico de la transacción,
no un dato derivable del estado actual—. `PuntosDisponibles` sí es desnormalización
deliberada por rendimiento, y queda protegido con `CHECK (PuntosDisponibles >= 0)` y con
que solo los procedimientos almacenados lo modifican.

## Índices

Se indexaron las columnas por las que filtran los reportes: `UsuarioID`, `Fecha` y
`MaterialID` en `RegistrosReciclaje`, y `UsuarioID` en `Canjes`. Sin ellos, cada consulta
de estadísticas o de estado de cuenta recorre la tabla completa.

# Sistema de Gestión de Reciclaje

Examen final — enunciado 1. Prototipo de un programa comunal de reciclaje: registra lo
que cada vecino entrega en los centros de acopio, le asigna puntos según el material,
permite canjearlos por recompensas y genera estadísticas para la municipalidad.

Costa Rica genera unas 4.000 toneladas de residuos ordinarios al día y en 2021 solo se
recuperaba el 9,6%. La meta nacional es llegar al 25% en 2033. El cuello de botella no es
la infraestructura —los centros de acopio ya existen— sino que la gente separe en la
casa. De ahí el sistema de puntos. La justificación completa, con fuentes, está en
[`Documentacion/01_Justificacion.md`](Documentacion/01_Justificacion.md).

---

## Contenido

| Carpeta | Qué hay |
| --- | --- |
| `SistemaReciclaje/` | Aplicación de consola en C#, organizada en capas |
| `BaseDatos/` | Scripts SQL: tablas, procedimientos y datos de arranque |
| `Web/` | Página de registro de entregas en HTML, CSS y JavaScript |
| `Documentacion/` | Justificación, modelo E-R, diagramas de flujo y conceptos de POO |

## Documentación

1. [Justificación del enunciado](Documentacion/01_Justificacion.md) — por qué reciclaje y no monitoreo ambiental ni gestión energética, con datos de Costa Rica.
2. [Modelado de entidades y diagrama E-R](Documentacion/02_ModeloEntidades.md) — entidades, atributos, tipos de dato y normalización.
3. [Diagrama de flujo y pseudocódigo](Documentacion/03_DiagramaFlujo.md) — lógica, variables y condicionales.
4. [Conceptos de POO aplicados](Documentacion/04_ConceptosPOO.md) — dónde está cada concepto y por qué.

---

## Cómo correrlo

### Programa de consola

Necesita el SDK de .NET 10.

```bash
dotnet run --project SistemaReciclaje
```

Arranca con datos de ejemplo cargados: tres vecinos, ocho materiales, tres centros de
acopio y trece entregas de los últimos dos meses. Ana Solís tiene 744 puntos, suficiente
para probar un canje.

### Base de datos

Los scripts se corren en orden contra SQL Server (sirve LocalDB o Express):

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i BaseDatos/01_BaseDatos.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i BaseDatos/02_Procedimientos.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i BaseDatos/03_DatosIniciales.sql
```

El tercero deja los mismos datos que carga la consola y termina mostrando el ranking de
vecinos y las estadísticas por categoría, para verificar que quedó bien.

### Página web

Es HTML plano, se abre directo:

```bash
start Web/index.html
```

Guarda las entregas en `localStorage`, sin servidor. El botón del pie restaura los datos
de ejemplo.

---

## Cómo se calculan los puntos

Cada material tiene su propia regla. Esa es la razón de que `Material` sea una clase
abstracta con una hija por familia, en vez de una tabla de multiplicadores.

| Material | Puntos | Por qué |
| --- | --- | --- |
| Papel y cartón | 5 pts/kg, +10% desde 10 kg | Ocupa mucho espacio en el camión: conviene premiar al que junta y entrega de una vez |
| Plástico PET / HDPE | 8 pts/kg, −25% si llega sucio | Si hay que lavarlo, el centro asume ese costo |
| Vidrio | 4 pts/kg | Pesa mucho y vale poco, pero se recicla infinitas veces |
| Aluminio | 18 pts/kg | Reciclarlo usa menos del 5% de la energía de producirlo desde bauxita |
| Chatarra ferrosa | 12 pts/kg | |
| Electrónico | 60 pts por entrega + 6 pts/kg | Lo importante no es el peso, es que no termine en la basura común |

Los niveles (Inicial, Bronce desde 500, Plata desde 2.000, Oro desde 5.000) salen de los
puntos históricos, que nunca bajan aunque se canjeen.

## Estimación de CO₂

Cada material tiene un factor de kg de CO₂ equivalente evitados por kilo recuperado.
**Es una estimación con factores de referencia, no una medición.** Se incluye porque es
el dato que le sirve a la municipalidad para reportar avance, pero no pretende ser
inventario de emisiones.

---

## Decisiones que vale la pena mencionar

**Los puntos se guardan en cada entrega, no se recalculan.** Si mañana sube la tarifa del
aluminio, a nadie le cambia el historial de lo que ya entregó. Es el mismo criterio que
guardar el precio en una factura.

**El saldo está desnormalizado a propósito.** `PuntosDisponibles` se podría derivar
sumando entregas y restando canjes, pero se consulta en cada operación. Se guarda, y los
procedimientos almacenados lo mantienen al día dentro de una transacción.

**La fórmula de puntos vive en C#, no en la base.** El procedimiento
`sp_RegistrarReciclaje` recibe los puntos ya calculados y se encarga de lo suyo: insertar
y actualizar el saldo juntos, o no hacer nada. Duplicar la fórmula en los dos lados es la
forma más rápida de terminar con dos resultados distintos para la misma entrega.

**En el canje se descuenta el stock antes de debitar los puntos.** Al revés, alguien
podría quedarse sin puntos y sin premio.

## Lo que el sistema no hace

- No pesa nada: alguien digita el peso de la balanza.
- No hay autenticación real; el prototipo asume que lo opera el encargado del centro.
- No cubre la trazabilidad posterior del material (qué gestor se lo llevó y a dónde).
- La consola guarda en memoria: al cerrarla se pierden los registros nuevos. La
  persistencia real es la base de datos.

## Verificación

Las tres implementaciones —consola, base de datos y página web— calculan lo mismo con los
mismos datos de arranque:

| | Ana Solís | Luis Vargas | Kilos totales | CO₂ estimado |
| --- | --- | --- | --- | --- |
| Consola C# | 744 pts | 530 pts | 155,70 kg | 249,50 kg CO₂e |
| SQL Server | 744 pts | 530 pts | 155,70 kg | 249,50 kg CO₂e |
| JavaScript | 744 pts | 530 pts | 155,70 kg | 249,50 kg CO₂e |

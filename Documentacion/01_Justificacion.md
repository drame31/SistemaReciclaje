# Justificación del enunciado elegido

**Enunciado 1 — Sistema de Gestión de Reciclaje.**

Los tres enunciados son ambientalmente válidos. Elegí el de reciclaje porque, mirando
las cifras de Costa Rica, es el único de los tres donde el problema que queda por
resolver es exactamente el que un sistema de software como este puede atacar: no falta
tecnología ni infraestructura, falta que la gente separe en la casa.

---

## 1. El problema en números

Costa Rica genera alrededor de **4.000 toneladas de residuos ordinarios por día**. De
esos, cerca del **80% termina en rellenos sanitarios y el 20% en vertederos**
(Ministerio de Salud, comunicado de 2017 con datos de 2016). En cantones urbanos la
generación ronda **1,1 kg por persona por día**.

Lo que se recupera es poco, aunque viene subiendo:

| Año | Porcentaje recuperado / valorizado | Fuente |
| --- | --- | --- |
| 2014 | 1,26% | Ministerio de Salud |
| 2016 | 3,28% | Ministerio de Salud |
| 2018 | 4,2% | Ministerio de Salud |
| 2021 | 9,6% (3,9% reciclaje · 2,7% compostaje · 2,4% coprocesamiento) | Ministerio de Salud |
| I semestre 2023 | 16,94% valorizado | PNGIR 2023-2033 |

La meta de la **Política Nacional para la Gestión Integral de Residuos 2023-2033** es
llegar a **25% de residuos valorizados en 2033**. Es decir: el país ya se puso el número,
y todavía falta camino.

El costo ambiental de no separar no es solo el espacio del relleno. Más del 50% de lo
que botamos es materia orgánica, y al enterrarse se descompone sin oxígeno y produce
metano. Según el Plan Nacional de Compostaje, **el 98% de las emisiones de gases de
efecto invernadero del sector de residuos sólidos viene de esa descomposición
anaeróbica**. Cada kilo que se separa —sea para reciclar o para compostar— es un kilo
que no entra a esa reacción.

En plástico el dato es todavía más duro: el país desecha unas **564 toneladas diarias**
y solo se recicla alrededor del **14%**.

## 2. Por qué reciclar sí mueve la aguja

Reciclar no es solo "no botar". Sustituye materia prima virgen, que es la parte del
proceso que consume la energía:

- **Aluminio:** producirlo a partir de material reciclado usa **menos del 5%** de la
  energía que se necesita para sacarlo de la bauxita. Es la razón por la que en el
  sistema el aluminio tiene tarifa propia (18 pts/kg contra 12 de la chatarra común).
- **Papel:** una tonelada reciclada ahorra alrededor de **17 árboles** y cerca del
  **64% de la energía** frente a producirlo desde fibra virgen.
- **Vidrio:** fabricarlo desde materia prima virgen requiere alrededor de **30% más
  energía** que hacerlo con vidrio molido.
- **Plástico:** producirlo desde material reciclado usa cerca de **dos tercios** de la
  energía del proceso original.

Estos factores son los que están detrás de la columna `Co2EvitadoPorKilo` de la tabla
`Materiales` y de la propiedad del mismo nombre en las clases de C#.

## 3. Por qué este enunciado y no los otros dos

### Contra el enunciado 2 (Plataforma de Monitoreo Ambiental)

Medir es necesario, pero medir no cambia el dato por sí solo. Y en este campo ya existen
plataformas serias y consolidadas: **SMART**, de WWF, para vigilancia de áreas protegidas,
y la **plataforma global de calidad del aire de PNUMA, ONU-Hábitat e IQAir**, que reúne
información en tiempo real de más de 4.000 fuentes. Un prototipo estudiantil de monitoreo
compite contra eso y aporta poco.

Hay además un problema práctico: sin sensores reales, un sistema de monitoreo se queda en
datos inventados. El de reciclaje, en cambio, se alimenta de algo que sí se puede
registrar de verdad en un centro de acopio con una balanza y una computadora.

### Contra el enunciado 3 (Gestión Energética para Edificios)

Este fue el que más me costó descartar, porque técnicamente es el más interesante. Lo
descarté por una razón específica de Costa Rica: **la matriz eléctrica nacional ya es
casi limpia**. En 2025 el ICE reportó **98,6% de generación renovable**. Eso significa
que ahorrar un kWh acá evita mucho menos CO₂ que ahorrarlo en un país que quema carbón
o gas: el ahorro económico sigue existiendo, pero el impacto ambiental marginal es bajo.

Es justo aclarar el matiz: en años secos la cosa cambia. La generación renovable cayó a
**91,3% en 2023** y a **89,4% en 2024** por la sequía, y en esos periodos entra
generación térmica. Así que el argumento no es que la eficiencia energética no importe
—importa, y en sequía importa más— sino que su beneficio ambiental por unidad de
esfuerzo es menor que el de sacar residuos del relleno, donde el país está claramente
por debajo de su propia meta.

### Lo que decidió la elección

El reciclaje es el único de los tres donde el cuello de botella es **el comportamiento
de una persona común**, no la tecnología. Los centros de acopio ya existen, las
municipalidades ya están obligadas por la **Ley 8839 para la Gestión Integral de
Residuos** (vigente desde 2010) a tener programas de recolección selectiva, y los
gestores autorizados ya saben qué hacer con el material. Lo que falla es que el vecino
no separa, porque no ve qué gana con hacerlo.

Ahí es donde un sistema de puntos canjeables tiene sentido: convierte un esfuerzo
invisible y sin recompensa en algo que da un resultado concreto. Y de paso genera el
dato que hoy no existe a nivel comunal —cuánto, de qué material, quién y en cuál
centro—, que es justo lo que una municipalidad necesita para reportar avance contra la
meta del 25%.

## 4. Qué resuelve el sistema y qué no

Para no vender más de lo que hace:

**Lo que resuelve**
- Registra la entrega con material, peso, centro y fecha.
- Calcula puntos con una regla distinta por tipo de material, no un multiplicador único.
- Mantiene el saldo del vecino y permite canjearlo por recompensas con inventario real.
- Genera estadísticas por categoría y por centro, que es el reporte que sirve para la
  municipalidad.
- Estima el CO₂ evitado con factores de referencia por material.

**Lo que no resuelve**
- No pesa nada por sí solo: alguien digita el peso de la balanza.
- El CO₂ evitado es una **estimación** con factores de referencia, no una medición.
- No cubre la trazabilidad posterior: qué gestor se llevó el material y a dónde fue.
- No sustituye la fiscalización. Si alguien reporta kilos que no entregó, el sistema
  solo tiene el tope de 500 kg por entrega como control.

---

## Fuentes consultadas

- [Ley 8839, Ley para la Gestión Integral de Residuos](https://www.ucr.ac.cr/medios/documentos/2015/LEY-8839.pdf) — Asamblea Legislativa de Costa Rica, 2010.
- [Ministerio de Salud — Costa Rica reduce depósito de residuos en vertederos](https://www.ministeriodesalud.go.cr/index.php?option=com_content&view=article&id=917) — cifra de 4.000 toneladas diarias y distribución relleno/vertedero.
- [¿Cuánto se separa para reciclar en Costa Rica? — El Colectivo 506](https://elcolectivo506.com/cuanto-se-separa-para-reciclar-en-costa-rica/) — serie histórica de recuperación con datos del Ministerio de Salud.
- [Política Nacional para la Gestión Integral de Residuos 2023-2033](https://www.digeca.go.cr/documentos/politica-nacional-para-la-gestion-integral-de-residuos-2023-2033-y-plan-nacional-para-la) — meta de 25% valorizado al 2033.
- [Plan Nacional de Compostaje 2020-2050](https://cambioclimatico.go.cr/wp-content/uploads/2021/05/Plan-Nacional-de-Compostaje-2020-2050.pdf) — emisiones de metano del sector residuos.
- [ICE — Costa Rica produjo 98,6% de su electricidad con fuentes renovables en 2025](https://grupoice.com/wps/portal/ICE/quienessomos/comunicacion/sala-de-prensa/noticias/) — matriz eléctrica nacional.
- [US EPA — Frequent Questions on Recycling](https://www.epa.gov/recycle/frequent-questions-recycling) — ahorro energético por material reciclado.
- [WWF — Plataforma SMART](https://www.wwf.org.co/) y [PNUMA — plataforma global de calidad del aire](https://www.unep.org/) — referencias del enunciado 2, usadas para la comparación.

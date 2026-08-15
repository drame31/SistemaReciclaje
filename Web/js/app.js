/* Programa Comunal de Reciclaje — registro de entregas
   Prototipo de una sola pantalla. Los datos viven en localStorage porque no hay
   backend: la idea es demostrar el flujo y el cálculo, no la persistencia real. */

(function () {
    'use strict';

    var CLAVE_ALMACEN = 'reciclaje.entregas.v1';

    /* Catálogo. Las tarifas y los factores de CO2 son los mismos que usan las
       clases del programa en C# y las filas de la tabla Materiales. */
    var MATERIALES = [
        { id: 1, nombre: 'Papel y cartón',      categoria: 'Papel',       tipo: 'papel',       puntosPorKilo: 5,  co2PorKilo: 0.9, preparacion: 'Seco, sin grasa y con las cajas desarmadas.' },
        { id: 2, nombre: 'Periódico',           categoria: 'Papel',       tipo: 'papel',       puntosPorKilo: 5,  co2PorKilo: 0.9, preparacion: 'Seco y sin bolsas plásticas.' },
        { id: 3, nombre: 'Plástico PET',        categoria: 'Plástico',    tipo: 'general',     puntosPorKilo: 8,  co2PorKilo: 1.5, preparacion: 'Enjuagado, sin tapa y aplastado.' },
        { id: 4, nombre: 'Plástico HDPE',       categoria: 'Plástico',    tipo: 'general',     puntosPorKilo: 8,  co2PorKilo: 1.5, preparacion: 'Enjuagado y sin residuos de químicos.' },
        { id: 5, nombre: 'Vidrio',              categoria: 'Vidrio',      tipo: 'general',     puntosPorKilo: 4,  co2PorKilo: 0.3, preparacion: 'Sin tapas ni residuos. No se recibe vidrio plano.' },
        { id: 6, nombre: 'Lata de aluminio',    categoria: 'Metal',       tipo: 'general',     puntosPorKilo: 18, co2PorKilo: 8.1, preparacion: 'Enjuagada y aplastada.' },
        { id: 7, nombre: 'Chatarra ferrosa',    categoria: 'Metal',       tipo: 'general',     puntosPorKilo: 12, co2PorKilo: 1.8, preparacion: 'Sin aceite ni pintura fresca.' },
        { id: 8, nombre: 'Residuo electrónico', categoria: 'Electrónico', tipo: 'electronico', puntosPorKilo: 6,  co2PorKilo: 1.4, preparacion: 'Sin datos personales. Las baterías se entregan aparte.' }
    ];

    var VECINOS = [
        { id: 1, nombre: 'Ana Solís',    distrito: 'San Rafael' },
        { id: 2, nombre: 'Luis Vargas',  distrito: 'Concepción' },
        { id: 3, nombre: 'Karla Méndez', distrito: 'San Juan' }
    ];

    var CENTROS = [
        { id: 1, nombre: 'Centro de Acopio Municipal' },
        { id: 2, nombre: 'Escuela República de Panamá' },
        { id: 3, nombre: 'Plaza de deportes' }
    ];

    var KILOS_MAXIMOS = 500;
    var KILOS_PARA_BONO = 10;
    var FACTOR_BONO_PAPEL = 1.10;
    var PUNTOS_POR_ENTREGA_ELECTRONICO = 60;

    /* Mismo historial que carga el programa de consola, para que las dos
       herramientas muestren las mismas cifras al revisarlas. */
    var SEMILLA = [
        { vecino: 1, material: 5, centro: 1, kilos: 22.0, diasAtras: 62 },
        { vecino: 1, material: 1, centro: 1, kilos: 20.0, diasAtras: 45 },
        { vecino: 1, material: 8, centro: 2, kilos: 6.0,  diasAtras: 40 },
        { vecino: 1, material: 6, centro: 1, kilos: 9.5,  diasAtras: 34 },
        { vecino: 1, material: 3, centro: 1, kilos: 14.0, diasAtras: 28 },
        { vecino: 1, material: 1, centro: 1, kilos: 12.5, diasAtras: 21 },
        { vecino: 1, material: 6, centro: 1, kilos: 3.2,  diasAtras: 14 },
        { vecino: 1, material: 3, centro: 2, kilos: 5.0,  diasAtras: 5 },
        { vecino: 2, material: 7, centro: 3, kilos: 20.0, diasAtras: 50 },
        { vecino: 2, material: 2, centro: 2, kilos: 15.0, diasAtras: 33 },
        { vecino: 2, material: 4, centro: 2, kilos: 6.0,  diasAtras: 17 },
        { vecino: 2, material: 5, centro: 2, kilos: 18.0, diasAtras: 10 },
        { vecino: 2, material: 8, centro: 1, kilos: 4.5,  diasAtras: 3 }
    ];

    var entregas = [];

    // ---------------------------------------------------------------- cálculo

    /* Equivale al método CalcularPuntos que cada clase de material sobrescribe
       en el programa: el papel premia el volumen y el electrónico paga un fijo
       por entrega porque lo importante es que no termine en la basura común. */
    function calcularPuntos(material, kilos) {
        var puntos;

        if (material.tipo === 'papel') {
            puntos = kilos * material.puntosPorKilo;
            if (kilos >= KILOS_PARA_BONO) {
                puntos *= FACTOR_BONO_PAPEL;
            }
        } else if (material.tipo === 'electronico') {
            puntos = PUNTOS_POR_ENTREGA_ELECTRONICO + (kilos * material.puntosPorKilo);
        } else {
            puntos = kilos * material.puntosPorKilo;
        }

        return Math.round(puntos);
    }

    function calcularCo2(material, kilos) {
        var co2 = kilos * material.co2PorKilo;

        if (material.tipo === 'electronico') {
            co2 *= 1.25;
        }

        return Math.round(co2 * 100) / 100;
    }

    function buscarMaterial(id) {
        return MATERIALES.filter(function (m) { return m.id === Number(id); })[0];
    }

    function buscarPorId(lista, id) {
        return lista.filter(function (x) { return x.id === Number(id); })[0];
    }

    // ------------------------------------------------------------ almacenaje

    function cargar() {
        var crudo;

        try {
            crudo = window.localStorage.getItem(CLAVE_ALMACEN);
        } catch (e) {
            // Navegación privada o almacenamiento bloqueado: se sigue en memoria.
            crudo = null;
        }

        if (!crudo) {
            return construirSemilla();
        }

        try {
            var datos = JSON.parse(crudo);
            return Array.isArray(datos) ? datos : construirSemilla();
        } catch (e) {
            return construirSemilla();
        }
    }

    function guardar() {
        try {
            window.localStorage.setItem(CLAVE_ALMACEN, JSON.stringify(entregas));
        } catch (e) {
            // Si no se puede guardar el prototipo igual funciona durante la sesión.
        }
    }

    function construirSemilla() {
        return SEMILLA.map(function (fila, indice) {
            var material = buscarMaterial(fila.material);
            var fecha = new Date();
            fecha.setDate(fecha.getDate() - fila.diasAtras);

            return {
                id: indice + 1,
                vecinoId: fila.vecino,
                materialId: fila.material,
                centroId: fila.centro,
                kilos: fila.kilos,
                puntos: calcularPuntos(material, fila.kilos),
                co2: calcularCo2(material, fila.kilos),
                fecha: fecha.toISOString()
            };
        });
    }

    // --------------------------------------------------------------- formato

    function numero(valor, decimales) {
        return valor.toLocaleString('es-CR', {
            minimumFractionDigits: decimales || 0,
            maximumFractionDigits: decimales === undefined ? 0 : decimales
        });
    }

    function fechaCorta(iso) {
        var fecha = new Date(iso);
        return fecha.toLocaleDateString('es-CR', { day: '2-digit', month: '2-digit', year: 'numeric' });
    }

    // --------------------------------------------------------------- pintado

    function pintarIndicadores() {
        var kilos = entregas.reduce(function (s, e) { return s + e.kilos; }, 0);
        var puntos = entregas.reduce(function (s, e) { return s + e.puntos; }, 0);
        var co2 = entregas.reduce(function (s, e) { return s + e.co2; }, 0);

        document.getElementById('total-kilos').textContent = numero(kilos, 1);
        document.getElementById('total-entregas').textContent = numero(entregas.length);
        document.getElementById('total-puntos').textContent = numero(puntos);
        document.getElementById('total-co2').textContent = numero(co2, 1);
    }

    function pintarDistribucion() {
        var lista = document.getElementById('distribucion');
        var totalKilos = entregas.reduce(function (s, e) { return s + e.kilos; }, 0);

        if (entregas.length === 0) {
            lista.innerHTML = '<li class="vacio">Todavía no hay entregas registradas.</li>';
            return;
        }

        var porCategoria = {};

        entregas.forEach(function (entrega) {
            var material = buscarMaterial(entrega.materialId);
            if (!porCategoria[material.categoria]) {
                porCategoria[material.categoria] = 0;
            }
            porCategoria[material.categoria] += entrega.kilos;
        });

        var filas = Object.keys(porCategoria)
            .map(function (categoria) {
                return { categoria: categoria, kilos: porCategoria[categoria] };
            })
            .sort(function (a, b) { return b.kilos - a.kilos; });

        lista.innerHTML = '';

        filas.forEach(function (fila) {
            var porcentaje = totalKilos === 0 ? 0 : (fila.kilos / totalKilos) * 100;
            var item = document.createElement('li');

            var encabezado = document.createElement('p');
            encabezado.className = 'distribucion__fila';

            var nombre = document.createElement('span');
            nombre.textContent = fila.categoria;

            var valor = document.createElement('span');
            valor.className = 'distribucion__valor';
            valor.textContent = numero(fila.kilos, 1) + ' kg · ' + numero(porcentaje, 1) + '%';

            encabezado.appendChild(nombre);
            encabezado.appendChild(valor);

            // La barra repite un dato que ya está en texto, así que no se anuncia.
            var barra = document.createElement('div');
            barra.className = 'barra';
            barra.setAttribute('aria-hidden', 'true');

            var relleno = document.createElement('div');
            relleno.className = 'barra__relleno';
            relleno.style.width = porcentaje.toFixed(1) + '%';

            barra.appendChild(relleno);
            item.appendChild(encabezado);
            item.appendChild(barra);
            lista.appendChild(item);
        });
    }

    function pintarRanking() {
        var lista = document.getElementById('ranking');
        var porVecino = {};

        entregas.forEach(function (entrega) {
            porVecino[entrega.vecinoId] = (porVecino[entrega.vecinoId] || 0) + entrega.puntos;
        });

        var filas = VECINOS
            .map(function (vecino) {
                return { nombre: vecino.nombre, puntos: porVecino[vecino.id] || 0 };
            })
            .sort(function (a, b) { return b.puntos - a.puntos; });

        lista.innerHTML = '';

        filas.forEach(function (fila) {
            var item = document.createElement('li');

            var nombre = document.createElement('span');
            nombre.textContent = fila.nombre;

            var puntos = document.createElement('span');
            puntos.className = 'ranking__puntos';
            puntos.textContent = numero(fila.puntos) + ' pts';

            item.appendChild(nombre);
            item.appendChild(puntos);
            lista.appendChild(item);
        });
    }

    function pintarHistorial() {
        var cuerpo = document.getElementById('historial');

        if (entregas.length === 0) {
            cuerpo.innerHTML = '<tr class="fila-vacia"><td colspan="6">Todavía no hay entregas registradas.</td></tr>';
            return;
        }

        var ordenadas = entregas.slice().sort(function (a, b) {
            return new Date(b.fecha) - new Date(a.fecha);
        });

        cuerpo.innerHTML = '';

        ordenadas.forEach(function (entrega) {
            var fila = document.createElement('tr');
            var celdas = [
                fechaCorta(entrega.fecha),
                buscarPorId(VECINOS, entrega.vecinoId).nombre,
                buscarMaterial(entrega.materialId).nombre,
                numero(entrega.kilos, 1),
                '+' + numero(entrega.puntos),
                buscarPorId(CENTROS, entrega.centroId).nombre
            ];

            celdas.forEach(function (texto, indice) {
                var celda = document.createElement('td');
                celda.textContent = texto;
                if (indice === 3 || indice === 4) {
                    celda.className = 'numero';
                }
                fila.appendChild(celda);
            });

            cuerpo.appendChild(fila);
        });
    }

    function pintarTodo() {
        pintarIndicadores();
        pintarDistribucion();
        pintarRanking();
        pintarHistorial();
    }

    // ------------------------------------------------------------ formulario

    function llenarSelects() {
        VECINOS.forEach(function (vecino) {
            var opcion = document.createElement('option');
            opcion.value = vecino.id;
            opcion.textContent = vecino.nombre + ' — ' + vecino.distrito;
            document.getElementById('vecino').appendChild(opcion);
        });

        MATERIALES.forEach(function (material) {
            var opcion = document.createElement('option');
            opcion.value = material.id;
            opcion.textContent = material.nombre;
            document.getElementById('material').appendChild(opcion);
        });

        CENTROS.forEach(function (centro) {
            var opcion = document.createElement('option');
            opcion.value = centro.id;
            opcion.textContent = centro.nombre;
            document.getElementById('centro').appendChild(opcion);
        });
    }

    function mostrarError(campo, texto) {
        var control = document.getElementById(campo);
        var contenedor = document.getElementById('error-' + campo);

        contenedor.textContent = texto || '';

        if (texto) {
            control.setAttribute('aria-invalid', 'true');
        } else {
            control.removeAttribute('aria-invalid');
        }
    }

    function limpiarErrores() {
        ['vecino', 'material', 'kilos', 'centro'].forEach(function (campo) {
            mostrarError(campo, '');
        });
    }

    /* Mismas reglas que valida el gestor en C#. Se repiten aquí porque el
       navegador no puede confiar en que alguien no edite el HTML, y porque
       avisar antes de enviar es más rápido que avisar después. */
    function validar(datos) {
        var errores = [];

        if (!datos.vecinoId) {
            errores.push(['vecino', 'Seleccione el vecino que trae la entrega.']);
        }

        if (!datos.materialId) {
            errores.push(['material', 'Seleccione el material entregado.']);
        }

        if (!datos.kilosTexto) {
            errores.push(['kilos', 'Digite los kilos entregados.']);
        } else if (isNaN(datos.kilos) || datos.kilos <= 0) {
            errores.push(['kilos', 'La cantidad debe ser mayor a cero.']);
        } else if (datos.kilos > KILOS_MAXIMOS) {
            errores.push(['kilos', 'Una entrega individual no puede pasar de ' + KILOS_MAXIMOS + ' kg.']);
        }

        if (!datos.centroId) {
            errores.push(['centro', 'Seleccione el centro donde se recibió.']);
        }

        return errores;
    }

    function leerFormulario() {
        var kilosTexto = document.getElementById('kilos').value.trim();

        return {
            vecinoId: document.getElementById('vecino').value,
            materialId: document.getElementById('material').value,
            centroId: document.getElementById('centro').value,
            kilosTexto: kilosTexto,
            kilos: parseFloat(kilosTexto.replace(',', '.'))
        };
    }

    function actualizarEstimado() {
        var datos = leerFormulario();
        var contenedor = document.getElementById('estimado');

        if (!datos.materialId || !datos.kilosTexto || isNaN(datos.kilos) || datos.kilos <= 0) {
            contenedor.textContent = 'Complete material y kilos para ver los puntos que otorga la entrega.';
            return;
        }

        if (datos.kilos > KILOS_MAXIMOS) {
            contenedor.textContent = 'Una entrega individual no puede pasar de ' + KILOS_MAXIMOS + ' kg.';
            return;
        }

        var material = buscarMaterial(datos.materialId);
        var puntos = calcularPuntos(material, datos.kilos);
        var co2 = calcularCo2(material, datos.kilos);

        contenedor.innerHTML = 'Esta entrega otorga <strong>' + numero(puntos) + ' puntos</strong> ' +
            'y evita unos ' + numero(co2, 1) + ' kg de CO₂e.';

        if (material.tipo === 'papel' && datos.kilos >= KILOS_PARA_BONO) {
            contenedor.innerHTML += ' Incluye el 10% extra por entregar más de ' + KILOS_PARA_BONO + ' kg de una vez.';
        }
    }

    function actualizarAyudaMaterial() {
        var id = document.getElementById('material').value;
        var ayuda = document.getElementById('ayuda-material');

        if (!id) {
            ayuda.textContent = 'Elija un material para ver cómo debe entregarse.';
            return;
        }

        ayuda.textContent = buscarMaterial(id).preparacion;
    }

    function mostrarMensaje(texto, tipo) {
        var contenedor = document.getElementById('mensaje');
        contenedor.textContent = texto;
        contenedor.setAttribute('data-tipo', tipo);
    }

    function registrar(evento) {
        evento.preventDefault();
        limpiarErrores();

        var datos = leerFormulario();
        var errores = validar(datos);

        if (errores.length > 0) {
            errores.forEach(function (par) {
                mostrarError(par[0], par[1]);
            });

            mostrarMensaje('Revise los campos marcados.', 'error');
            // El foco va al primer campo con problema para no obligar a buscarlo.
            document.getElementById(errores[0][0]).focus();
            return;
        }

        var material = buscarMaterial(datos.materialId);
        var puntos = calcularPuntos(material, datos.kilos);

        entregas.push({
            id: entregas.length === 0 ? 1 : Math.max.apply(null, entregas.map(function (e) { return e.id; })) + 1,
            vecinoId: Number(datos.vecinoId),
            materialId: Number(datos.materialId),
            centroId: Number(datos.centroId),
            kilos: datos.kilos,
            puntos: puntos,
            co2: calcularCo2(material, datos.kilos),
            fecha: new Date().toISOString()
        });

        guardar();
        pintarTodo();

        mostrarMensaje(
            'Entrega registrada: ' + numero(datos.kilos, 1) + ' kg de ' + material.nombre +
            ' · +' + numero(puntos) + ' puntos.',
            'exito'
        );

        document.getElementById('formulario-entrega').reset();
        actualizarAyudaMaterial();
        actualizarEstimado();
        document.getElementById('vecino').focus();
    }

    function reiniciar() {
        if (!window.confirm('Se van a borrar las entregas registradas en este navegador y se vuelve al historial de ejemplo. ¿Continuar?')) {
            return;
        }

        entregas = construirSemilla();
        guardar();
        pintarTodo();
        mostrarMensaje('Datos de ejemplo restaurados.', 'exito');
    }

    // ---------------------------------------------------------------- inicio

    function iniciar() {
        llenarSelects();
        entregas = cargar();
        guardar();
        pintarTodo();

        document.getElementById('formulario-entrega').addEventListener('submit', registrar);
        document.getElementById('material').addEventListener('change', function () {
            actualizarAyudaMaterial();
            actualizarEstimado();
        });
        document.getElementById('kilos').addEventListener('input', actualizarEstimado);
        document.getElementById('reiniciar').addEventListener('click', reiniciar);

        document.getElementById('formulario-entrega').addEventListener('reset', function () {
            window.setTimeout(function () {
                limpiarErrores();
                mostrarMensaje('', '');
                actualizarAyudaMaterial();
                actualizarEstimado();
            }, 0);
        });
    }

    document.addEventListener('DOMContentLoaded', iniciar);
}());

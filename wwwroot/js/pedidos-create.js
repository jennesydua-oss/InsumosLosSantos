// Pedidos/Create: búsqueda de productos vía AJAX (API) y cálculo de
// totales en vivo, sin recargar la página.
$(function () {
    var $buscar = $('#buscarProducto');
    var $resultados = $('#resultadosBusqueda');
    var $cuerpo = $('#cuerpoLineas');
    var $mensajeSinProductos = $('#mensajeSinProductos');

    var descuentos = window.descuentosDisponibles || [];
    var temporizador;
    var contador = 0; // Índice usado para nombrar los inputs de cada línea.

    function formatoMoneda(valor) {
        return (Math.round(valor * 100) / 100).toFixed(2);
    }

    // Arma las opciones del <select> de descuento para una línea nueva.
    function opcionesDescuento() {
        var html = '<option value="">Sin descuento</option>';

        descuentos.forEach(function (d) {
            html += '<option value="' + d.id + '" data-porcentaje="' + d.porcentaje + '">' +
                d.nombre + ' (' + Number(d.porcentaje).toFixed(2) + '%)</option>';
        });

        return html;
    }

    // --- Búsqueda de productos (API + AJAX) ---------------------------

    $buscar.on('input', function () {
        var termino = $buscar.val().trim();

        clearTimeout(temporizador);

        if (termino.length < 2) {
            $resultados.hide().empty();
            return;
        }

        temporizador = setTimeout(function () {
            $.getJSON('/Productos/Buscar', { termino: termino })
                .done(function (productos) {
                    mostrarResultados(productos);
                })
                .fail(function () {
                    $resultados
                        .empty()
                        .append('<div class="list-group-item text-danger">No se pudo buscar productos.</div>')
                        .show();
                });
        }, 300);
    });

    function mostrarResultados(productos) {
        $resultados.empty();

        if (!productos.length) {
            $resultados.append('<div class="list-group-item text-muted">Sin resultados</div>');
        } else {
            productos.forEach(function (producto) {
                var texto = producto.codigo + ' - ' + producto.nombre +
                    ' (₡' + formatoMoneda(producto.precio) + ', stock: ' + producto.stock + ')';

                var $item = $('<button type="button" class="list-group-item list-group-item-action"></button>')
                    .text(texto)
                    .on('click', function () {
                        agregarLinea(producto);
                        $resultados.hide().empty();
                        $buscar.val('').focus();
                    });

                $resultados.append($item);
            });
        }

        $resultados.show();
    }

    // Cierra el listado de resultados al hacer clic fuera del buscador.
    $(document).on('click', function (evento) {
        if (!$(evento.target).closest('#buscarProducto, #resultadosBusqueda').length) {
            $resultados.hide();
        }
    });

    // --- Líneas del pedido ---------------------------------------------

    function agregarLinea(producto) {
        // Si el producto ya está en el pedido, solo se aumenta la cantidad.
        var $filaExistente = $cuerpo.find('tr[data-producto-id="' + producto.id + '"]');

        if ($filaExistente.length) {
            var $cantidad = $filaExistente.find('.input-cantidad');
            var nuevaCantidad = (parseInt($cantidad.val(), 10) || 0) + 1;

            $cantidad.val(Math.min(nuevaCantidad, producto.stock));

            recalcularFila($filaExistente);
            recalcularTotales();
            return;
        }

        var indice = contador++;

        var $fila = $('<tr></tr>')
            .attr('data-producto-id', producto.id)
            .attr('data-precio', producto.precio)
            .attr('data-impuesto', producto.impuesto)
            .attr('data-stock', producto.stock);

        $fila.append(
            $('<td></td>').text(producto.codigo + ' - ' + producto.nombre).append(
                $('<input type="hidden">')
                    .attr('name', 'Lineas[' + indice + '].Producto_Id')
                    .val(producto.id)
            )
        );

        $fila.append($('<td class="celda-precio"></td>').text(formatoMoneda(producto.precio)));

        $fila.append(
            $('<td></td>').append(
                $('<input type="number" class="form-control form-control-sm input-cantidad">')
                    .attr('name', 'Lineas[' + indice + '].Cantidad')
                    .attr('min', 1)
                    .attr('max', producto.stock)
                    .val(1)
            )
        );

        $fila.append(
            $('<td></td>').append(
                $('<select class="form-select form-select-sm input-descuento">')
                    .attr('name', 'Lineas[' + indice + '].Descuento_Id')
                    .html(opcionesDescuento())
            )
        );

        $fila.append($('<td class="celda-impuesto"></td>').text('0.00'));
        $fila.append($('<td class="fw-bold celda-total"></td>').text('0.00'));

        $fila.append(
            $('<td></td>').append(
                $('<button type="button" class="btn btn-sm btn-outline-danger btn-quitar">Quitar</button>')
            )
        );

        $cuerpo.append($fila);

        recalcularFila($fila);
        recalcularTotales();
        actualizarVisibilidad();
    }

    // Recalcula cuando cambia la cantidad o el descuento de una línea.
    $cuerpo.on('input change', '.input-cantidad, .input-descuento', function () {
        var $fila = $(this).closest('tr');

        // No permitir pedir más de lo que hay en bodega.
        if ($(this).hasClass('input-cantidad')) {
            var stock = parseInt($fila.attr('data-stock'), 10);
            var cantidad = parseInt($(this).val(), 10);

            if (isNaN(cantidad) || cantidad < 1) {
                $(this).val(1);
            } else if (cantidad > stock) {
                $(this).val(stock);
            }
        }

        recalcularFila($fila);
        recalcularTotales();
    });

    $cuerpo.on('click', '.btn-quitar', function () {
        $(this).closest('tr').remove();
        reindexarLineas();
        recalcularTotales();
        actualizarVisibilidad();
    });

    // Calcula el impuesto y el total de una línea, igual que en el servidor:
    // importeNeto = (precio * cantidad) - descuento; impuesto = importeNeto * %IVA.
    function recalcularFila($fila) {
        var precio = parseFloat($fila.attr('data-precio')) || 0;
        var impuestoPct = parseFloat($fila.attr('data-impuesto')) || 0;
        var cantidad = parseInt($fila.find('.input-cantidad').val(), 10) || 0;

        var $opcionDescuento = $fila.find('.input-descuento option:selected');
        var descuentoPct = parseFloat($opcionDescuento.attr('data-porcentaje')) || 0;

        var importeBruto = precio * cantidad;
        var importeDescuento = importeBruto * (descuentoPct / 100);
        var importeNeto = Math.round((importeBruto - importeDescuento) * 100) / 100;
        var impuestoLinea = Math.round(importeNeto * (impuestoPct / 100) * 100) / 100;
        var totalLinea = importeNeto + impuestoLinea;

        $fila.attr('data-neto', importeNeto);
        $fila.attr('data-impuesto-calculado', impuestoLinea);

        $fila.find('.celda-impuesto').text(formatoMoneda(impuestoLinea));
        $fila.find('.celda-total').text(formatoMoneda(totalLinea));
    }

    function recalcularTotales() {
        var subtotal = 0;
        var impuestos = 0;

        $cuerpo.find('tr').each(function () {
            subtotal += parseFloat($(this).attr('data-neto')) || 0;
            impuestos += parseFloat($(this).attr('data-impuesto-calculado')) || 0;
        });

        subtotal = Math.round(subtotal * 100) / 100;
        impuestos = Math.round(impuestos * 100) / 100;

        $('#totalSubtotal').text(formatoMoneda(subtotal));
        $('#totalImpuestos').text(formatoMoneda(impuestos));
        $('#totalGeneral').text(formatoMoneda(subtotal + impuestos));
    }

    // Vuelve a numerar Lineas[0], Lineas[1]... después de quitar una fila,
    // para que el model binding de ASP.NET Core no deje huecos en la lista.
    function reindexarLineas() {
        $cuerpo.find('tr').each(function (i, fila) {
            $(fila).find('[name^="Lineas["]').each(function () {
                var nuevoNombre = $(this).attr('name')
                    .replace(/Lineas\[\d+\]/, 'Lineas[' + i + ']');

                $(this).attr('name', nuevoNombre);
            });
        });

        contador = $cuerpo.find('tr').length;
    }

    function actualizarVisibilidad() {
        $mensajeSinProductos.toggle($cuerpo.find('tr').length === 0);
    }

    $('#formPedido').on('submit', function (evento) {
        if ($cuerpo.find('tr').length === 0) {
            evento.preventDefault();
            alert('Debe agregar al menos un producto al pedido.');
        }
    });

    actualizarVisibilidad();
});

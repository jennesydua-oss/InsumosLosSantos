// Pedidos/Create: búsqueda de productos vía AJAX (API) y cálculo de
// totales en vivo, sin recargar la página.
$(function () {
    var $buscar = $('#buscarProducto');
    var $resultados = $('#resultadosBusqueda');
    var $cuerpo = $('#cuerpoLineas');
    var $mensajeSinProductos = $('#mensajeSinProductos');

    var temporizador;
    var temporizadorCalculo;
    var numeroCalculo = 0; // Para ignorar respuestas viejas si llegan desordenadas.
    var contador = 0; // Índice usado para nombrar los inputs de cada línea.

    function formatoMoneda(valor) {
        return (Math.round(valor * 100) / 100).toFixed(2);
    }

    // Opciones de descuento (se copian de la plantilla de la vista).
    function opcionesDescuento() {
        return $('#plantillaDescuentos').html();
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
            $.getJSON('/api/productos/buscar', { q: termino })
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

        // Descuento: porcentaje de la lista o un monto fijo en colones.
        $fila.append(
            $('<td></td>').append(
                $('<select class="form-select form-select-sm input-descuento">')
                    .attr('name', 'Lineas[' + indice + '].Descuento_Id')
                    .html(opcionesDescuento()),
                $('<input type="number" class="form-control form-control-sm mt-1 input-fijo">')
                    .attr('name', 'Lineas[' + indice + '].Descuento_Fijo')
                    .attr('step', 1)
                    .attr('placeholder', 'Monto en ₡')
                    .prop('disabled', true)
                    .hide()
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

        recalcularTotales();
        actualizarVisibilidad();
    }

    // Recalcula cuando cambia la cantidad o el descuento de una línea.
    $cuerpo.on('input change', '.input-cantidad, .input-descuento, .input-fijo', function () {
        var $fila = $(this).closest('tr');

        // Mostrar el campo del monto solo si eligió "Monto fijo".
        if ($(this).hasClass('input-descuento')) {
            var esFijo = $(this).find('option:selected').data('tipo') === 'fijo';
            var $fijo = $fila.find('.input-fijo');

            $fijo.prop('disabled', !esFijo).toggle(esFijo);

            if (esFijo) {
                $fijo.focus();
            } else {
                $fijo.val('');
            }
        }

        // El monto fijo no puede ser negativo.
        if ($(this).hasClass('input-fijo') && parseFloat($(this).val()) < 0) {
            $(this).val(0);
        }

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

        recalcularTotales();
    });

    $cuerpo.on('click', '.btn-quitar', function () {
        $(this).closest('tr').remove();
        reindexarLineas();
        recalcularTotales();
        actualizarVisibilidad();
    });

    // --- Cálculo de totales con la API ------------------------------

    function mostrarTotales(subtotal, impuestos, total) {
        $('#totalSubtotal').text(formatoMoneda(subtotal));
        $('#totalImpuestos').text(formatoMoneda(impuestos));
        $('#totalGeneral').text(formatoMoneda(total));
    }

    function mostrarErrorCalculo(mensaje) {
        $('#errorCalculo').text(mensaje).toggle(!!mensaje);
    }

    // Espera un momento para no llamar a la API en cada tecla.
    function recalcularTotales() {
        clearTimeout(temporizadorCalculo);
        temporizadorCalculo = setTimeout(calcularEnServidor, 250);
    }

    function calcularEnServidor() {
        var $filas = $cuerpo.find('tr');

        if (!$filas.length) {
            mostrarTotales(0, 0, 0);
            mostrarErrorCalculo('');
            return;
        }

        var lineas = $filas.map(function () {
            var $fila = $(this);
            var descuentoId = $fila.find('.input-descuento').val();
            var $fijo = $fila.find('.input-fijo');
            var descuentoFijo = $fijo.prop('disabled') ? null : (parseFloat($fijo.val()) || 0);

            return {
                productoId: parseInt($fila.attr('data-producto-id'), 10),
                cantidad: parseInt($fila.find('.input-cantidad').val(), 10) || 1,
                descuentoId: descuentoId ? parseInt(descuentoId, 10) : null,
                descuentoFijo: descuentoFijo
            };
        }).get();

        var esteCalculo = ++numeroCalculo;

        $.ajax({
            url: '/api/pedidos/calcular',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(lineas),
            dataType: 'json'
        })
            .done(function (resultado) {
                if (esteCalculo !== numeroCalculo) {
                    return; // Llegó tarde: ya hay un cálculo más nuevo.
                }

                // Las líneas vienen en el mismo orden en que se enviaron.
                resultado.lineas.forEach(function (linea, i) {
                    var $fila = $filas.eq(i);

                    $fila.find('.celda-impuesto').text(formatoMoneda(linea.impuesto));
                    $fila.find('.celda-total').text(formatoMoneda(linea.total));
                    $fila.toggleClass('table-warning', !linea.stockSuficiente);
                });

                mostrarTotales(resultado.subtotal, resultado.impuestos, resultado.total);
                mostrarErrorCalculo('');
            })
            .fail(function (xhr) {
                if (esteCalculo !== numeroCalculo) {
                    return;
                }

                var mensaje = xhr.status === 401
                    ? 'Su sesión expiró. Vuelva a iniciar sesión.'
                    : (xhr.responseJSON && xhr.responseJSON.mensaje) ||
                      'No se pudieron calcular los totales. Intente de nuevo.';

                mostrarErrorCalculo(mensaje);
            });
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

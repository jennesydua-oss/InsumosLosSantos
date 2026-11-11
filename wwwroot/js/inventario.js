// Inventario: vista previa de cómo queda el stock antes de guardar el movimiento.
// Solo es una ayuda visual; la validación real (stock nunca negativo) la hace el servidor.
$(function () {
    var $tipo = $('#tipoMovimiento');
    var $producto = $('#productoMovimiento');
    var $cantidad = $('#cantidadMovimiento');
    var $vista = $('#vistaPrevia');

    function actualizarVistaPrevia() {
        var $opcion = $producto.find('option:selected');
        var cantidad = parseInt($cantidad.val(), 10);

        if (!$opcion.val() || isNaN(cantidad) || cantidad < 1) {
            $vista.hide();
            return;
        }

        var stock = parseInt($opcion.attr('data-stock'), 10);
        var minimo = parseInt($opcion.attr('data-minimo'), 10);
        var unidad = $opcion.attr('data-unidad');
        var esEntrada = $tipo.val() === 'Entrada';
        var resultado = esEntrada ? stock + cantidad : stock - cantidad;

        var texto;
        var clase;

        if (resultado < 0) {
            texto = 'No alcanza: hay ' + stock + ' en bodega.';
            clase = 'vista-previa--error';
        } else if (resultado <= minimo) {
            texto = 'Va a quedar en ' + resultado + ', por debajo del mínimo de ' + minimo + '.';
            clase = 'vista-previa--atencion';
        } else {
            texto = 'Va a quedar en ' + resultado + ', arriba del mínimo de ' + minimo + '.';
            clase = 'vista-previa--ok';
        }

        $vista
            .removeClass('vista-previa--ok vista-previa--atencion vista-previa--error')
            .addClass(clase)
            .text(texto + ' (' + unidad + ')')
            .show();
    }

    $tipo.add($producto).on('change', actualizarVistaPrevia);
    $cantidad.on('input', actualizarVistaPrevia);

    actualizarVistaPrevia();
});

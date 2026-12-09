// Búsqueda en vivo: la lista se actualiza mientras se escribe (AJAX).
$(function () {
    var $filtros = $('#filtros');
    var $lista = $('#lista');

    if (!$filtros.length || !$lista.length) {
        return;
    }

    var temporizador;

    function actualizarLista() {
        $.get($filtros.attr('action'), $filtros.serialize(), function (html) {
            $lista.html(html);
        });
    }

    $('#buscar').on('input', function () {
        clearTimeout(temporizador);
        temporizador = setTimeout(actualizarLista, 300);
    });

    $filtros.find('select').on('change', actualizarLista);

    // Pestañas de categoría (Productos).
    $('[data-categoria]').on('click', function (evento) {
        evento.preventDefault();

        $('#categoriaId').val($(this).attr('data-categoria'));
        $('[data-categoria]').removeClass('pestanas__item--activa');
        $(this).addClass('pestanas__item--activa');

        actualizarLista();
    });
});

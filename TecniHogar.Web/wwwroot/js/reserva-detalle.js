(function ($) {
    'use strict';

    $(function () {
        const $raiz = $('#detalleReserva');
        const id = Number($raiz.data('id'));
        const saldo = Number($raiz.data('saldo'));
        const esAdmin = String($raiz.data('admin')) === '1';

        $(document).on('click', '.js-accion', async function () {
            const accion = $(this).data('accion');
            let hecho = false;
            if (accion === 'cancelar') hecho = await th.reserva.cancelar(id, esAdmin);
            else if (accion === 'pagar') hecho = await th.reserva.pagarSaldo(id, saldo);
            else if (accion === 'calificar') hecho = await th.reserva.calificar(id);
            else if (accion === 'repetir') await th.reserva.contratarDeNuevo(id);
            if (hecho) setTimeout(() => window.location.reload(), 900);
        });
    });
})(jQuery);

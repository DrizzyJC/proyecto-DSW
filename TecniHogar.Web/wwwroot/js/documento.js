(function ($) {
    'use strict';

    $(document).on('submit', '.js-form-documento', async function (e) {
        e.preventDefault();
        const $form = $(this);
        const archivo = $form.find('input[type=file]')[0].files[0];
        if (!archivo) { th.error('Selecciona un archivo.'); return; }
        if (archivo.size > 5 * 1024 * 1024) { th.error('El archivo no puede superar los 5 MB.'); return; }
        const datos = new FormData();
        datos.append('tipo', $form.data('tipo'));
        datos.append('archivo', archivo);
        const $boton = $form.find('button').prop('disabled', true);
        try {
            const r = await th.postArchivo('/Documento/Subir', datos);
            if (th.resultado(r)) setTimeout(() => window.location.reload(), 900);
        } finally { $boton.prop('disabled', false); }
    });
})(jQuery);

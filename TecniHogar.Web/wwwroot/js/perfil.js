(function ($) {
    'use strict';

    $(function () {
        th.select2($('.js-select2'));
        $('#Telefono').on('input', function () { $(this).val($(this).val().replace(/\D/g, '').substring(0, 9)); });

        $('#foto').on('change', function () {
            const archivo = this.files && this.files[0];
            if (!archivo) return;
            if (archivo.size > 2 * 1024 * 1024) { th.error('La foto no puede superar los 2 MB.'); $(this).val(''); return; }
            const lector = new FileReader();
            lector.onload = (e) => {
                let $img = $('#fotoPerfil');
                if (!$img.length) { $('.th-avatar-lg').replaceWith('<img id="fotoPerfil" class="th-foto th-foto-lg" alt="Foto de perfil" />'); $img = $('#fotoPerfil'); }
                $img.attr('src', e.target.result);
            };
            lector.readAsDataURL(archivo);
        });

        $('#btnUbicacion').on('click', function () {
            if (!navigator.geolocation) { th.aviso('Tu navegador no permite obtener la ubicación.'); return; }
            navigator.geolocation.getCurrentPosition(function (pos) {
                $('#Latitud').val(pos.coords.latitude.toFixed(6));
                $('#Longitud').val(pos.coords.longitude.toFixed(6));
                $('#ubicacionTexto').html('<i class="bi bi-check-circle text-success"></i> Ubicación actualizada (' + pos.coords.latitude.toFixed(4) + ', ' + pos.coords.longitude.toFixed(4) + '). Guarda los cambios para aplicarla.');
            }, function () { th.aviso('No pudimos obtener tu ubicación.'); }, { enableHighAccuracy: true, timeout: 10000 });
        });

        $('#formPerfil').on('submit', async function (e) {
            e.preventDefault();
            const $form = $(this);
            if (!th.validar($form)) return;
            const r = await th.postArchivo('/Perfil/Guardar', new FormData(this));
            if (th.resultado(r)) {
                if (r.advertencia) th.aviso(r.advertencia);
                if (r.fotoRuta) $('#fotoPerfil').attr('src', r.fotoRuta);
                $('#foto').val('');
            }
        });
    });
})(jQuery);

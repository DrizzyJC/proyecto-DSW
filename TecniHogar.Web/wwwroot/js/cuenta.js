(function ($) {
    'use strict';

    const reglas = {
        longitud: (v) => v.length >= 8,
        mayuscula: (v) => /[A-Z]/.test(v),
        minuscula: (v) => /[a-z]/.test(v),
        numero: (v) => /\d/.test(v)
    };

    function actualizarRequisitos() {
        const valor = String($('#Clave').val() || '');
        $('#requisitosClave li').each(function () {
            const cumple = reglas[$(this).data('regla')](valor);
            $(this).toggleClass('text-success', cumple).toggleClass('text-muted', !cumple)
                .find('i').attr('class', cumple ? 'bi bi-check-circle-fill' : 'bi bi-circle');
        });
    }

    function ajustarDocumento() {
        const tipo = $('#TipoDocumento').val();
        const $numero = $('#NumeroDocumento');
        if (tipo === 'DNI') $numero.attr({ maxlength: 8, inputmode: 'numeric' });
        else if (tipo === 'CE') $numero.attr({ maxlength: 12, inputmode: 'text' });
        else $numero.attr({ maxlength: 12, inputmode: 'text' });
        if (tipo === 'DNI') $numero.val(String($numero.val() || '').replace(/\D/g, '').substring(0, 8));
    }

    async function cargarProvincias(idDepartamento, seleccion) {
        const $prov = $('#IdProvincia');
        $prov.html('<option value="">Selecciona</option>');
        $('#IdDistrito').html('<option value="">Selecciona</option>');
        if (!idDepartamento) return;
        const lista = await th.get('/Ubigeo/Provincias', { idDepartamento: idDepartamento });
        lista.forEach((p) => $prov.append($('<option>').val(p.idProvincia).text(p.nombre)));
        if (seleccion) { $prov.val(seleccion); await cargarDistritos(seleccion, $('#IdDistrito').data('seleccion')); }
        else if (lista.length === 1) { $prov.val(lista[0].idProvincia); await cargarDistritos(lista[0].idProvincia); }
    }

    async function cargarDistritos(idProvincia, seleccion) {
        const $dist = $('#IdDistrito');
        $dist.html('<option value="">Selecciona</option>');
        if (!idProvincia) return;
        const lista = await th.get('/Ubigeo/Distritos', { idProvincia: idProvincia, soloCobertura: false });
        lista.forEach((d) => $dist.append($('<option>').val(d.idDistrito).text(d.nombre)));
        if (seleccion) $dist.val(seleccion);
    }

    $(function () {
        if ($('.js-select2').length) th.select2($('.js-select2'));
        actualizarRequisitos();
        ajustarDocumento();
        $('#Clave').on('input', actualizarRequisitos);
        $('#TipoDocumento').on('change', ajustarDocumento);
        $('#NumeroDocumento').on('input', function () { if ($('#TipoDocumento').val() === 'DNI') $(this).val($(this).val().replace(/\D/g, '')); });
        $('#Telefono').on('input', function () { $(this).val($(this).val().replace(/\D/g, '').substring(0, 9)); });

        const $politica = $('#AceptaPolitica');
        const sincronizar = () => $('#btnRegistrar').prop('disabled', !$politica.is(':checked'));
        $politica.on('change', sincronizar);
        sincronizar();

        const $dep = $('#IdDepartamento');
        if ($dep.length) {
            $dep.on('change', () => cargarProvincias($dep.val()));
            $('#IdProvincia').on('change', function () { cargarDistritos($(this).val()); });
            if ($dep.data('seleccion')) { $dep.val($dep.data('seleccion')); cargarProvincias($dep.val(), $('#IdProvincia').data('seleccion')); }
            else if ($dep.find('option').length === 2) { $dep.val($dep.find('option').eq(1).val()); cargarProvincias($dep.val()); }
        }

        $('#btnUbicacion').on('click', function () {
            if (!navigator.geolocation) { th.aviso('Tu navegador no permite obtener la ubicación.'); return; }
            navigator.geolocation.getCurrentPosition(function (pos) {
                $('#Latitud').val(pos.coords.latitude.toFixed(6));
                $('#Longitud').val(pos.coords.longitude.toFixed(6));
                $('#ubicacionTexto').html('<i class="bi bi-check-circle text-success"></i> Ubicación registrada (' + pos.coords.latitude.toFixed(4) + ', ' + pos.coords.longitude.toFixed(4) + ').');
            }, function () { th.aviso('No pudimos obtener tu ubicación. Puedes continuar sin ella.'); }, { enableHighAccuracy: true, timeout: 10000 });
        });
    });
})(jQuery);

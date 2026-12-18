(function ($) {
    'use strict';

    const estado = { pagina: 1, tam: 9, lat: null, lng: null, items: [] };
    let mapa = null;
    let capa = null;

    function parametros() {
        return {
            idEspecialidad: $('#idEspecialidad').val() || null, idDistrito: $('#idDistrito').val() || null,
            puntajeMin: $('#puntajeMin').val(), fecha: $('#fecha').val() || null, lat: estado.lat, lng: estado.lng,
            orden: $('#orden').val(), pagina: estado.pagina, tam: estado.tam
        };
    }

    function tarjeta(t) {
        const nombre = t.nombres + ' ' + t.apellidos;
        const foto = t.fotoRuta ? '<img class="th-foto" src="' + th.esc(t.fotoRuta) + '" alt="">' : '<span class="th-avatar">' + th.esc(th.iniciales(nombre)) + '</span>';
        const distancia = t.distanciaKm !== null && t.distanciaKm !== undefined ? '<div class="small text-muted"><i class="bi bi-geo-alt"></i> A ' + Number(t.distanciaKm).toFixed(1) + ' km de ti</div>' : '';
        return '<div class="col-md-6 col-xl-4 js-tarjeta-tecnico" data-nombre="' + th.esc(nombre.toLowerCase()) + '"><div class="th-card th-card-hover h-100 p-3">' +
            '<div class="d-flex gap-3 align-items-center">' + foto +
            '<div><div class="fw-semibold">' + th.esc(nombre) + ' <i class="bi bi-patch-check-fill text-primary small"></i></div>' +
            '<div>' + th.estrellas(t.puntajePromedio) + ' <small class="text-muted">' + Number(t.puntajePromedio).toFixed(1) + ' (' + t.totalCalificaciones + ')</small></div>' +
            '<div class="small th-subtitulo"><i class="bi bi-briefcase"></i> ' + t.aniosExperiencia + ' años de experiencia</div>' + distancia + '</div></div>' +
            '<a class="btn btn-outline-primary btn-sm w-100 mt-3" href="/Tecnico/Perfil/' + t.idTecnico + '">Ver perfil y horarios</a></div></div>';
    }

    function dibujarMapa() {
        if (!window.L) return;
        if (!mapa) {
            L.Icon.Default.imagePath = '/lib/leaflet/images/';
            mapa = L.map('mapaTecnicos').setView([-12.1, -77.03], 12);
            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19, attribution: '&copy; OpenStreetMap' }).addTo(mapa);
            capa = L.layerGroup().addTo(mapa);
        }
        capa.clearLayers();
        const puntos = [];
        estado.items.forEach((t) => {
            if (t.latitud === null || t.latitud === undefined) return;
            puntos.push([t.latitud, t.longitud]);
            L.marker([t.latitud, t.longitud]).addTo(capa).bindPopup(
                '<strong>' + th.esc(t.nombres + ' ' + t.apellidos) + '</strong><br>Puntaje ' + Number(t.puntajePromedio).toFixed(1) + '<br><a href="/Tecnico/Perfil/' + t.idTecnico + '">Ver perfil</a>');
        });
        if (estado.lat !== null) {
            L.circleMarker([estado.lat, estado.lng], { radius: 9, color: '#ff8a1f', fillColor: '#ff8a1f', fillOpacity: .8 }).addTo(capa).bindPopup('Tu ubicación');
            puntos.push([estado.lat, estado.lng]);
        }
        if (puntos.length) mapa.fitBounds(puntos, { padding: [30, 30], maxZoom: 14 });
        setTimeout(() => mapa.invalidateSize(), 150);
    }

    async function cargar() {
        const $c = $('#resultadosTecnicos');
        th.cargando($c, 'Buscando técnicos...');
        const r = await th.get('/Tecnico/Buscar', parametros());
        estado.items = r.items;
        if (!r.items.length) {
            th.vacio($c, 'No encontramos técnicos con esos filtros. Prueba con otra fecha o distrito.', 'bi-person-x');
            th.paginacion('pag', 0, 1, estado.tam, irPagina);
        } else {
            $c.html(r.items.map(tarjeta).join(''));
            th.paginacion('pag', r.total, estado.pagina, estado.tam, irPagina);
            filtrarNombre();
        }
        dibujarMapa();
    }

    function filtrarNombre() {
        const texto = String($('#textoBusqueda').val() || '').trim().toLowerCase();
        $('.js-tarjeta-tecnico').each(function () { $(this).toggleClass('d-none', !!texto && String($(this).data('nombre')).indexOf(texto) === -1); });
    }

    function irPagina(p) { estado.pagina = p; cargar(); }
    function recargar() { estado.pagina = 1; cargar(); }

    $(function () {
        th.select2($('.js-select2'));
        th.fechaPicker('#fecha', { minDate: 'today', maxDate: new Date().fp_incr(30) });
        $('#idEspecialidad, #idDistrito, #puntajeMin, #fecha, #orden').on('change', recargar);
        $('#textoBusqueda').on('input', th.consultaDebounce(filtrarNombre, 400));

        $('#btnUbicacion').on('click', function () {
            if (!navigator.geolocation) { th.aviso('Tu navegador no permite obtener la ubicación.'); return; }
            navigator.geolocation.getCurrentPosition(function (pos) {
                estado.lat = Number(pos.coords.latitude.toFixed(6));
                estado.lng = Number(pos.coords.longitude.toFixed(6));
                $('#ubicacionTexto').html('<i class="bi bi-check-circle text-success"></i> Usando tu ubicación actual.');
                $('#orden').val('DISTANCIA');
                recargar();
            }, function () { th.aviso('No pudimos obtener tu ubicación.'); }, { enableHighAccuracy: true, timeout: 10000 });
        });

        $('#btnLimpiar').on('click', function () {
            $('#textoBusqueda').val('');
            $('#idEspecialidad, #idDistrito').val('').trigger('change.select2');
            $('#puntajeMin').val('0');
            $('#orden').val('PUNTAJE');
            const picker = document.querySelector('#fecha')._flatpickr;
            if (picker) picker.clear();
            estado.lat = estado.lng = null;
            $('#ubicacionTexto').text('');
            recargar();
        });

        cargar();
    });
})(jQuery);

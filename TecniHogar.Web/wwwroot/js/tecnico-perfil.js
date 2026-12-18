(function ($) {
    'use strict';

    const $raiz = $('#perfilTecnico');
    const idTecnico = Number($raiz.data('id'));
    const seleccion = { fecha: null, hora: null };

    async function cargarHorarios(fecha) {
        const $c = $('#horariosLibres');
        seleccion.fecha = fecha;
        seleccion.hora = null;
        th.cargando($c, 'Buscando horarios...');
        const r = await th.get('/Tecnico/Horarios', { idTecnico: idTecnico, fecha: fecha });
        if (r.ok === false) { th.vacio($c, r.mensaje, 'bi-exclamation-circle'); return; }
        $('#duracionTexto').text('Duración estimada del servicio: ' + th.duracion(r.duracion));
        if (!r.horarios.length) { th.vacio($c, 'No hay horarios libres ese día. Prueba con otra fecha.', 'bi-calendar-x'); return; }
        $c.html(r.horarios.map((h) => '<button type="button" class="btn btn-outline-primary btn-sm th-horario js-horario" data-hora="' + h.inicio + '">' + h.inicio + ' - ' + h.fin + '</button>').join(''));
    }

    $(function () {
        th.fechaPicker('#fechaReserva', {
            minDate: 'today', maxDate: new Date().fp_incr(Number($raiz.data('dias')) || 30),
            onChange: (fechas, texto) => { if (texto) cargarHorarios(texto); }
        });

        $('#horariosLibres').on('click', '.js-horario', function () {
            $('.js-horario').removeClass('active');
            $(this).addClass('active');
            seleccion.hora = $(this).data('hora');
        });

        $('#btnContratar').on('click', async function () {
            const r = await th.post('/Carrito/SeleccionarTecnico', { idTecnico: idTecnico, fecha: seleccion.fecha, hora: seleccion.hora });
            if (r.ok) {
                th.ok(r.mensaje);
                setTimeout(() => { window.location.href = r.url; }, 600);
            } else th.error(r.mensaje);
        });

        $('#btnMasCalificaciones').on('click', async function () {
            const $boton = $(this);
            const pagina = Number($boton.data('pagina')) + 1;
            const r = await th.get('/Tecnico/Calificaciones/' + idTecnico, { pagina: pagina, tam: 5 });
            $('#listaCalificaciones').append(r.items.map((c) =>
                '<div class="border-bottom py-2"><div class="d-flex justify-content-between"><span>' + th.estrellas(c.puntuacion) + ' <strong class="ms-1">' + th.esc(c.cliente) + '</strong></span>' +
                '<small class="text-muted">' + th.fecha(c.fecha) + '</small></div>' + (c.comentario ? '<div class="small">' + th.esc(c.comentario) + '</div>' : '') + '</div>').join(''));
            $boton.data('pagina', pagina);
            if (pagina * 5 >= r.total) $boton.remove();
        });

        const lat = parseFloat($raiz.data('lat'));
        const lng = parseFloat($raiz.data('lng'));
        if (window.L && $('#mapaTecnico').length && !isNaN(lat) && !isNaN(lng)) {
            L.Icon.Default.imagePath = '/lib/leaflet/images/';
            const mapa = L.map('mapaTecnico').setView([lat, lng], 13);
            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19, attribution: '&copy; OpenStreetMap' }).addTo(mapa);
            L.circle([lat, lng], { radius: 800, color: '#0b5ed7' }).addTo(mapa);
        }
    });
})(jQuery);

(function ($) {
    'use strict';

    const colores = ['#0b5ed7', '#ff8a1f', '#198754', '#6f42c1', '#dc3545', '#20c997', '#6c757d', '#0dcaf0'];

    $(async function () {
        if (!window.Chart || !$('#graficoDias').length) return;
        const datos = await th.get('/Inicio/Indicadores');

        new Chart($('#graficoDias'), {
            type: 'line',
            data: {
                labels: datos.reservasPorDia.map((p) => th.fecha(p.fecha).substring(0, 5)),
                datasets: [{ label: 'Reservas', data: datos.reservasPorDia.map((p) => p.total), borderColor: colores[0], backgroundColor: 'rgba(11,94,215,.12)', fill: true, tension: .3 }]
            },
            options: { maintainAspectRatio: false, plugins: { legend: { display: false } }, scales: { y: { beginAtZero: true, ticks: { precision: 0 } } } }
        });

        new Chart($('#graficoEstados'), {
            type: 'doughnut',
            data: {
                labels: datos.reservasPorEstado.map((p) => p.estado.replace(/_/g, ' ')),
                datasets: [{ data: datos.reservasPorEstado.map((p) => p.total), backgroundColor: colores }]
            },
            options: { maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } } }
        });

        new Chart($('#graficoServicios'), {
            type: 'bar',
            data: {
                labels: datos.serviciosTop.map((p) => p.servicio),
                datasets: [{ label: 'Unidades contratadas', data: datos.serviciosTop.map((p) => p.total), backgroundColor: colores[0] }]
            },
            options: { maintainAspectRatio: false, indexAxis: 'y', plugins: { legend: { display: false } }, scales: { x: { beginAtZero: true, ticks: { precision: 0 } } } }
        });
    });
})(jQuery);

(function ($) {
    'use strict';

    th.mantenimiento({
        listar: '/Material/Listar', formulario: '/Material/Formulario', guardar: '/Material/Guardar',
        vacio: 'No hay materiales con esos filtros.',
        filtros: () => ({ buscar: $('#fBuscar').val(), idEspecialidad: $('#fEspecialidad').val() || null, estado: $('#fEstado').val() || null, soloStockBajo: $('#fStockBajo').is(':checked') }),
        id: (f) => f.idMaterial,
        columnas: [
            { render: (f) => '<code>' + th.esc(f.codigo) + '</code>' },
            { render: (f) => '<strong>' + th.esc(f.nombre) + '</strong><div class="small text-muted">' + th.esc(f.especialidad) + ' · ' + th.esc(f.unidadMedida) + '</div>' },
            { clase: 'text-end', render: (f) => th.moneda(f.precioUnitario) },
            { clase: 'text-end', render: (f) => (f.stockBajo ? '<span class="badge text-bg-danger" title="Stock en el mínimo o por debajo">' + f.stock + '</span>' : String(f.stock)) },
            { clase: 'text-end', render: (f) => f.stockMinimo },
            { render: (f) => th.estado(f.estado ? 'ACTIVO' : 'INACTIVO') }
        ],
        acciones: () => '<button type="button" class="btn btn-outline-secondary btn-sm" data-accion="stock" title="Ajustar stock"><i class="bi bi-plus-slash-minus"></i></button>',
        alAccion: async function (accion, f) {
            if (accion !== 'stock') return false;
            const r = await Swal.fire({
                title: 'Ajustar stock', showCancelButton: true, reverseButtons: true, confirmButtonText: 'Aplicar ajuste', cancelButtonText: 'Cancelar',
                html: '<div class="text-start"><p class="small text-muted mb-2">' + th.esc(f.nombre) + ' · stock actual <strong>' + f.stock + '</strong></p>' +
                    '<label class="form-label" for="swCantidad">Cantidad (use negativos para descontar)</label><input type="number" class="form-control mb-2" id="swCantidad" step="1" value="1">' +
                    '<label class="form-label" for="swMotivo">Motivo</label><input class="form-control" id="swMotivo" maxlength="200"></div>',
                preConfirm: function () {
                    const cantidad = parseInt($('#swCantidad').val(), 10);
                    const motivo = String($('#swMotivo').val() || '').trim();
                    if (!cantidad) { Swal.showValidationMessage('Ingresa una cantidad distinta de cero.'); return false; }
                    if (!motivo) { Swal.showValidationMessage('Indica el motivo del ajuste.'); return false; }
                    return { cantidad: cantidad, motivo: motivo };
                }
            });
            if (!r.isConfirmed) return false;
            const res = await th.post('/Material/AjustarStock', { idMaterial: f.idMaterial, cantidad: r.value.cantidad, motivo: r.value.motivo });
            if (res.ok && res.stockBajo) th.aviso('El stock quedó en ' + res.stockActual + ', por debajo del mínimo.');
            return th.resultado(res);
        },
        estado: {
            url: '/Material/CambiarEstado', activo: (f) => f.estado, datos: (f, nuevo) => ({ id: f.idMaterial, estado: nuevo }),
            texto: (f, activo) => (activo ? 'El material dejará de mostrarse en el catálogo.' : 'El material volverá a mostrarse en el catálogo.')
        }
    });
})(jQuery);

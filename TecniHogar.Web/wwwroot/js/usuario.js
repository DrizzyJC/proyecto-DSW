(function ($) {
    'use strict';

    const roles = { 1: 'Administrador', 2: 'Cliente', 3: 'Técnico' };

    th.mantenimiento({
        listar: '/Usuario/Listar', formulario: '/Usuario/Formulario', guardar: '/Usuario/Guardar',
        vacio: 'No hay usuarios con esos filtros.',
        filtros: () => ({ buscar: $('#fBuscar').val(), idRol: $('#fRol').val() || null, estado: $('#fEstado').val() || null }),
        id: (f) => f.idUsuario,
        columnas: [
            { render: (f) => '<strong>' + th.esc(f.nombreCompleto) + '</strong><div class="small text-muted">' + th.esc(f.correo) + ' · ' + th.esc(f.tipoDocumento) + ' ' + th.esc(f.numeroDocumento) + '</div>' },
            { render: (f) => '<span class="badge text-bg-secondary">' + th.esc(roles[f.idRol] || f.rol) + '</span>' },
            { render: (f) => th.estado(f.estado) + (f.motivoSuspension ? '<div class="small text-danger">' + th.esc(f.motivoSuspension) + '</div>' : '') },
            { render: (f) => (f.ultimoAcceso ? th.fechaHora(f.ultimoAcceso) : '<span class="text-muted">Nunca</span>') }
        ],
        acciones: (f) =>
            ((f.estado === 'ACTIVO' || f.estado === 'PENDIENTE') ? '<button type="button" class="btn btn-outline-danger btn-sm" data-accion="suspender" title="Suspender"><i class="bi bi-slash-circle"></i></button> ' : '') +
            ((f.estado === 'SUSPENDIDO' || f.estado === 'INACTIVO') ? '<button type="button" class="btn btn-outline-success btn-sm" data-accion="reactivar" title="Reactivar"><i class="bi bi-arrow-counterclockwise"></i></button> ' : '') +
            '<button type="button" class="btn btn-outline-secondary btn-sm" data-accion="clave" title="Restablecer contraseña"><i class="bi bi-key"></i></button>',
        alAccion: async function (accion, f) {
            if (accion === 'suspender') {
                const motivo = await th.pedirTexto({ titulo: 'Suspender la cuenta', etiqueta: 'Motivo de la suspensión (se muestra al usuario)', textoBoton: 'Suspender', max: 200 });
                if (!motivo) return false;
                return th.resultado(await th.post('/Usuario/Suspender', { idUsuario: f.idUsuario, motivo: motivo }));
            }
            if (accion === 'reactivar') {
                if (!(await th.confirmar('¿Reactivar la cuenta?', 'El usuario podrá volver a iniciar sesión.', 'Reactivar', 'question'))) return false;
                return th.resultado(await th.postForm('/Usuario/Reactivar/' + f.idUsuario, {}));
            }
            if (accion === 'clave') {
                if (!(await th.confirmar('¿Restablecer la contraseña?', 'Se generará una contraseña temporal para ' + th.esc(f.nombreCompleto) + '.', 'Restablecer', 'warning'))) return false;
                const r = await th.postForm('/Usuario/RestablecerClave/' + f.idUsuario, {});
                if (th.resultado(r) && r.claveTemporal) await th.mostrarClave('Contraseña restablecida', r.claveTemporal);
            }
            return false;
        }
    });
})(jQuery);

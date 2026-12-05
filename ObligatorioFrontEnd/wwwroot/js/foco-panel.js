// Manejo de foco del SidePanel: atrapa el tabulado dentro del diálogo,
// cierra con Escape aunque el foco haya salido y devuelve el foco al
// elemento que abrió el panel.
let disparador = null;
let handlerActual = null;

function enfocables(panel) {
    return [...panel.querySelectorAll(
        'a[href], button:not([disabled]), input:not([disabled]):not([type="hidden"]), ' +
        'select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])')]
        .filter(el => el.getClientRects().length > 0);
}

export function iniciar(panel, selectorCierre = '.icon-button') {
    if (!panel) return;

    disparador = document.activeElement;

    const primero = enfocables(panel)[0];
    (primero ?? panel).focus();

    soltar();

    handlerActual = (e) => {
        if (e.key === 'Tab') {
            const items = enfocables(panel);
            if (items.length === 0) {
                e.preventDefault();
                panel.focus();
                return;
            }

            const first = items[0];
            const last = items[items.length - 1];
            const activo = document.activeElement;

            if (e.shiftKey && (activo === first || activo === panel || !panel.contains(activo))) {
                e.preventDefault();
                last.focus();
            } else if (!e.shiftKey && (activo === last || !panel.contains(activo))) {
                e.preventDefault();
                first.focus();
            }
        } else if (e.key === 'Escape' && !e.target.closest?.('select')) {
            // Cierra el diálogo esté donde esté el foco; en un <select> abierto
            // Escape pertenece al control nativo.
            const cerrar = panel.querySelector(selectorCierre);
            if (cerrar) {
                e.preventDefault();
                e.stopPropagation();
                cerrar.click();
            }
        }
    };

    document.addEventListener('keydown', handlerActual, true);
}

export function cerrar() {
    if (disparador && document.body.contains(disparador)) {
        disparador.focus();
    }

    disparador = null;
}

export function soltar() {
    if (handlerActual) {
        document.removeEventListener('keydown', handlerActual, true);
        handlerActual = null;
    }
}

export function enfocar(id) {
    document.getElementById(id)?.focus();
}

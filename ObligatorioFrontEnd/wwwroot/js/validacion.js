// Apoyo de validación: cuando el envío falla, lleva el foco al primer campo
// con error para que el usuario no tenga que buscarlo dentro del formulario.
export function enfocarPrimerError(formId) {
    const form = document.getElementById(formId);
    if (!form) return;

    const invalido = form.querySelector('.invalid, [aria-invalid="true"]');
    if (!invalido) return;

    invalido.focus();

    const suave = !window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    invalido.scrollIntoView({ block: 'nearest', behavior: suave ? 'smooth' : 'auto' });
}

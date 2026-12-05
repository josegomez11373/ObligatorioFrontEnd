using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ObligatorioFrontEnd.Components.Shared;

/// <summary>
/// Base de los formularios: cuando la validación falla, lleva el foco al primer
/// campo con error. El formulario debe tener un id para poder ubicarlo desde el
/// navegador (ver wwwroot/js/validacion.js).
/// </summary>
public abstract class FormularioBase : ComponentBase, IAsyncDisposable
{
    [Inject] protected IJSRuntime JS { get; set; } = default!;

    private IJSObjectReference? _modulo;

    protected async Task EnfocarPrimerErrorAsync(string formularioId)
    {
        try
        {
            _modulo ??= await JS.InvokeAsync<IJSObjectReference>("import", "./js/validacion.js");
            await _modulo.InvokeVoidAsync("enfocarPrimerError", formularioId);
        }
        catch (Exception exception) when (exception is JSException or JSDisconnectedException or InvalidOperationException)
        {
            // Sin circuito no hay foco que mover.
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_modulo is null)
        {
            return;
        }

        try
        {
            await _modulo.DisposeAsync();
        }
        catch (Exception exception) when (exception is JSDisconnectedException or ObjectDisposedException or InvalidOperationException)
        {
            // Circuito cerrado: nada que liberar del lado del navegador.
        }
    }
}

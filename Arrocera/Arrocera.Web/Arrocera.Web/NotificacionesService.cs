using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace Arrocera.Web.Services;

public record NotificacionItem(
    Guid Id,
    string Entidad,
    string Accion,
    string? Detalle,
    DateTime Fecha,
    bool Leida = false);

public class NotificacionesService : IAsyncDisposable
{
    private readonly NavigationManager _navigation;
    private HubConnection? _hubConnection;
    private readonly List<NotificacionItem> _notificaciones = [];

    public IReadOnlyList<NotificacionItem> Notificaciones => _notificaciones;
    public int NoLeidasCount => _notificaciones.Count(n => !n.Leida);
    public event Action? OnCambio;

    public NotificacionesService(NavigationManager navigation)
    {
        _navigation = navigation;
    }

    public async Task IniciarAsync()
    {
        if (_hubConnection is not null)
        {
            return;
        }

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(_navigation.ToAbsoluteUri("/arroceraHub"))
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<string, string, string?>("CambioRegistrado", (entidad, accion, detalle) =>
        {
            _notificaciones.Insert(0, new NotificacionItem(
                Guid.NewGuid(),
                entidad,
                accion,
                detalle,
                DateTime.Now,
                Leida: false));

            OnCambio?.Invoke();
        });

        await _hubConnection.StartAsync();
    }

    public async Task EnviarCambioAsync(string entidad, string accion, string? detalle = null)
    {
        if (_hubConnection is { State: HubConnectionState.Connected })
        {
            await _hubConnection.InvokeAsync("NotificarCambio", entidad, accion, detalle);
        }
    }

    public void MarcarTodasLeidas()
    {
        for (var i = 0; i < _notificaciones.Count; i++)
        {
            if (!_notificaciones[i].Leida)
            {
                _notificaciones[i] = _notificaciones[i] with { Leida = true };
            }
        }

        OnCambio?.Invoke();
    }

    public void MarcarLeida(Guid id)
    {
        var idx = _notificaciones.FindIndex(n => n.Id == id);
        if (idx >= 0 && !_notificaciones[idx].Leida)
        {
            _notificaciones[idx] = _notificaciones[idx] with { Leida = true };
            OnCambio?.Invoke();
        }
    }

    public void Limpiar()
    {
        _notificaciones.Clear();
        OnCambio?.Invoke();
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection is not null)
        {
            await _hubConnection.DisposeAsync();
        }
    }
}
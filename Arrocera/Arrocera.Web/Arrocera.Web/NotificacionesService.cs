using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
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
    private readonly AuthenticationStateProvider _authStateProvider;
    private HubConnection? _hubConnection;
    private ClaimsPrincipal? _currentUser;
    private bool _subscribedAuthState;
    private readonly List<NotificacionItem> _notificaciones = [];

    public IReadOnlyList<NotificacionItem> Notificaciones => _notificaciones;
    public int NoLeidasCount => _notificaciones.Count(n => !n.Leida);
    public event Action? OnCambio;

    public NotificacionesService(
        NavigationManager navigation,
        AuthenticationStateProvider authStateProvider)
    {
        _navigation = navigation;
        _authStateProvider = authStateProvider;
    }

    public async Task IniciarAsync()
    {
        if (!_subscribedAuthState)
        {
            _authStateProvider.AuthenticationStateChanged += OnAuthenticationStateChanged;
            _subscribedAuthState = true;
        }

        var authState = await _authStateProvider.GetAuthenticationStateAsync();
        _currentUser = authState.User;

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

    private void OnAuthenticationStateChanged(Task<AuthenticationState> task)
    {
        _ = ActualizarUsuarioAsync(task);
    }

    private async Task ActualizarUsuarioAsync(Task<AuthenticationState> task)
    {
        try
        {
            var state = await task;
            _currentUser = state.User;
        }
        catch
        {
            // Evita excepciones no observadas si el circuito cambia o se cierra
        }
    }

    public async Task EnviarCambioAsync(string entidad, string accion, string? detalle = null)
    {
        var user = _currentUser ?? (await _authStateProvider.GetAuthenticationStateAsync()).User;
        if (user.IsInRole("Administrador"))
        {
            return;
        }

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
        if (_subscribedAuthState)
        {
            _authStateProvider.AuthenticationStateChanged -= OnAuthenticationStateChanged;
            _subscribedAuthState = false;
        }

        if (_hubConnection is not null)
        {
            await _hubConnection.DisposeAsync();
        }
    }
}

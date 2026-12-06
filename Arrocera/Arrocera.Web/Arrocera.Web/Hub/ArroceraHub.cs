using Microsoft.AspNetCore.SignalR;

namespace Arrocera.Web.Hubs;

public class ArroceraHub : Hub
{
    public async Task NotificarCambio(string entidad, string accion, string? detalle = null)
    {
        await Clients.All.SendAsync("CambioRegistrado", entidad, accion, detalle);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace HookHarbor.Hubs
{
    [Authorize]
    public class DeliveryHub : Hub
    {
    }
}

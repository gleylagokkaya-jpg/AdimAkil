using AdimAkil.Models;
using AdimAkil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AdimAkil.Hubs
{
    [Authorize(Roles = AppRoles.PanelRoles)]
    public class AdminHub : Hub
    {
        public const string Url = "/hubs/admin";

        private static readonly Dictionary<string, string> Online = new();
        private static readonly object Lock = new();

        public override async Task OnConnectedAsync()
        {
            var name = Context.User?.GetFullName() ?? "Yönetici";
            lock (Lock) Online[Context.ConnectionId] = name;
            await Clients.All.SendAsync("onlineUsers", OnlineNames());
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            lock (Lock) Online.Remove(Context.ConnectionId);
            await Clients.All.SendAsync("onlineUsers", OnlineNames());
            await base.OnDisconnectedAsync(exception);
        }

        public async Task Broadcast(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            message = message.Trim();
            if (message.Length > 200) message = message[..200];
            await Clients.All.SendAsync("notify", new
            {
                type = "info",
                icon = "📣",
                title = Context.User?.GetFullName() ?? "Yönetici",
                message,
                url = (string?)null,
                time = DateTime.Now.ToString("HH:mm")
            });
        }

        private static List<string> OnlineNames()
        {
            lock (Lock) return Online.Values.Distinct().OrderBy(n => n).ToList();
        }
    }
}

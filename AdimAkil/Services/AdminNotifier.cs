using AdimAkil.Hubs;
using AdimAkil.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace AdimAkil.Services
{
    public class AdminNotifier
    {
        private readonly IHubContext<AdminHub> _hub;
        private readonly ReservationRepository _reservationRepository;
        private readonly ContactRepository _contactRepository;
        private readonly BlogCommentRepository _commentRepository;

        public AdminNotifier(IHubContext<AdminHub> hub, ReservationRepository reservationRepository,
            ContactRepository contactRepository, BlogCommentRepository commentRepository)
        {
            _hub = hub;
            _reservationRepository = reservationRepository;
            _contactRepository = contactRepository;
            _commentRepository = commentRepository;
        }

        public async Task NotifyAsync(string type, string icon, string title, string message, string? url = null)
        {
            try
            {
                await _hub.Clients.All.SendAsync("notify", new
                {
                    type,
                    icon,
                    title,
                    message,
                    url,
                    time = DateTime.Now.ToString("HH:mm")
                });
                await SendCountersAsync();
            }
            catch
            {
            }
        }

        public async Task SendCountersAsync()
        {
            await _hub.Clients.All.SendAsync("counters", new
            {
                pending = _reservationRepository.Count(r => r.Status == Models.ReservationStatus.Pending),
                active = _reservationRepository.Count(r => r.Status == Models.ReservationStatus.Active),
                total = _reservationRepository.Count(),
                unread = _contactRepository.UnreadCount(),
                comments = _commentRepository.Count(),
                revenue = _reservationRepository.TotalRevenue()
            });
        }
    }
}

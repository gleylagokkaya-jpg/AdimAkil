namespace AdimAkil.ViewModels
{
    public class AdminMessageListViewModel
    {
        public string? Q { get; set; }
        public bool OnlyUnread { get; set; }
        public List<ContactViewModel> Messages { get; set; } = new();
        public int UnreadCount { get; set; }
    }
}

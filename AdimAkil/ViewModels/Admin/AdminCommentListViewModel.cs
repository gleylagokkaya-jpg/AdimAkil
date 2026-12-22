using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdimAkil.ViewModels
{
    public class AdminCommentListViewModel
    {
        public string? Q { get; set; }
        public int? PostId { get; set; }

        public bool? Approved { get; set; }

        public List<BlogCommentViewModel> Comments { get; set; } = new();
        public List<SelectListItem> Posts { get; set; } = new();
        public int HiddenCount { get; set; }
    }
}

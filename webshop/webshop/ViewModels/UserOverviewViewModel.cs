using webshop.Models;

namespace webshop.ViewModels
{
    public class UserOverviewViewModel
    {
        public List<UserDetailsViewModel> Users { get; set; } = new List<UserDetailsViewModel>();
    }
}

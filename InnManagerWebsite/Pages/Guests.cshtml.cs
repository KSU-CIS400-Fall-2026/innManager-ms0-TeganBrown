using InnManager;
using InnManager.Guests;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InnManagerWebsite.Pages
{
    public class GuestsModel : PageModel
    {
        public IEnumerable<Guest> Guests => HotelSampleData.Guests;

        public void OnGet()
        {
        }
    }
}

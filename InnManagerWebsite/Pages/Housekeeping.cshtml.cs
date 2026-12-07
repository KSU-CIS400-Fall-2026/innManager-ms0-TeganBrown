using InnManager;
using InnManager.Housekeeping;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InnManagerWebsite.Pages
{
    public class HousekeepingModel : PageModel
    {
        public IEnumerable<HousekeepingTask> HousekeepingTasks => HotelSampleData.HousekeepingTasks;

        public void OnGet()
        {
        }
    }
}

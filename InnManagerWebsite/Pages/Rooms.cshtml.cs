using InnManager;
using InnManager.Enums;
using InnManager.Rooms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InnManagerWebsite.Pages
{
    public class RoomsModel : PageModel
    {
        

        /// <summary>
        /// Gets the rooms in the sample hotel.
        /// </summary>
        public IEnumerable<Room> Rooms => HotelSampleData.Rooms;

        public IEnumerable<Room> ResultRooms;

        [BindProperty(SupportsGet = true)]
        public string? SearchTerms { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Type { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool? IsAvailable { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? MinRate { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? MaxRate { get; set; }

        public IEnumerable<Room> SearchRooms(string? searchTerms, string? type, bool? isAvailable, decimal? minRate, decimal? maxRate)
        {
            var rooms = Rooms;

            if (!string.IsNullOrEmpty(searchTerms))
            {
                rooms = rooms.Where(r => r.roomNumber.Contains(searchTerms, StringComparison.CurrentCultureIgnoreCase));
            }
            if (!string.IsNullOrEmpty(type))
            {
                rooms = rooms.Where(r => r.roomType.ToString() == type);
            }
            if (isAvailable.HasValue)
            {
                if (isAvailable == true)
                {
                   rooms = rooms.Where(r => r.Status == RoomStatus.Available);
                }
                else if (isAvailable == false)
                {
                    rooms = rooms.Where(r => r.Status != RoomStatus.Available);
                }
            }

            if (minRate.HasValue && maxRate.HasValue)
            {
                rooms = rooms.Where(r => r.NightlyRate >= minRate && r.NightlyRate <= maxRate);
            }

            return rooms;
        }


        public void OnGet()
        {
            ResultRooms = SearchRooms(SearchTerms, Type, IsAvailable, MinRate, MaxRate);
        }
    }
}

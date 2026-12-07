using InnManager;
using InnManager.Reservations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InnManagerWebsite.Pages
{
    public class ReservationsModel : PageModel
    {
        public IEnumerable<Reservation> Reservations => HotelSampleData.Reservations;

        public IEnumerable<Reservation> ResultReservations;

        [BindProperty(SupportsGet = true)]
        public string? SearchTerms { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedStatus { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? MinAmount { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? MaxAmount { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? MinDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? MaxDate { get; set; }

        public IEnumerable<Reservation> SearchReservations(string? searchTerms, string? selectedStatus, decimal? minAmount, decimal? maxAmount, DateTime? minDate, DateTime? maxDate)
        {
            var reservations = Reservations;
            if (!string.IsNullOrEmpty(searchTerms))
            {
                reservations = reservations.Where(r => r.GuestName.Contains(searchTerms, StringComparison.CurrentCultureIgnoreCase) || r.Room.ToString().Contains(searchTerms, StringComparison.CurrentCultureIgnoreCase) || r.ReservationNumber.ToString().Contains(searchTerms, StringComparison.CurrentCultureIgnoreCase));
            }
            if (!string.IsNullOrEmpty(selectedStatus))
            {
                reservations = reservations.Where(r => r.Status.ToString() == selectedStatus);
            }
            if (minAmount.HasValue && maxAmount.HasValue)
            {
                reservations = reservations.Where(r => r.ReservationCost >= minAmount.Value && r.ReservationCost <= maxAmount.Value);
            }
            if (minDate.HasValue && maxDate.HasValue)
            {
                reservations = reservations.Where(r => r.CheckInDate >= minDate.Value && r.CheckOutDate <= maxDate.Value);
            }
            return reservations;
        }

        public void OnGet()
        {
            ResultReservations = SearchReservations(SearchTerms, SelectedStatus, MinAmount, MaxAmount, MinDate, MaxDate);
        }
    }
}

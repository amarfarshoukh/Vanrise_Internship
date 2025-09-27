using System;

namespace vanrise_internship.Models.ViewModels
{
    public class PhoneReservationViewModel
    {
        public int ID { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public int PhoneNumberID { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime BED { get; set; }
        public DateTime? EED { get; set; }

        // Filters
        public int? ClientFilter { get; set; }
        public int? PhoneNumberFilter { get; set; }
    }
}

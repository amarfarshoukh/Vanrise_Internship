using System.Collections.Generic;

namespace vanrise_internship.Models
{
    public class PhoneNumber
    {
        public int ID { get; set; }
        public string Number { get; set; }
        public string Device { get; set; } // Could be enum if needed
                                           // Foreign key to Client
        public int ClientId { get; set; }
        public virtual Client Client { get; set; }

        // Reservations
        public virtual ICollection<PhoneReservation> PhoneReservations { get; set; }
    }
}

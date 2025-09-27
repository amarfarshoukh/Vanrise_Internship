using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace vanrise_internship.Models
{
    public class PhoneReservation
    {
        public int ID { get; set; }

        [Column("ClientID")]          // must match DB exactly
        public int ClientID { get; set; }

        [Column("PhoneNumberID")]
        public int PhoneNumberID { get; set; }

        public DateTime BED { get; set; }
        public DateTime? EED { get; set; }

        public virtual Client Client { get; set; }
        public virtual PhoneNumber PhoneNumber { get; set; }
    }

}

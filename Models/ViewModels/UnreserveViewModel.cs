using System.Collections.Generic;
using System.Web.Mvc;

namespace vanrise_internship.Models.ViewModels
{
    public class UnreserveViewModel
    {
        public int ClientID { get; set; }
        public int PhoneNumberID { get; set; }
        public IEnumerable<SelectListItem> ActivePhones { get; set; }
    }
}

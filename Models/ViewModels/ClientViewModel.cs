using System;
using vanrise_internship.Models;

namespace vanrise_internship.Models.ViewModels
{
    public class ClientViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public CEEnum Type { get; set; }
        public DateTime? BirthDate { get; set; }

        // Filters
        public string NameFilter { get; set; }
        public CEEnum? TypeFilter { get; set; }
    }
}

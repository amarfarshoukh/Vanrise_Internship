namespace vanrise_internship.Models.ViewModels
{
    public class PhoneNumberViewModel
    {
        public int ID { get; set; }
        public string Number { get; set; }
        public string Device { get; set; }

        // Filters
        public string NumberFilter { get; set; }
        public string DeviceFilter { get; set; }
    }
}

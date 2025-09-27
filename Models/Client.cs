using System;

namespace vanrise_internship.Models
{
    public enum CEEnum
    {
        Individual = 1,
        Organization = 2
    }

    public class Client
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public CEEnum Type { get; set; }
        public DateTime? BirthDate { get; set; }
    }
}

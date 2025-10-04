using System;
using System.ComponentModel.DataAnnotations;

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

        [Required(ErrorMessage = "Client name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Client type is required")]
        public CEEnum Type { get; set; }

        [DataType(DataType.Date)]
        [CustomValidation(typeof(Client), nameof(ValidateAge))]
        public DateTime? BirthDate { get; set; }

        // Age validation (must be 18+)
        public static ValidationResult ValidateAge(DateTime? birthDate, ValidationContext context)
        {
            if (!birthDate.HasValue)
                return ValidationResult.Success;

            var age = DateTime.Now.Year - birthDate.Value.Year;
            if (birthDate.Value > DateTime.Now.AddYears(-age)) age--;

            return age < 18
                ? new ValidationResult("Client must be at least 18 years old.")
                : ValidationResult.Success;
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace DentalClinic.Api.DTOs.PatientDTOs
{
    public class CreatePatientDTO
    {
        [Required]
        [MaxLength(75)]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Address { get; set; } = string.Empty;
        [Range(1,110)]
        public int Age { get; set; }
        [Phone]
        public string Phone { get; set; } = string.Empty;

    }
}

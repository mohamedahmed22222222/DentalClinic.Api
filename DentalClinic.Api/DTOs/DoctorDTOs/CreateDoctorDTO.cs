using System.ComponentModel.DataAnnotations;

namespace DentalClinic.Api.DTOs.DoctorDTOs
{
    public class CreateDoctorDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Phone]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(150)]
        public string Specialization { get; set; } = string.Empty;
    }
}

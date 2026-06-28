using System.ComponentModel.DataAnnotations;

namespace DentalClinic.Api.DTOs.TreatmentDTOs
{
    public class CreateTreatmentDTO
    {
        public int AppointmentId { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public decimal Cost { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace DentalClinic.Api.DTOs.AppoinmentsDTOs
{
    public class CreateAppoinmentDTO
    {
        [Required]
        public int PatientId { get;set;}
        [Required]
        public int DoctorId { get;set;}

        public DateTime AppoinmentDate { get;set;}

        public string status { get; set; } = "pending";

    }
}

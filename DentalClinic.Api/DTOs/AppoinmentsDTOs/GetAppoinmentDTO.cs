namespace DentalClinic.Api.DTOs.AppoinmentsDTOs
{
    public class GetAppoinmentDTO
    {

        public int Id { get; set; }

        public string PatientName { get; set; } = string.Empty; 
        public string DoctorName { get; set; } = string.Empty; 

        public DateTime AppiontmentDate { get; set; }

        public string Status { get; set; } = string.Empty ; 


    }
}

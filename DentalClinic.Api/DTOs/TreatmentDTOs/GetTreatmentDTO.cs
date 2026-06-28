namespace DentalClinic.Api.DTOs.TreatmentDTOs
{
    public class GetTreatmentDTO
    {
        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal Cost { get; set; }

        public int AppointmentId { get; set; }
    }
}

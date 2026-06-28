namespace DentalClinic.Api.DTOs.TreatmentDTOs
{
    public class UpdateTreatmentDTO
    {
        public string Description { get; set; } = string.Empty;

        public decimal Cost { get; set; }
    }
}

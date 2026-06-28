namespace DentalClinic.Api.DTOs.DoctorDTOs
{
    public class GetDoctorDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;
    }
}

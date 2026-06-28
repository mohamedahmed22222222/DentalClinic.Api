namespace DentalClinic.Api.Entities
{
    public class Treatment
    {
        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal Cost { get; set; }

        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;
    }
}

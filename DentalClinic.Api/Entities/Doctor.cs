namespace DentalClinic.Api.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty ;
      // public int UserId { get; set; }

       //public User user { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}

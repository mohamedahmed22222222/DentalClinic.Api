namespace DentalClinic.Api.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PatientID { get; set; }

        public Patient Patient { get; set; } = null!;
        public int DoctorID { get; set; }

        public Doctor Doctor { get; set; } = null!;
         
        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();


    }
}

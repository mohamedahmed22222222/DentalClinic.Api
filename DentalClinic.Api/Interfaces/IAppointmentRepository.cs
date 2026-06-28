using DentalClinic.Api.Entities;

namespace DentalClinic.Api.Interfaces
{
    public interface IAppointmentRepository
    {
        public List<Appointment> GetAllAppoinments();
        public Appointment GetAppointmentById(int id);


        void AddAPPO(Appointment appointment);

        void UpdateAPPO(Appointment appointment);

        void DeleteAPPO(int id);
        void Save();

    }
}

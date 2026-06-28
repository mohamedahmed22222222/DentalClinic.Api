using DentalClinic.Api.Entities;

namespace DentalClinic.Api.Interfaces
{
    public interface IDoctorRepository
    {
        public List<Doctor> GetAllDoctors();
        public Doctor GetDoctorById(int id);


        void AddDoctor(Doctor doctor);

        void UpdateDoctor(Doctor doctor);

        void DeleteDoctor(int id);
        void Save();
    }
}

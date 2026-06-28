using DentalClinic.Api.Entities;

namespace DentalClinic.Api.Interfaces
{
    public interface IPatientRepository
    {
        public List<Patient> GetAllPatients();
        public Patient GetPatientById(int id);

        public Patient GetPatientByName(string name);

        void Add(Patient patient);

        void Update(Patient patient);  

        void Delete(int id);
        void Save();



    }
}

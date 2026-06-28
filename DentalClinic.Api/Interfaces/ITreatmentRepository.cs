using DentalClinic.Api.Entities;

namespace DentalClinic.Api.Interfaces
{
    public interface ITreatmentRepository
    {
        public List<Treatment> GetAllTreatments();
        public Treatment GetTreatmentById(int id);


        void Add(Treatment treatment);

        void Update(Treatment treatment);

        void Delete(int id);
        void Save();

    }
}

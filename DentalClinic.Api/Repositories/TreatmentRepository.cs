using DentalClinic.Api.Data;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Api.Repositories
{
    public class TreatmentRepository : ITreatmentRepository
    {
         ClinicDbContext _context;

        public TreatmentRepository(ClinicDbContext context)
        {
            _context = context;
        }
        public List<Treatment> GetAllTreatments() 
        {
            return  _context.Treatments
                .Include(t => t.Appointment)
                .ToList();

        }
        public Treatment GetTreatmentById(int id) 
        {

            return  _context.Treatments
                .Include(t => t.Appointment)
                .FirstOrDefault(t => t.Id == id);
        }
        

      

        public void Add(Treatment treatment) 
        {
            _context.Treatments.AddAsync(treatment);



        }

        public void Update(Treatment treatment) 
        {

            _context.Treatments.Update(treatment);
        }

       public  void Delete(int id) 
        {
            Treatment treatment = _context.Treatments.Find(id);

            _context.Treatments.Remove(treatment);
        }
        public void Save() 
        {
            _context.SaveChanges();
        }

    }
}

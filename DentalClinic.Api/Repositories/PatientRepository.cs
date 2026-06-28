
using DentalClinic.Api.Data;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Api.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        public ClinicDbContext _db;
        public PatientRepository(ClinicDbContext db)
        {
            _db = db;
        }

        public List<Patient> GetAllPatients() 
        {
            return  _db.Patients.ToList();
        
        }


        public Patient GetPatientById(int id) 
        {
            return  _db.Patients.Find(id);
        
        }

        public Patient GetPatientByName(string name) 
        {
        
        return   _db.Patients.FirstOrDefault(n=>n.Name==name);
        }

         public void Add(Patient patient) 
        {
         _db.Patients.AddAsync(patient);
        
        }

        public void Update(Patient patient) 
        {
         _db.Patients.Update(patient);
        }

        public void Delete(int id) 
        {
            Patient p = _db.Patients.Find(id);
            _db.Remove(p);
        
        
        }
        public void Save() 
        {
        _db.SaveChanges();
        }


    }
}

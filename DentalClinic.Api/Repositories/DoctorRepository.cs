using DentalClinic.Api.Data;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace DentalClinic.Api.Repositories
{
    public class DoctorRepository :IDoctorRepository
    {
        public ClinicDbContext _context;
        public DoctorRepository(ClinicDbContext context)
        {
            _context = context;
            
        }
        public List<Doctor> GetAllDoctors() 
        {
            return  _context.doctors
               
               .Include(d => d.Appointments)
               .ToList();

        }
        public Doctor GetDoctorById(int id) 
        {

            return  _context.doctors
                .Include(d => d.Appointments)
                .FirstOrDefault(d => d.Id == id);

        }


        public void AddDoctor(Doctor doctor) 
        {

            _context.doctors.Add(doctor);


        }

        public void UpdateDoctor(Doctor doctor) 
        {

            _context.doctors.Update(doctor);
        }

        public void DeleteDoctor(int id) 
        {
            Doctor doctor = _context.doctors.Find(id);
            _context.doctors.Remove(doctor);


        }
        public void Save() 
        {
            _context.SaveChanges();
        
        }
    }
}

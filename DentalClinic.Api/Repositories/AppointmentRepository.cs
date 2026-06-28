using DentalClinic.Api.Data;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Api.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        ClinicDbContext _context;

        public AppointmentRepository(ClinicDbContext context)

        {
            _context = context;
            
        }

        public List<Appointment> GetAllAppoinments()
        {
            return _context.Appointments.Include(a=> a.Patient).Include(a=>a.Doctor).ToList();

        }


        public Appointment GetAppointmentById(int id)
        {
            return _context.Appointments.Include(a => a.Patient).Include(a => a.Doctor).FirstOrDefault(a=>a.Id==id);

        }



        public void AddAPPO(Appointment appointment)
        {
            _context.Appointments.Add(appointment);

        }

        public void UpdateAPPO(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
        }

        public void DeleteAPPO(int id)
        {
            Appointment APP = _context.Appointments.Find(id);

            _context.Remove(APP);


        }
        public void Save()
        {
            _context.SaveChanges();
        }


    }
}

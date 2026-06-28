using DentalClinic.Api.DTOs.AppoinmentsDTOs;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DentalClinic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        IAppointmentRepository _repository;
        public AppointmentsController(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var appointments = _repository.GetAllAppoinments();
            //List<GetAppoinmentDTO> appoDto = new List<GetAppoinmentDTO>();

            var result = appointments.Select(a => new GetAppoinmentDTO
            {
                Id = a.Id,
                PatientName = a.Patient.Name,
                DoctorName = a.Doctor.Name,
                AppiontmentDate = a.AppointmentDate,
                Status = a.Status
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id) 
        {
           
                var appointment =  _repository.GetAppointmentById(id);

                if (appointment == null)
                    return NotFound();

                GetAppoinmentDTO dto = new()
                {
                    Id = appointment.Id,
                    PatientName = appointment.Patient.Name,
                    DoctorName = appointment.Doctor.Name,
                    AppiontmentDate = appointment.AppointmentDate,
                    Status = appointment.Status
                };

                return Ok(dto);
            }




        [HttpPost]
        public async Task<IActionResult> Create(CreateAppoinmentDTO dto)
        {
            Appointment appointment = new()
            {
                PatientID = dto.PatientId,
                DoctorID = dto.DoctorId,
                AppointmentDate = dto.AppoinmentDate,
                Status = dto.status
            };

             _repository.AddAPPO(appointment);

            _repository.Save();

            return Ok("Appointment Created Successfully");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateAppiontmentDTO dto)
        {
            var appointment =  _repository.GetAppointmentById(id);

            if (appointment == null)
                return NotFound();

            appointment.AppointmentDate = dto.AppiontmentDate;
            appointment.Status = dto.Status;

            _repository.UpdateAPPO(appointment);

            _repository.Save();

            return Ok("Appointment Updated Successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment =  _repository.GetAppointmentById(id);

            if (appointment == null)
                return NotFound();

            _repository.DeleteAPPO(id);

             _repository.Save();

            return Ok("Appointment Deleted Successfully");
        }




    }

}


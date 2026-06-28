using DentalClinic.Api.DTOs.DoctorDTOs;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DentalClinic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        IDoctorRepository _repository;
        public DoctorsController(IDoctorRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var doctors =  _repository.GetAllDoctors();

            var result = doctors.Select(d => new GetDoctorDTO
            {
                Id = d.Id,
                Name = d.Name,
                Phone = d.phone,
                Specialization = d.Specialization
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var doctor =  _repository.GetDoctorById(id);

            if (doctor == null)
                return NotFound();

            GetDoctorDTO dto = new()
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Phone = doctor.phone,
                Specialization = doctor.Specialization
            };

            return Ok(dto);
        }

        [HttpPost]
        public IActionResult Create(CreateDoctorDTO dto)
        {
            Doctor doctor = new()
            {
                Name = dto.Name,
                phone = dto.Phone,
                Specialization = dto.Specialization,
                
            };

            
             _repository.AddDoctor(doctor);

             _repository.Save();

            return Ok("Doctor Added Successfully");
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateDoctorDTO dto)
        {
            var doctor =  _repository.GetDoctorById(id);
            if (doctor == null)
                return NotFound();

            doctor.Name = dto.Name;
            doctor.phone = dto.Phone;
            doctor.Specialization = dto.Specialization;

            _repository.UpdateDoctor(doctor);

            _repository.Save();

            return Ok("Doctor Updated Successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var doctor =  _repository.GetDoctorById(id);

            if (doctor == null)
                return NotFound();

            _repository.DeleteDoctor(id);

            _repository.Save();

            return Ok("Doctor Deleted Successfully");
        }



    }
    }

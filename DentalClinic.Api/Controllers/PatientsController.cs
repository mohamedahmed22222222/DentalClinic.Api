using DentalClinic.Api.DTOs.PatientDTOs;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DentalClinic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        public IPatientRepository _repository;

        public PatientsController(IPatientRepository repository)
        {
            _repository=repository;
        }
        [HttpGet]

        public IActionResult GetALL() 
        {
            List<Patient> ListofPatients= _repository.GetAllPatients();
            List<GetPatientDTO> listPatientDTO = new List<GetPatientDTO>();
            foreach(Patient p in ListofPatients) 
            {
                GetPatientDTO patientDTO = new GetPatientDTO
                {
                    Name= p.Name,
                    Age= p.Age,
                    Address= p.Address,
                    Phone= p.Phone
                };
                listPatientDTO.Add(patientDTO);
            
            }

            return Ok(listPatientDTO);

        
        
        
        }

        [HttpGet("{id:int}")]

        public IActionResult GetPatientById(int id) 
        {
            Patient patient = _repository.GetPatientById(id);
            GetPatientDTO PatientDTO = new GetPatientDTO
            {
                Name = patient.Name,
                Age = patient.Age,
                Address = patient.Address,
                Phone = patient.Phone

            };

            return Ok(PatientDTO);
            

        }

    
        [HttpGet("{name:alpha}")]

        public IActionResult GetPatientByName(string name) 
        {
            Patient patient = _repository.GetPatientByName(name);
            GetPatientDTO PatientDTO = new GetPatientDTO
            {
                Name = patient.Name,
                Age = patient.Age,
                Address = patient.Address,
                Phone = patient.Phone

            };

            return Ok(PatientDTO);

        }

        [HttpPost]

        public IActionResult CreatePatient(CreatePatientDTO patient)
        {
            Patient patient1 = new Patient
            {
                Name = patient.Name,
                Age = patient.Age,
                Address = patient.Address,
                Phone = patient.Phone
            }; 
            _repository.Add(patient1);
            return Created();

        }

        [HttpPut("{id}")]
        public IActionResult updatePatient(UpdatePatientDTO patient,int id) 
        {
            Patient patient1=_repository.GetPatientById(id);
            if (patient1 == null) return BadRequest();
            patient1.Phone = patient.Phone;
            patient1.Age = patient.Age;
            patient1.Address = patient.Address;
            patient1.Name = patient.Name;
            _repository.Update(patient1);
            _repository.Save();
            return Ok(new {message="patient update success"});    

        
        }

        [HttpDelete]

        public IActionResult DeletePatient(int id) 
        {
        Patient patient = _repository.GetPatientById(id);
            if (patient == null) return BadRequest();
            _repository.Delete(id);
            _repository.Save(); 
            return Ok();
        
        }





    }
}

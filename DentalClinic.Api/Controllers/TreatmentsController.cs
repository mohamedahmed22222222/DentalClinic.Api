using DentalClinic.Api.DTOs.TreatmentDTOs;
using DentalClinic.Api.Entities;
using DentalClinic.Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DentalClinic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentsController : ControllerBase
    {
        public ITreatmentRepository _repository;

        public TreatmentsController(ITreatmentRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public  IActionResult GetAll()
        {
            var treatments =  _repository.GetAllTreatments();

            var result = treatments.Select(t => new GetTreatmentDTO
            {
                Id = t.Id,
                Description = t.Description,
                Cost = t.Cost,
                AppointmentId = t.AppointmentId
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var treatment =  _repository.GetTreatmentById(id);

            if (treatment == null)
                return NotFound();

            return Ok(new GetTreatmentDTO
            {
                Id = treatment.Id,
                Description = treatment.Description,
                Cost = treatment.Cost,
                AppointmentId = treatment.AppointmentId
            });
        }

        [HttpPost]
        public IActionResult Create(CreateTreatmentDTO dto)
        {
            Treatment treatment = new()
            {
                AppointmentId = dto.AppointmentId,
                Description = dto.Description,
                Cost = dto.Cost
            };

             _repository.Add(treatment);

            _repository.Save();

            return Ok("Treatment Added Successfully");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateTreatmentDTO dto)
        {
            var treatment =  _repository.GetTreatmentById(id);

            if (treatment == null)
                return NotFound();

            treatment.Description = dto.Description;
            treatment.Cost = dto.Cost;

            _repository.Update(treatment);

             _repository.Save();

            return Ok("Treatment Updated Successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var treatment =  _repository.GetTreatmentById(id);

            if (treatment == null)
                return NotFound();

            _repository.Delete(id);

             _repository.Save();

            return Ok("Treatment Deleted Successfully");
        }
    }





}


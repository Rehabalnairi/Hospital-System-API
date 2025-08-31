using HospitalSystem.Models;
using HospitalSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalSystem.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }
     
        [HttpPost("AddPatient")]
        public IActionResult AddPatient(string patientName, int Age, Gender gender)
        {
            try
            {
                if (patientName == null)
                {
                    return BadRequest("Patient data is null");
                }

                var patient = new Patient
                {
                    PName = patientName,
                    age = Age,
                    gender = gender
                };
                _patientService.AddPatient(patient);
              return CreatedAtAction(nameof(AddPatient), new { id = patient.PID }, patient);
              //  return Ok(); 
            }
            catch (Exception ex) 
            {
                ex.ToString(); 
                return StatusCode(500,"Error ");
            }

        }


        [HttpGet("GetAllPatients")]
        public IActionResult GetAllPatients()
        {
            try
            {
                var patients = _patientService.GetAllPatients();
                return Ok(patients);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }
        }


        [HttpGet("GetPatientById/{id}")]
        public IActionResult GetPatientById(int id)
        {
            var patient = _patientService.GetById(id);
            if (patient == null)
                return NotFound($"Patient with ID {id} not found.");

            return Ok(patient);
        }

       
        [HttpPut("UpdatePatient/{id}")]
        public IActionResult UpdatePatient(int id, [FromBody] Patient updated)
        {

            var result = _patientService.UpdatePatient(id, updated);
            if (!result)
                return NotFound($"Patient with ID {id} not found.");

            return NoContent();
        }

       
        [HttpDelete("DeletePatient/{id}")]
        public IActionResult DeletePatient(int id)
        {
            var result = _patientService.DeletePatient(id);
            if (!result)
                return NotFound($"Patient with ID {id} not found.");

            return NoContent();
        }
    }
}

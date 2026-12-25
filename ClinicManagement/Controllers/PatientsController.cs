using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Exceptions;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
   
    public class PatientsController(
        IPatientService patientService,
        IValidator<CreatePatientDto> createValidator,
        IValidator<UpdatePatientDto> updateValidator
        ) : ApiBaseController
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct = default)
        {
            var result = await patientService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id,CancellationToken ct = default)
        {
            var result = await patientService.GetByIdAsync(id,ct);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDto>> CreateAsync(CreatePatientDto dto,CancellationToken ct = default)
        {
            var res = await createValidator.ValidateAsync(dto);
            if (!res.IsValid)
                return ValidationProblem(toModelState(res));
            var result = await patientService.CreateAsync(dto,ct);
            return CreatedAtAction("GetAllAsync", new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateAsync(int id, UpdatePatientDto dto,CancellationToken ct = default)
        {
            var res = await updateValidator.ValidateAsync(dto);
            if (!res.IsValid)
                return ValidationProblem(toModelState(res));
            var result = await patientService.UpdateAsync(id,dto,ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await patientService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpGet("{id:int}/appointments")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetPatientAppointments(int id,CancellationToken ct = default)
        {
            var appointments = await patientService.GetByIdWithAppointmentAsync(id, ct);
            return Ok(appointments);
        }
    }
}

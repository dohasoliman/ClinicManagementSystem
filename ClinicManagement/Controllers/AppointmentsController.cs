using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    public class AppointmentsController(IAppointmentService appointmentService,
         IValidator<CreateAppointmentDto> createValidator) : ApiBaseController
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            return Ok(await appointmentService.SearchAsync(doctorId, date, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct = default)
        {
            return Ok(await appointmentService.GetByIdAsync(id, ct));
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto,CancellationToken ct = default)
        {
            var result = await createValidator.ValidateAsync(dto);
            if (!result.IsValid)
                return ValidationProblem(toModelState(result));

            var appointment = await appointmentService.CreateAsync(dto, ct);
            return CreatedAtAction("GetAll",new {id  = appointment.Id},appointment);
        }

        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            var result =  await appointmentService.CancelAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPost("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id, CancellationToken ct = default)
        {
            var result = await appointmentService.CompleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}

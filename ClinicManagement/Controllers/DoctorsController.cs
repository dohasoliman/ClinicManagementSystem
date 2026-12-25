using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController(
        IDoctorService doctorService,
        IValidator<CreateDoctorDto> createValidator,
        IValidator<UpdateDoctorDto> updateValidator
        ) : ApiBaseController
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAllAsync(CancellationToken ct = default)
        {
            var result = await doctorService.GetAllAsync(ct);
            return Ok(result);
        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetByIdAsync(int id,CancellationToken ct = default)
        {
            var result = await doctorService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<DoctorDto>> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var res = await createValidator.ValidateAsync(dto);
            if (!res.IsValid)
                return ValidationProblem(toModelState(res));
            var result = await doctorService.CreateAsync(dto, ct);
            return CreatedAtAction("GetAllAsync",new {id = result.Id} ,result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto , CancellationToken ct = default)
        {
            var res = await updateValidator.ValidateAsync(dto);
            if (!res.IsValid)
                return ValidationProblem(toModelState(res));
            var result = await doctorService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete (int id,CancellationToken ct = default)
        {
            var result = await doctorService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

    }
}

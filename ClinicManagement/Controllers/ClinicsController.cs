using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController(
        IClinicService clinicService,
        IValidator<CreateClinicDto> createValidator,
        IValidator<UpdateClinicDto> updateValidator
        ) : ApiBaseController
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAllAsync(CancellationToken ct = default)
        {
            var result = await clinicService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct = default)
        {
            var result = await clinicService.GetByIdAsync(id, ct);
            if(result is null) return NotFound();
            
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            var res = await createValidator.ValidateAsync(dto);
            if (!res.IsValid)
                return ValidationProblem(toModelState(res));
            var result = await clinicService.CreateAsync(dto, ct);
            return CreatedAtAction("GetById", new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var res = await updateValidator.ValidateAsync(dto,ct);
            if (!res.IsValid)
                return ValidationProblem(toModelState(res));
            var result = await clinicService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteAsync(int id, CancellationToken ct = default)
        {
            var result = await clinicService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> ChangeStatus(int id,UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.ChangeStatusAsync(id,dto, ct);
            return result ? NoContent() : NotFound();
        }

    }

    
}

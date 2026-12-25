using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities.Enums;
using FluentValidation;

namespace ClinicManagement.Validators.Clinics
{
    public class CreateClinicDtoValidator : AbstractValidator<CreateClinicDto>
    {
        public CreateClinicDtoValidator()
        {
            RuleFor(C => C.Name).NotEmpty().Length(3, 100);

            RuleFor(C => C.Specialty).NotEmpty().Length(3, 100);

            RuleFor(C => C.Phone).NotEmpty().Matches(@"^(10|11|12|15)\d{8}$");

            RuleFor(C => C.Location).NotEmpty().Length(5, 200);
        }
    }
}

using ClinicManagement.DTOs.Clinics;
using FluentValidation;

namespace ClinicManagement.Validators.Clinics
{
    public class UpdateClinicDtoValidator : AbstractValidator<UpdateClinicDto>
    {
        public UpdateClinicDtoValidator()
        {
            RuleFor(C => C.Name).NotEmpty().Length(3, 100);

            RuleFor(C => C.Specialty).NotEmpty().Length(3, 100);

            RuleFor(C => C.Phone).NotEmpty().Matches(@"^(10|11|12|15)\d{8}$");

            RuleFor(C => C.Location).NotEmpty().Length(5, 200);
        }
    }
}

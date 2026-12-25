using ClinicManagement.DTOs.Patients;
using FluentValidation;

namespace ClinicManagement.Validators.Patients
{
    public class UpdatePatientDtoValidator : AbstractValidator<UpdatePatientDto>
    {
        public UpdatePatientDtoValidator()
        {
            RuleFor(P => P.FullName).NotEmpty().Length(3, 100);

            RuleFor(P => P.Phone).NotEmpty().Matches(@"^(10|11|12|15)\d{8}$");

            RuleFor(P => P.Email).EmailAddress().When(P => string.IsNullOrEmpty(P.Email));

            RuleFor(P => P.DateOfBirth)
                    .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
                    .WithMessage("date of birth cannot be in the future");

            RuleFor(P => P.Gender).IsInEnum();
        }
    }
}

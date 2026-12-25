using ClinicManagement.DTOs.Doctors;
using FluentValidation;

namespace ClinicManagement.Validators.Doctors
{
    public class UpdateDoctorDtoValidator : AbstractValidator<UpdateDoctorDto>
    {
        public UpdateDoctorDtoValidator()
        {
            RuleFor(D => D.FullName).NotEmpty().Length(3, 100);

            RuleFor(D => D.Email).NotEmpty().EmailAddress();

            RuleFor(D => D.Phone).NotEmpty().Matches(@"^(10|11|12|15)\d{8}$");

            RuleFor(D => D.Title).IsInEnum();

            RuleFor(D => D.YearsOfExperience).GreaterThan(0);

            RuleFor(D => D.ClinicId).NotEmpty().GreaterThan(0);
        }
    }
}

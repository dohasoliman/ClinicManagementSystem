using ClinicManagement.DTOs.Appointments;
using FluentValidation;

namespace ClinicManagement.Validators.Appointments
{
    public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
    {
        private static readonly int[] AllowedDuration = [15, 30, 45, 60];
        public CreateAppointmentDtoValidator()
        {
            RuleFor(A => A.DoctorId).GreaterThan(0);
            RuleFor(A => A.PatientId).GreaterThan(0);

            RuleFor(A => A.StartDate).GreaterThan(_ => DateTime.Now);

            RuleFor(A => A.DurationMinutes).Must(D => AllowedDuration.Contains(D));
        }
    }
}

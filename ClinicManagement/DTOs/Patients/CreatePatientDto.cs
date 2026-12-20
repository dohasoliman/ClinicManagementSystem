using ClinicManagement.Entities.Enums;

namespace ClinicManagement.DTOs.Patients
{
    public class CreatePatientDto
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}

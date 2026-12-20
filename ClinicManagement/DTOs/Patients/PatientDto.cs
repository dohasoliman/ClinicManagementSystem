using ClinicManagement.Entities.Enums;

namespace ClinicManagement.DTOs.Patients
{
    public class PatientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; }
    }
}

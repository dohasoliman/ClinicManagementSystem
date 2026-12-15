using ClinicManagement.Entities.Enums;

namespace ClinicManagement.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName  { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }
        public string? ClinicName { get; set; }

    }
}

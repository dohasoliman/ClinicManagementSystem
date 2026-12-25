using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Entities
{
    public class Patient : BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }

        public ICollection<Appointment> Appointments { get; set; }

    }
}

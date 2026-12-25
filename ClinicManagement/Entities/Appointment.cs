using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Entities
{
    public class Appointment : BaseEntity<int>
    {
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    }
}

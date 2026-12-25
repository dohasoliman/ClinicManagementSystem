namespace ClinicManagement.DTOs.Appointments
{
    public class CreateAppointmentDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartDate { get; set; }
        public int DurationMinutes { get; set; }
    }
}

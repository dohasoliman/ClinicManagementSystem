namespace ClinicManagement.Entities
{
    public class Clinic : BaseEntity<int>
    {
        public string Name { get; set; }
        public string specialty { get; set; }
        public string Location { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Doctor> Doctors { get; set; }
    }
}

namespace ClinicSystem.Entites
{
    public class Clinic : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public bool IsActive { get; set; }
        public IEnumerable<Doctor> Doctors { get; set; }
    }
}

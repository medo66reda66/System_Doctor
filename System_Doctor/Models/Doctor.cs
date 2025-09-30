namespace System_Doctor.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty;
        public string? Specialization { get; set; }
        public string? PhoneNumber { get; set; }
        public int Age { get; set; }
        public string? ImageUrl { get; set; }
        public List<Patient>? Patients { get; set; }
    }
}

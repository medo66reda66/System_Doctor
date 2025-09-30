using Microsoft.EntityFrameworkCore;

namespace System_Doctor.Models
{
    [PrimaryKey(nameof(PatientId))]
    public class Patient
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }=null!;

    }
}

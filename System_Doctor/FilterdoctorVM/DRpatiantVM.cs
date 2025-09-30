using System_Doctor.Models;

namespace System_Doctor.FilterdoctorVM
{
    public class DRpatiantVM
    {
        internal Patient? patient;

        public List<Doctor> Doctors { get; set; }
        public List<Patient> Patients { get; set; }
    }
}

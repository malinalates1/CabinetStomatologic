using System;

namespace CabinetStomatologic.Web.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public DateTime DataProgramare { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string Status { get; set; }
    }
}

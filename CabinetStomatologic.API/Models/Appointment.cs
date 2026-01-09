using System;
using System.ComponentModel.DataAnnotations;

namespace CabinetStomatologic.API.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Data programarii este obligatorie")]
        public DateTime DataProgramare { get; set; }

        [Required(ErrorMessage = "Pacientul este obligatoriu")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Doctorul este obligatoriu")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Statusul este obligatoriu")]
        public string Status { get; set; }
    }
}

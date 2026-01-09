using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CabinetStomatologic.Mobile.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public DateTime DataProgramare { get; set; }
        public int DoctorId { get; set; }
        public string Status { get; set; }
    }
}

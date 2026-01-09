using System;
using System.ComponentModel.DataAnnotations;

namespace CabinetStomatologic.API.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        public DateTime DataTrimitere { get; set; }

        [Required]
        public string Mesaj { get; set; }
    }
}

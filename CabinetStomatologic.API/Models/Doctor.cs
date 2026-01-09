using System.ComponentModel.DataAnnotations;

namespace CabinetStomatologic.API.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Numele doctorului este obligatoriu")]
        public string Nume { get; set; }

        [Required(ErrorMessage = "Specializarea este obligatorie")]
        public string Specializare { get; set; }
    }
}

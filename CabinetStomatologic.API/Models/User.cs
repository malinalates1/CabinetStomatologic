using System.ComponentModel.DataAnnotations;

namespace CabinetStomatologic.API.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Email obligatoriu")]
        [EmailAddress(ErrorMessage = "Email invalid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Parola obligatorie")]
        public string Parola { get; set; }

        [Required(ErrorMessage = "Rol obligatoriu")]
        public string Rol { get; set; } // Pacient / Medic / Admin
    }
}

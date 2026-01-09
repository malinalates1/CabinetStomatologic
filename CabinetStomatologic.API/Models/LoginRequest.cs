using System.ComponentModel.DataAnnotations;

namespace CabinetStomatologic.API.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email obligatoriu")]
        [EmailAddress(ErrorMessage = "Email invalid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Parola obligatorie")]
        public string Parola { get; set; }
    }
}

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido")]
        [DisplayName("Correo electrónico")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [DisplayName("Contraseña")]
        public string Password { get; set; }

        [DisplayName("¿Recordar sesión?")]
        public bool RememberMe { get; set; }
    }
}
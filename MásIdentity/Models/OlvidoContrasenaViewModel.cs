using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class OlvidoContrasenaViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage="Debe ingresar un correo válido")]
        public string Email { get; set; }
    }
}

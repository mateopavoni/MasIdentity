using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class CambiarContrasenaViewModel
    {
        [Required(ErrorMessage = "La contraseña actual es obligatoria")]
        [DataType(DataType.Password)]
        [DisplayName("Contraseña actual")]
        public string Password { get; set; }

        [Required(ErrorMessage = "La nueva contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "La nueva contraseña debe tener mínimo 6 caracteres")]
        [DisplayName("Nueva contraseña")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Debe confirmar la nueva contraseña")]
        [DataType(DataType.Password)]
        [Compare("NuevaContrasena", ErrorMessage = "Las contraseñas no coinciden")] // ¡Ojo aquí! Debe coincidir con el nombre de arriba
        [DisplayName("Confirmar nueva contraseña")]
        public string ConfirmPassword { get; set; }
    }
}
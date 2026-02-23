using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class ConfirmarAccesoExternoViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido")]
        [DisplayName("Correo electrónico")]
        public string Email { get; set; }

        public string? ReturnUrl { get; set; }
    }
}

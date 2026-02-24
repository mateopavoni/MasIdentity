using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class Login2FAViewModel
    {
        [Required(ErrorMessage = "Debes ingresar el código")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "El código debe tener exactamente 6 dígitos")]
        [Display(Name = "Código de autenticación")]
        public string Codigo { get; set; }
        public bool RecordarDispositivo { get; set; }
        public bool RecordarMe { get; set; }
        public string ReturnUrl { get; set; }


    }
}

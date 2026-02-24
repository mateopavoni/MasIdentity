using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class AutentificacionDosFactoresViewModel
    {
        public string ClaveSecreta { get; set; }

        public string CodigoQR { get; set; }

        [Required(ErrorMessage = "Debes ingresar el código de verificación")]
        [StringLength(7, MinimumLength = 6, ErrorMessage = "El código debe tener al menos 6 dígitos")]
        [Display(Name = "Código de verificación")]
        public string CodigoVerificacion { get; set; }
    }
}
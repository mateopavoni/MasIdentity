using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class AdminRegistroViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido")]
        [DisplayName("Correo electrónico")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "La contraseña debe tener mínimo 6 caracteres")]
        [DisplayName("Contraseña")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        [DisplayName("Confirmar contraseña")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [DisplayName("Nombre completo")]
        public string Nombre { get; set; }

        [Url(ErrorMessage = "Debe ingresar una URL válida")]
        [DisplayName("Sitio web personal")]
        public string? Url { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [Range(1,999,ErrorMessage = "Ingrese un código de país válido")]
        [DisplayName("Código")]
        public int CodigoPais { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Phone( ErrorMessage = "Ingrese un teléfono país válido")]
        [DisplayName("Número de teléfono")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "El país es obligatorio")]
        [DisplayName("País")]
        public string Pais { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [DisplayName("Ciudad")]
        public string Ciudad { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [DisplayName("Dirección completa")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        [DisplayName("Fecha de Nacimiento")]
        public DateTime FechaDeNacimiento { get; set; }

        [DisplayName("Activo")]
        public bool Estado { get; set; }
        public IEnumerable<string> RolesDisponibles { get; set; }
        [Required]
        public string RolSeleccionado { get; set; }
    }
}
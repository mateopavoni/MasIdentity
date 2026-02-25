using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MásIdentity.Models
{
    public class EditarPerfilViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [DisplayName("Nombre completo")]
        public string Nombre { get; set; }

        [DisplayName("Correo electrónico")]
        public string Email { get; set; }

        [Url(ErrorMessage = "Debe ingresar una URL válida")]
        [DisplayName("Sitio web personal")]
        public string? Url { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [DisplayName("Código")]
        public int CodigoPais { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Phone]
        [DisplayName("Número de teléfono")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "El país es obligatorio")]
        public string Pais { get; set; }

        [Required(ErrorMessage = "La ciudad es obligatoria")]
        public string Ciudad { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [DisplayName("Dirección completa")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [DataType(DataType.Date)]
        [DisplayName("Fecha de Nacimiento")]
        public DateTime FechaDeNacimiento { get; set; }
    }
}
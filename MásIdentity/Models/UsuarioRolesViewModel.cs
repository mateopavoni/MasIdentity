namespace MásIdentity.Models
{
    public class UsuarioRolesViewModel
    {
        public string UsuarioId { get; set; }
        public string Email { get; set; }

        public List<RolSeleccionado> Roles { get; set; } = new List<RolSeleccionado>();
    }
}

namespace MásIdentity.Models
{
    public class AdministrarClaimsUsuarioViewModel
    {
        public string Usuarioid { get; set; }
        public string Email { get; set; }
        public List<ClaimViewModel> ClaimsDisponibles { get; set; } = new List<ClaimViewModel>();
    }
}

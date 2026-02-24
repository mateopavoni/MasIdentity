namespace MásIdentity.Models
{
    public class Administrar2FAViewModel
    {
        public bool Tiene2FAHabilitado { get; set; }
        public bool TieneClaveAuthenticator { get; set; }
        public bool RecordarNavegador { get; set; }
        public string[] CodigosRecuperacion { get; set; } = Array.Empty<string>();
    }
}

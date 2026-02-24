namespace MásIdentity.Models
{
    public class VerificarCodigo2FAViewModel
    {
        public string Codigo { get; set; }
        public string SharedKey { get; set; }
        public string AuthenticatorUri { get; set; }
    }
}

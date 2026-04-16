using UnityEngine.Networking;

public class ForceAcceptAllOscar : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}

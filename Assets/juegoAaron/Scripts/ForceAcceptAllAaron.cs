using UnityEngine.Networking;

public class ForceAcceptAllAaron : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}

using UnityEngine.Networking;

public class ForceAcceptAllJuan : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}

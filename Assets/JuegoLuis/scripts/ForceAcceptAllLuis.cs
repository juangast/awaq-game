using UnityEngine.Networking;

public class ForceAcceptAllLuis : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}

using System.Security.Cryptography;

namespace BonusEngineMS.Application.Utils;

public class SignatureVerifier
{
    public static bool Verify(byte[] hash, string signatureBase64, string publicKey)
    {
        try
        {
            byte[] signatureBytes = Convert.FromBase64String(signatureBase64);

            using (RSA rsa = RSA.Create())
            {
                rsa.ImportFromPem(publicKey);

                return rsa.VerifyHash(
                    hash,
                    signatureBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );
            }
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}

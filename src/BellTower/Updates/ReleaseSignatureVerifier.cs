using System.Security.Cryptography;

namespace BellTower.Updates;

/// <summary>Verifies the detached publisher signature (ECDSA P-256 / SHA-256, DER) over the exact release descriptor bytes.</summary>
public sealed class ReleaseSignatureVerifier(string publicKeyPem)
{
    // One source: docs/release-signing-key.pub.pem is embedded and is also what the release workflow verifies against.
    public static ReleaseSignatureVerifier Official { get; } = new(ReadOfficialKey());

    public bool IsValid(byte[] descriptor, byte[] signature)
    {
        try
        {
            using var key = ECDsa.Create();
            key.ImportFromPem(publicKeyPem);
            return key.VerifyData(descriptor, signature, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
        }
        catch (Exception error) when (error is CryptographicException or ArgumentException)
        { return false; }
    }

    private static string ReadOfficialKey()
    {
        using var stream = typeof(ReleaseSignatureVerifier).Assembly.GetManifestResourceStream("BellTower.Updates.release-signing-key.pub.pem")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

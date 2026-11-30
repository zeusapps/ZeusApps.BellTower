using System.Security.Cryptography;
using System.Text;
using BellTower.Updates;
using Xunit;

namespace BellTower.Tests.Updates;

public sealed class ReleaseSignatureVerifierTests
{
    private static readonly byte[] Descriptor = Encoding.UTF8.GetBytes("{\"contract\":{\"version\":\"9.0.0\"}}");
    private static byte[] Sign(ECDsa key, byte[] data) => key.SignData(data, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);

    [Fact]
    public void ASignatureFromTheConfiguredKeyIsAccepted()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        new ReleaseSignatureVerifier(key.ExportSubjectPublicKeyInfoPem()).Verify(Descriptor, Sign(key, Descriptor));
    }

    [Theory]
    [InlineData("tampered")]
    [InlineData("missing")]
    [InlineData("wrong-key")]
    public void ATamperedMissingOrForeignSignatureIsRejected(string kind)
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        using var other = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var verifier = new ReleaseSignatureVerifier(key.ExportSubjectPublicKeyInfoPem());
        var (data, signature) = kind switch
        {
            "tampered" => (Encoding.UTF8.GetBytes("{\"contract\":{\"version\":\"9.0.1\"}}"), Sign(key, Descriptor)),
            "missing" => (Descriptor, []),
            _ => (Descriptor, Sign(other, Descriptor))
        };
        Assert.Throws<InvalidDataException>(() => verifier.Verify(data, signature));
    }
}

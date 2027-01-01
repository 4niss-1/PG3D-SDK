namespace Org.BouncyCastle.Crypto.Tls;

public sealed class LegacyTlsClient : DefaultTlsClient
{
	private readonly Uri TargetUri; //Field offset: 0x50
	private readonly ICertificateVerifyer verifyer; //Field offset: 0x58
	private readonly IClientCredentialsProvider credProvider; //Field offset: 0x60

	public LegacyTlsClient(Uri targetUri, ICertificateVerifyer verifyer, IClientCredentialsProvider prov, List<string> hostNames) { }

	public override TlsAuthentication GetAuthentication() { }

}

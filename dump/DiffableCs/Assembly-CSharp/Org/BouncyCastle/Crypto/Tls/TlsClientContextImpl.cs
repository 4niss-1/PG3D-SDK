namespace Org.BouncyCastle.Crypto.Tls;

internal class TlsClientContextImpl : AbstractTlsContext, TlsClientContext, TlsContext
{

	public override bool IsServer
	{
		 get { } //Length: 3
	}

	internal TlsClientContextImpl(SecureRandom secureRandom, SecurityParameters securityParameters) { }

	public override bool get_IsServer() { }

}

namespace Org.BouncyCastle.Crypto.Tls;

public abstract class DefaultTlsClient : AbstractTlsClient
{

	public DefaultTlsClient() { }

	public DefaultTlsClient(TlsCipherFactory cipherFactory) { }

	protected virtual TlsKeyExchange CreateDheKeyExchange(int keyExchange) { }

	protected virtual TlsKeyExchange CreateDHKeyExchange(int keyExchange) { }

	protected virtual TlsKeyExchange CreateECDheKeyExchange(int keyExchange) { }

	protected virtual TlsKeyExchange CreateECDHKeyExchange(int keyExchange) { }

	protected virtual TlsKeyExchange CreateRsaKeyExchange() { }

	public override int[] GetCipherSuites() { }

	public override TlsKeyExchange GetKeyExchange() { }

}

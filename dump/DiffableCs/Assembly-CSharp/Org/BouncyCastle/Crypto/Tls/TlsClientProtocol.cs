namespace Org.BouncyCastle.Crypto.Tls;

public class TlsClientProtocol : TlsProtocol
{
	protected TlsClient mTlsClient; //Field offset: 0xA8
	internal TlsClientContextImpl mTlsClientContext; //Field offset: 0xB0
	protected byte[] mSelectedSessionID; //Field offset: 0xB8
	protected TlsKeyExchange mKeyExchange; //Field offset: 0xC0
	protected TlsAuthentication mAuthentication; //Field offset: 0xC8
	protected CertificateStatus mCertificateStatus; //Field offset: 0xD0
	protected CertificateRequest mCertificateRequest; //Field offset: 0xD8

	protected override TlsContext Context
	{
		 get { } //Length: 8
	}

	internal override AbstractTlsContext ContextAdmin
	{
		 get { } //Length: 8
	}

	protected override TlsPeer Peer
	{
		 get { } //Length: 8
	}

	public TlsClientProtocol(Stream stream, SecureRandom secureRandom) { }

	public TlsClientProtocol(Stream input, Stream output, SecureRandom secureRandom) { }

	public TlsClientProtocol(SecureRandom secureRandom) { }

	protected override void CleanupHandshake() { }

	public virtual void Connect(TlsClient tlsClient) { }

	protected override TlsContext get_Context() { }

	internal override AbstractTlsContext get_ContextAdmin() { }

	protected override TlsPeer get_Peer() { }

	protected override void HandleHandshakeMessage(byte type, byte[] data) { }

	protected virtual void HandleSupplementalData(IList serverSupplementalData) { }

	protected virtual void ReceiveNewSessionTicketMessage(MemoryStream buf) { }

	protected virtual void ReceiveServerHelloMessage(MemoryStream buf) { }

	protected virtual void SendCertificateVerifyMessage(DigitallySigned certificateVerify) { }

	protected virtual void SendClientHelloMessage() { }

	protected virtual void SendClientKeyExchangeMessage() { }

}

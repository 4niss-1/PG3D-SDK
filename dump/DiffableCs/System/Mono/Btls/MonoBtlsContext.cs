namespace Mono.Btls;

internal class MonoBtlsContext : MobileTlsContext, IMonoBtlsBioMono
{
	private X509Certificate2 remoteCertificate; //Field offset: 0x58
	private X509Certificate clientCertificate; //Field offset: 0x60
	private X509CertificateImplBtls nativeServerCertificate; //Field offset: 0x68
	private X509CertificateImplBtls nativeClientCertificate; //Field offset: 0x70
	private MonoBtlsSslCtx ctx; //Field offset: 0x78
	private MonoBtlsSsl ssl; //Field offset: 0x80
	private MonoBtlsBio bio; //Field offset: 0x88
	private MonoBtlsBio errbio; //Field offset: 0x90
	private MonoTlsConnectionInfo connectionInfo; //Field offset: 0x98
	private bool certificateValidated; //Field offset: 0xA0
	private bool isAuthenticated; //Field offset: 0xA1
	private bool connected; //Field offset: 0xA2

	public override bool IsAuthenticated
	{
		 get { } //Length: 8
	}

	internal override X509Certificate LocalClientCertificate
	{
		 get { } //Length: 5
	}

	public override X509Certificate2 RemoteCertificate
	{
		 get { } //Length: 5
	}

	public MonoBtlsContext(MobileAuthenticatedStream parent, MonoSslAuthenticationOptions options) { }

	protected override void Dispose(bool disposing) { }

	private void Dispose(ref T disposable) { }

	private MonoBtlsSslError DoProcessHandshake() { }

	public override void FinishHandshake() { }

	public override void Flush() { }

	public override bool get_IsAuthenticated() { }

	internal override X509Certificate get_LocalClientCertificate() { }

	public override X509Certificate2 get_RemoteCertificate() { }

	private static Exception GetException(MonoBtlsSslError status) { }

	private void GetPeerCertificate() { }

	private static X509CertificateImplBtls GetPrivateCertificate(X509Certificate certificate) { }

	private static TlsProtocols GetProtocol(TlsProtocolCode protocol) { }

	private void InitializeConnection() { }

	private void InitializeSession() { }

	private void Mono.Btls.IMonoBtlsBioMono.Close() { }

	private void Mono.Btls.IMonoBtlsBioMono.Flush() { }

	private int Mono.Btls.IMonoBtlsBioMono.Read(byte[] buffer, int offset, int size, out bool wantMore) { }

	private bool Mono.Btls.IMonoBtlsBioMono.Write(byte[] buffer, int offset, int size) { }

	public override bool PendingRenegotiation() { }

	public override bool ProcessHandshake() { }

	public override ValueTuple<int, bool> Read(byte[] buffer, int offset, int size) { }

	public override void Renegotiate() { }

	private int SelectCallback(string[] acceptableIssuers) { }

	private int ServerNameCallback() { }

	private void SetPrivateCertificate(X509CertificateImplBtls privateCert) { }

	public override void Shutdown() { }

	public override void StartHandshake() { }

	private int VerifyCallback(MonoBtlsX509StoreCtx storeCtx) { }

	public override ValueTuple<int, bool> Write(byte[] buffer, int offset, int size) { }

}

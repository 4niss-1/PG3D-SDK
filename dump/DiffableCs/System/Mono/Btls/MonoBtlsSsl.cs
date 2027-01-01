namespace Mono.Btls;

internal class MonoBtlsSsl : MonoBtlsObject
{
	internal class BoringSslHandle : MonoBtlsHandle
	{

		public BoringSslHandle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate PrintErrorsCallbackFunc
	{

		public PrintErrorsCallbackFunc(object object, nint method) { }

		public virtual int Invoke(nint str, nint len, nint ctx) { }

	}

	private MonoBtlsBio bio; //Field offset: 0x20
	private PrintErrorsCallbackFunc printErrorsFunc; //Field offset: 0x28
	private nint printErrorsFuncPtr; //Field offset: 0x30

	internal BoringSslHandle Handle
	{
		 get { } //Length: 113
	}

	public MonoBtlsSsl(MonoBtlsSslCtx ctx) { }

	public MonoBtlsSslError Accept() { }

	public void AddIntermediateCertificate(MonoBtlsX509 x509) { }

	protected override void Close() { }

	public MonoBtlsSslError Connect() { }

	private static BoringSslHandle Create_internal(MonoBtlsSslCtx ctx) { }

	internal BoringSslHandle get_Handle() { }

	public int GetCipher() { }

	private MonoBtlsSslError GetError(int ret_code) { }

	public string GetErrors() { }

	public MonoBtlsX509 GetPeerCertificate() { }

	public string GetServerName() { }

	public int GetVersion() { }

	public MonoBtlsSslError Handshake() { }

	private static int mono_btls_ssl_accept(nint handle) { }

	private static int mono_btls_ssl_add_chain_certificate(nint handle, nint x509) { }

	private static void mono_btls_ssl_close(nint handle) { }

	private static int mono_btls_ssl_connect(nint handle) { }

	private static void mono_btls_ssl_destroy(nint handle) { }

	private static int mono_btls_ssl_get_cipher(nint handle) { }

	private static int mono_btls_ssl_get_error(nint handle, int ret_code) { }

	private static nint mono_btls_ssl_get_peer_certificate(nint handle) { }

	private static nint mono_btls_ssl_get_server_name(nint handle) { }

	private static int mono_btls_ssl_get_version(nint handle) { }

	private static int mono_btls_ssl_handshake(nint handle) { }

	private static nint mono_btls_ssl_new(nint handle) { }

	private static void mono_btls_ssl_print_errors_cb(nint func, nint ctx) { }

	private static int mono_btls_ssl_read(nint handle, nint data, int len) { }

	private static int mono_btls_ssl_renegotiate_pending(nint handle) { }

	private static void mono_btls_ssl_set_bio(nint handle, nint bio) { }

	private static void mono_btls_ssl_set_quiet_shutdown(nint handle, int mode) { }

	private static void mono_btls_ssl_set_renegotiate_mode(nint handle, int mode) { }

	private static int mono_btls_ssl_set_server_name(nint handle, nint name) { }

	private static int mono_btls_ssl_shutdown(nint handle) { }

	private static int mono_btls_ssl_use_certificate(nint handle, nint x509) { }

	private static int mono_btls_ssl_use_private_key(nint handle, nint key) { }

	private static int mono_btls_ssl_write(nint handle, nint data, int len) { }

	public void PrintErrors() { }

	[MonoPInvokeCallback(typeof(PrintErrorsCallbackFunc))]
	private static int PrintErrorsCallback(nint str, nint len, nint ctx) { }

	public MonoBtlsSslError Read(nint data, ref int dataSize) { }

	public bool RenegotiatePending() { }

	public void SetBio(MonoBtlsBio bio) { }

	public void SetCertificate(MonoBtlsX509 x509) { }

	public void SetPrivateKey(MonoBtlsKey key) { }

	public void SetQuietShutdown() { }

	public void SetRenegotiateMode(MonoBtlsSslRenegotiateMode mode) { }

	public void SetServerName(string name) { }

	public void Shutdown() { }

	private Exception ThrowError(string callerName = null) { }

	public MonoBtlsSslError Write(nint data, ref int dataSize) { }

}

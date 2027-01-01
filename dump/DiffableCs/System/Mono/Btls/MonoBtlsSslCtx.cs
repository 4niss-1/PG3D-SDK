namespace Mono.Btls;

internal class MonoBtlsSslCtx : MonoBtlsObject
{
	internal class BoringSslCtxHandle : MonoBtlsHandle
	{

		public BoringSslCtxHandle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate NativeSelectFunc
	{

		public NativeSelectFunc(object object, nint method) { }

		public virtual int Invoke(nint instance, int count, nint sizes, nint data) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate NativeServerNameFunc
	{

		public NativeServerNameFunc(object object, nint method) { }

		public virtual int Invoke(nint instance) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate NativeVerifyFunc
	{

		public NativeVerifyFunc(object object, nint method) { }

		public virtual int Invoke(nint instance, int preverify_ok, nint ctx) { }

	}

	private NativeVerifyFunc verifyFunc; //Field offset: 0x20
	private NativeSelectFunc selectFunc; //Field offset: 0x28
	private NativeServerNameFunc serverNameFunc; //Field offset: 0x30
	private nint verifyFuncPtr; //Field offset: 0x38
	private nint selectFuncPtr; //Field offset: 0x40
	private nint serverNameFuncPtr; //Field offset: 0x48
	private MonoBtlsVerifyCallback verifyCallback; //Field offset: 0x50
	private MonoBtlsSelectCallback selectCallback; //Field offset: 0x58
	private MonoBtlsServerNameCallback serverNameCallback; //Field offset: 0x60
	private MonoBtlsX509Store store; //Field offset: 0x68
	private GCHandle instance; //Field offset: 0x70
	private nint instancePtr; //Field offset: 0x78

	public MonoBtlsX509Store CertificateStore
	{
		 get { } //Length: 5
	}

	internal BoringSslCtxHandle Handle
	{
		 get { } //Length: 113
	}

	internal MonoBtlsSslCtx(BoringSslCtxHandle handle) { }

	public MonoBtlsSslCtx() { }

	protected override void Close() { }

	private static string[] CopyIssuers(int count, nint sizesPtr, nint dataPtr) { }

	public MonoBtlsX509Store get_CertificateStore() { }

	internal BoringSslCtxHandle get_Handle() { }

	private static int mono_btls_ssl_ctx_free(nint handle) { }

	private static void mono_btls_ssl_ctx_initialize(nint handle, nint instance) { }

	private static nint mono_btls_ssl_ctx_new() { }

	private static void mono_btls_ssl_ctx_set_cert_select_callback(nint handle, nint func) { }

	private static void mono_btls_ssl_ctx_set_cert_verify_callback(nint handle, nint func, int cert_required) { }

	private static int mono_btls_ssl_ctx_set_ciphers(nint handle, int count, nint data, int allow_unsupported) { }

	private static int mono_btls_ssl_ctx_set_client_ca_list(nint handle, int count, nint sizes, nint data) { }

	private static void mono_btls_ssl_ctx_set_max_version(nint handle, int version) { }

	private static void mono_btls_ssl_ctx_set_min_version(nint handle, int version) { }

	private static void mono_btls_ssl_ctx_set_server_name_callback(nint handle, nint func) { }

	private static int mono_btls_ssl_ctx_set_verify_param(nint handle, nint param) { }

	[MonoPInvokeCallback(typeof(NativeSelectFunc))]
	private static int NativeSelectCallback(nint instance, int count, nint sizes, nint data) { }

	[MonoPInvokeCallback(typeof(NativeServerNameFunc))]
	private static int NativeServerNameCallback(nint instance) { }

	[MonoPInvokeCallback(typeof(NativeVerifyFunc))]
	private static int NativeVerifyCallback(nint instance, int preverify_ok, nint store_ctx) { }

	public void SetCiphers(short[] ciphers, bool allow_unsupported) { }

	public void SetClientCertificateIssuers(string[] acceptableIssuers) { }

	public void SetMaxVersion(int version) { }

	public void SetMinVersion(int version) { }

	public void SetSelectCallback(MonoBtlsSelectCallback callback) { }

	public void SetServerNameCallback(MonoBtlsServerNameCallback callback) { }

	public void SetVerifyCallback(MonoBtlsVerifyCallback callback, bool client_cert_required) { }

	public void SetVerifyParam(MonoBtlsX509VerifyParam param) { }

	private int VerifyCallback(bool preverify_ok, MonoBtlsX509StoreCtx ctx) { }

}

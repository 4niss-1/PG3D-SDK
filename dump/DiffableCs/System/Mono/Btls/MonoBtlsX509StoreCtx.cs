namespace Mono.Btls;

internal class MonoBtlsX509StoreCtx : MonoBtlsObject
{
	internal class BoringX509StoreCtxHandle : MonoBtlsHandle
	{
		private bool dontFree; //Field offset: 0x20

		internal BoringX509StoreCtxHandle(nint handle, bool ownsHandle = true) { }

		protected override bool ReleaseHandle() { }

	}

	private Nullable<int> verifyResult; //Field offset: 0x20

	internal BoringX509StoreCtxHandle Handle
	{
		 get { } //Length: 113
	}

	public int VerifyResult
	{
		 get { } //Length: 132
	}

	internal MonoBtlsX509StoreCtx() { }

	internal MonoBtlsX509StoreCtx(BoringX509StoreCtxHandle ptr, Nullable<int> verifyResult) { }

	internal MonoBtlsX509StoreCtx(int preverify_ok, nint store_ctx) { }

	public MonoBtlsX509StoreCtx Copy() { }

	private static BoringX509StoreCtxHandle Create_internal(nint store_ctx) { }

	internal BoringX509StoreCtxHandle get_Handle() { }

	public int get_VerifyResult() { }

	public MonoBtlsX509Chain GetChain() { }

	public MonoBtlsX509Error GetError() { }

	public MonoBtlsX509Chain GetUntrusted() { }

	public void Initialize(MonoBtlsX509Store store, MonoBtlsX509Chain chain) { }

	private static void mono_btls_x509_store_ctx_free(nint handle) { }

	private static nint mono_btls_x509_store_ctx_from_ptr(nint ctx) { }

	private static nint mono_btls_x509_store_ctx_get_chain(nint handle) { }

	private static MonoBtlsX509Error mono_btls_x509_store_ctx_get_error(nint handle, out nint error_string) { }

	private static nint mono_btls_x509_store_ctx_get_untrusted(nint handle) { }

	private static int mono_btls_x509_store_ctx_init(nint handle, nint store, nint chain) { }

	private static nint mono_btls_x509_store_ctx_new() { }

	private static int mono_btls_x509_store_ctx_set_param(nint handle, nint param) { }

	private static nint mono_btls_x509_store_ctx_up_ref(nint handle) { }

	private static int mono_btls_x509_store_ctx_verify_cert(nint handle) { }

	public void SetVerifyParam(MonoBtlsX509VerifyParam param) { }

	public int Verify() { }

}

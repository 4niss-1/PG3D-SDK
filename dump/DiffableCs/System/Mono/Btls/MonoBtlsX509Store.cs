namespace Mono.Btls;

internal class MonoBtlsX509Store : MonoBtlsObject
{
	internal class BoringX509StoreHandle : MonoBtlsHandle
	{

		public BoringX509StoreHandle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}

	private Dictionary<nint, MonoBtlsX509Lookup> lookupHash; //Field offset: 0x20

	internal BoringX509StoreHandle Handle
	{
		 get { } //Length: 113
	}

	internal MonoBtlsX509Store() { }

	internal MonoBtlsX509Store(BoringSslCtxHandle ctx) { }

	public void AddCertificate(MonoBtlsX509 x509) { }

	public void AddCollection(X509CertificateCollection collection, MonoBtlsX509TrustKind trust) { }

	public void AddDirectoryLookup(string dir, MonoBtlsX509FileType type) { }

	public MonoBtlsX509Lookup AddLookup(MonoBtlsX509LookupType type) { }

	protected override void Close() { }

	private static BoringX509StoreHandle Create_internal() { }

	private static BoringX509StoreHandle Create_internal(BoringSslCtxHandle ctx) { }

	internal BoringX509StoreHandle get_Handle() { }

	private static int mono_btls_x509_store_add_cert(nint handle, nint x509) { }

	private static void mono_btls_x509_store_free(nint handle) { }

	private static nint mono_btls_x509_store_from_ssl_ctx(nint handle) { }

	private static nint mono_btls_x509_store_new() { }

}

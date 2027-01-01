namespace Mono.Btls;

internal class MonoBtlsX509 : MonoBtlsObject
{
	internal class BoringX509Handle : MonoBtlsHandle
	{

		public BoringX509Handle(nint handle) { }

		protected override bool ReleaseHandle() { }

		public nint StealHandle() { }

	}


	internal BoringX509Handle Handle
	{
		 get { } //Length: 113
	}

	internal MonoBtlsX509(BoringX509Handle handle) { }

	public void AddExplicitTrust(MonoBtlsX509TrustKind kind) { }

	public static int Compare(MonoBtlsX509 a, MonoBtlsX509 b) { }

	internal MonoBtlsX509 Copy() { }

	internal BoringX509Handle get_Handle() { }

	public byte[] GetRawData(MonoBtlsX509Format format) { }

	public MonoBtlsX509Name GetSubjectName() { }

	public long GetSubjectNameHash() { }

	public static MonoBtlsX509 LoadFromData(byte[] buffer, MonoBtlsX509Format format) { }

	private static int mono_btls_x509_add_explicit_trust(nint handle, MonoBtlsX509TrustKind kind) { }

	private static int mono_btls_x509_cmp(nint a, nint b) { }

	private static void mono_btls_x509_free(nint handle) { }

	private static nint mono_btls_x509_from_data(nint data, int len, MonoBtlsX509Format format) { }

	private static int mono_btls_x509_get_raw_data(nint handle, nint bio, MonoBtlsX509Format format) { }

	private static nint mono_btls_x509_get_subject_name(nint handle) { }

	private static nint mono_btls_x509_up_ref(nint handle) { }

}

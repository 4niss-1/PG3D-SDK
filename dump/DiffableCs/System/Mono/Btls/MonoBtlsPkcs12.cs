namespace Mono.Btls;

internal class MonoBtlsPkcs12 : MonoBtlsObject
{
	internal class BoringPkcs12Handle : MonoBtlsHandle
	{

		public BoringPkcs12Handle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}

	private MonoBtlsKey privateKey; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 145
	}

	internal BoringPkcs12Handle Handle
	{
		 get { } //Length: 117
	}

	public bool HasPrivateKey
	{
		 get { } //Length: 154
	}

	internal MonoBtlsPkcs12() { }

	public int get_Count() { }

	internal BoringPkcs12Handle get_Handle() { }

	public bool get_HasPrivateKey() { }

	public MonoBtlsX509 GetCertificate(int index) { }

	public MonoBtlsKey GetPrivateKey() { }

	public void Import(byte[] buffer, SafePasswordHandle password) { }

	private static void mono_btls_pkcs12_free(nint handle) { }

	private static nint mono_btls_pkcs12_get_cert(nint Handle, int index) { }

	private static int mono_btls_pkcs12_get_count(nint handle) { }

	private static nint mono_btls_pkcs12_get_private_key(nint pkcs12) { }

	private static int mono_btls_pkcs12_has_private_key(nint pkcs12) { }

	private static int mono_btls_pkcs12_import(nint chain, void* data, int len, SafePasswordHandle password) { }

	private static nint mono_btls_pkcs12_new() { }

}

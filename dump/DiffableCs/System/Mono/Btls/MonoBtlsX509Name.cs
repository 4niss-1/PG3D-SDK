namespace Mono.Btls;

internal class MonoBtlsX509Name : MonoBtlsObject
{
	internal class BoringX509NameHandle : MonoBtlsHandle
	{
		private bool dontFree; //Field offset: 0x20

		internal BoringX509NameHandle(nint handle, bool ownsHandle) { }

		protected override bool ReleaseHandle() { }

	}


	internal BoringX509NameHandle Handle
	{
		 get { } //Length: 113
	}

	internal MonoBtlsX509Name(BoringX509NameHandle handle) { }

	public static MonoBtlsX509Name CreateFromData(byte[] data, bool use_canon_enc) { }

	internal BoringX509NameHandle get_Handle() { }

	public int GetEntryCount() { }

	public string GetEntryOid(int index) { }

	public byte[] GetEntryOidData(int index) { }

	public MonoBtlsX509NameEntryType GetEntryType(int index) { }

	public string GetEntryValue(int index, out int tag) { }

	public long GetHash() { }

	private static void mono_btls_x509_name_free(nint handle) { }

	private static nint mono_btls_x509_name_from_data(void* data, int len, int use_canon_enc) { }

	private static int mono_btls_x509_name_get_entry_count(nint handle) { }

	private static int mono_btls_x509_name_get_entry_oid(nint name, int index, nint buffer, int size) { }

	private static int mono_btls_x509_name_get_entry_oid_data(nint name, int index, out nint data) { }

	private static MonoBtlsX509NameEntryType mono_btls_x509_name_get_entry_type(nint name, int index) { }

	private static int mono_btls_x509_name_get_entry_value(nint name, int index, out int tag, out nint str) { }

	private static long mono_btls_x509_name_hash(nint handle) { }

}

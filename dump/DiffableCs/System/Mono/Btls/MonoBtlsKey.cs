namespace Mono.Btls;

internal class MonoBtlsKey : MonoBtlsObject
{
	internal class BoringKeyHandle : MonoBtlsHandle
	{

		internal BoringKeyHandle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}


	internal BoringKeyHandle Handle
	{
		 get { } //Length: 117
	}

	internal MonoBtlsKey(BoringKeyHandle handle) { }

	public MonoBtlsKey Copy() { }

	public static MonoBtlsKey CreateFromRSAPrivateKey(RSA privateKey) { }

	internal BoringKeyHandle get_Handle() { }

	public byte[] GetBytes(bool include_private_bits) { }

	private static int mono_btls_key_assign_rsa_private_key(nint handle, byte[] der, int der_length) { }

	private static void mono_btls_key_free(nint handle) { }

	private static int mono_btls_key_get_bytes(nint handle, out nint data, out int size, int include_private_bits) { }

	private static nint mono_btls_key_new() { }

	private static nint mono_btls_key_up_ref(nint handle) { }

}

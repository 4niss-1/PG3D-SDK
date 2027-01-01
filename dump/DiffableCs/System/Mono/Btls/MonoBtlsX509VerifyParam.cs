namespace Mono.Btls;

internal class MonoBtlsX509VerifyParam : MonoBtlsObject
{
	internal class BoringX509VerifyParamHandle : MonoBtlsHandle
	{

		public BoringX509VerifyParamHandle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}


	public bool CanModify
	{
		 get { } //Length: 154
	}

	internal BoringX509VerifyParamHandle Handle
	{
		 get { } //Length: 113
	}

	internal MonoBtlsX509VerifyParam(BoringX509VerifyParamHandle handle) { }

	public MonoBtlsX509VerifyParam Copy() { }

	public bool get_CanModify() { }

	internal BoringX509VerifyParamHandle get_Handle() { }

	public static MonoBtlsX509VerifyParam GetSslClient() { }

	public static MonoBtlsX509VerifyParam GetSslServer() { }

	public static MonoBtlsX509VerifyParam Lookup(string name, bool fail = false) { }

	private static int mono_btls_x509_verify_param_can_modify(nint param) { }

	private static nint mono_btls_x509_verify_param_copy(nint handle) { }

	private static void mono_btls_x509_verify_param_free(nint handle) { }

	private static nint mono_btls_x509_verify_param_lookup(nint name) { }

	private static int mono_btls_x509_verify_param_set_host(nint handle, nint name, int namelen) { }

	private static int mono_btls_x509_verify_param_set_time(nint handle, long time) { }

	public void SetHost(string name) { }

	public void SetTime(DateTime time) { }

	private void WantToModify() { }

}

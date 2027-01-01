namespace Mono.Btls;

internal class MonoBtlsBio : MonoBtlsObject
{
	protected internal class BoringBioHandle : MonoBtlsHandle
	{

		public BoringBioHandle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}


	protected internal BoringBioHandle Handle
	{
		 get { } //Length: 117
	}

	internal MonoBtlsBio(BoringBioHandle handle) { }

	protected internal BoringBioHandle get_Handle() { }

	private static void mono_btls_bio_free(nint handle) { }

}

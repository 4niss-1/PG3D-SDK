namespace Mono.Btls;

internal class MonoBtlsBioMemory : MonoBtlsBio
{

	public MonoBtlsBioMemory() { }

	public byte[] GetData() { }

	private static int mono_btls_bio_mem_get_data(nint handle, out nint data) { }

	private static nint mono_btls_bio_mem_new() { }

}

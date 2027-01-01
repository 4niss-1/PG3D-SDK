namespace UnityEngine;

[NativeHeader("Runtime/Scripting/TextAsset.h")]
public class TextAsset : Object
{
	internal enum CreateOptions
	{
		None = 0,
		CreateNativeObject = 1,
	}

	private static class EncodingUtility
	{
		internal static readonly KeyValuePair<byte[], Encoding>[] encodingLookup; //Field offset: 0x0
		internal static readonly Encoding targetEncoding; //Field offset: 0x8

		private static EncodingUtility() { }

	}


	public byte[] bytes
	{
		 get { } //Length: 119
	}

	public string text
	{
		 get { } //Length: 169
	}

	public TextAsset() { }

	internal TextAsset(CreateOptions options, string text) { }

	internal static string DecodeString(byte[] bytes) { }

	public byte[] get_bytes() { }

	private static byte[] get_bytes_Injected(nint _unity_self) { }

	public string get_text() { }

	public NativeArray<T> GetData() { }

	private nint GetDataPtr() { }

	private static nint GetDataPtr_Injected(nint _unity_self) { }

	private long GetDataSize() { }

	private static long GetDataSize_Injected(nint _unity_self) { }

	private static void Internal_CreateInstance(TextAsset self, string text) { }

	private static void Internal_CreateInstance_Injected(TextAsset self, ref ManagedSpanWrapper text) { }

	public override string ToString() { }

}

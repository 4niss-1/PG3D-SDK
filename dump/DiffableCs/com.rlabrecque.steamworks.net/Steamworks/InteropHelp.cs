namespace Steamworks;

public class InteropHelp
{
	public class SteamParamStringArray
	{
		private nint[] m_Strings; //Field offset: 0x10
		private nint m_ptrStrings; //Field offset: 0x18
		private nint m_pSteamParamStringArray; //Field offset: 0x20

		public SteamParamStringArray(IList<string> strings) { }

		protected override void Finalize() { }

		public static nint op_Implicit(SteamParamStringArray that) { }

	}

	public class UTF8StringHandle : SafeHandleZeroOrMinusOneIsInvalid
	{

		public UTF8StringHandle(string str) { }

		protected override bool ReleaseHandle() { }

	}


	public InteropHelp() { }

	public static string ByteArrayToStringUTF8(byte[] buffer) { }

	public static string PtrToStringUTF8(nint nativeUtf8) { }

	public static void StringToByteArrayUTF8(string str, byte[] outArrayBuffer, int outArrayBufferSize) { }

	public static void TestIfAvailableClient() { }

	public static void TestIfAvailableGameServer() { }

	public static void TestIfPlatformSupported() { }

}

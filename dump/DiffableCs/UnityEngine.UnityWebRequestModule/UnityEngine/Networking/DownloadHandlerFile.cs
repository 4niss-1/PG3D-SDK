namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerVFS.h")]
public sealed class DownloadHandlerFile : DownloadHandler
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(DownloadHandlerFile handler) { }

	}


	public bool removeFileOnAbort
	{
		 set { } //Length: 91
	}

	public DownloadHandlerFile(string path) { }

	public DownloadHandlerFile(string path, bool append) { }

	[NativeThrows]
	private static nint Create(DownloadHandlerFile obj, string path, bool append) { }

	private static nint Create_Injected(DownloadHandlerFile obj, ref ManagedSpanWrapper path, bool append) { }

	protected override byte[] GetData() { }

	protected override NativeArray<byte> GetNativeData() { }

	protected override string GetText() { }

	private void InternalCreateVFS(string path, bool append) { }

	public void set_removeFileOnAbort(bool value) { }

	private static void set_removeFileOnAbort_Injected(nint _unity_self, bool value) { }

}

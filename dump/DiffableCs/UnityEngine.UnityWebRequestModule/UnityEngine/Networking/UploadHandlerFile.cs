namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandlerFile.h")]
public sealed class UploadHandlerFile : UploadHandler
{

	public UploadHandlerFile(string filePath) { }

	[NativeThrows]
	private static nint Create(UploadHandlerFile self, string filePath) { }

	private static nint Create_Injected(UploadHandlerFile self, ref ManagedSpanWrapper filePath) { }

}

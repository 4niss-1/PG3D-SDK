namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequestTexture/Public/DownloadHandlerTexture.h")]
public sealed class DownloadHandlerTexture : DownloadHandler
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(DownloadHandlerTexture handler) { }

	}

	private NativeArray<byte> m_NativeData; //Field offset: 0x18

	public Texture2D texture
	{
		 get { } //Length: 297
	}

	public DownloadHandlerTexture(bool readable) { }

	private static nint Create(DownloadHandlerTexture obj, DownloadedTextureParams parameters) { }

	private static nint Create_Injected(DownloadHandlerTexture obj, in DownloadedTextureParams parameters) { }

	public override void Dispose() { }

	public Texture2D get_texture() { }

	public static Texture2D GetContent(UnityWebRequest www) { }

	protected override NativeArray<byte> GetNativeData() { }

	private void InternalCreateTexture(DownloadedTextureParams parameters) { }

	[NativeThrows]
	private Texture2D InternalGetTextureNative() { }

	private static nint InternalGetTextureNative_Injected(nint _unity_self) { }

}

namespace UnityEngine.Windows.WebCam;

[MovedFrom("UnityEngine.XR.WSA.WebCam")]
[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
[NativeHeader("PlatformDependent/Win/Webcam/PhotoCaptureFrame.h")]
public sealed class PhotoCaptureFrame : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(PhotoCaptureFrame photoCaptureFrame) { }

	}

	private nint m_NativePtr; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <dataLength>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <hasLocationData>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private CapturePixelFormat <pixelFormat>k__BackingField; //Field offset: 0x20

	public int dataLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private bool hasLocationData
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private CapturePixelFormat pixelFormat
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal PhotoCaptureFrame(nint nativePtr) { }

	private void Cleanup() { }

	public void Dispose() { }

	[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
	[NativeName("Dispose")]
	[ThreadAndSerializationSafe]
	private void Dispose_Internal() { }

	private static void Dispose_Internal_Injected(nint _unity_self) { }

	protected override void Finalize() { }

	[CompilerGenerated]
	public int get_dataLength() { }

	[ThreadAndSerializationSafe]
	private CapturePixelFormat GetCapturePixelFormat() { }

	private static CapturePixelFormat GetCapturePixelFormat_Injected(nint _unity_self) { }

	[ThreadAndSerializationSafe]
	private int GetDataLength() { }

	private static int GetDataLength_Injected(nint _unity_self) { }

	[ThreadAndSerializationSafe]
	private bool GetHasLocationData() { }

	private static bool GetHasLocationData_Injected(nint _unity_self) { }

	[CompilerGenerated]
	private void set_dataLength(int value) { }

	[CompilerGenerated]
	private void set_hasLocationData(bool value) { }

	[CompilerGenerated]
	private void set_pixelFormat(CapturePixelFormat value) { }

}

namespace UnityEngine.Windows.WebCam;

[MovedFrom("UnityEngine.XR.WSA.WebCam")]
[NativeHeader("PlatformDependent/Win/Webcam/VideoCaptureBindings.h")]
[StaticAccessor("VideoCaptureBindings", StaticAccessorType::DoubleColon (2))]
public class VideoCapture : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(VideoCapture videoCapture) { }

	}

	public enum CaptureResultType
	{
		Success = 0,
		UnknownError = 1,
	}

	public delegate OnStartedRecordingVideoCallback
	{

		public OnStartedRecordingVideoCallback(object object, nint method) { }

		public virtual void Invoke(VideoCaptureResult result) { }

	}

	public delegate OnStoppedRecordingVideoCallback
	{

		public OnStoppedRecordingVideoCallback(object object, nint method) { }

		public virtual void Invoke(VideoCaptureResult result) { }

	}

	public delegate OnVideoCaptureResourceCreatedCallback
	{

		public OnVideoCaptureResourceCreatedCallback(object object, nint method) { }

		public virtual void Invoke(VideoCapture captureObject) { }

	}

	public delegate OnVideoModeStartedCallback
	{

		public OnVideoModeStartedCallback(object object, nint method) { }

		public virtual void Invoke(VideoCaptureResult result) { }

	}

	public delegate OnVideoModeStoppedCallback
	{

		public OnVideoModeStoppedCallback(object object, nint method) { }

		public virtual void Invoke(VideoCaptureResult result) { }

	}

	public struct VideoCaptureResult
	{
		public CaptureResultType resultType; //Field offset: 0x0
		public long hResult; //Field offset: 0x8

	}

	private static readonly long HR_SUCCESS; //Field offset: 0x0
	internal nint m_NativePtr; //Field offset: 0x10

	private VideoCapture(nint nativeCaptureObject) { }

	public void Dispose() { }

	[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
	[NativeMethod("VideoCaptureBindings::Dispose", HasExplicitThis = True)]
	private void Dispose_Internal() { }

	private static void Dispose_Internal_Injected(nint _unity_self) { }

	[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
	[NativeMethod("VideoCaptureBindings::DisposeThreaded", HasExplicitThis = True)]
	[ThreadAndSerializationSafe]
	private void DisposeThreaded_Internal() { }

	private static void DisposeThreaded_Internal_Injected(nint _unity_self) { }

	protected override void Finalize() { }

	[RequiredByNativeCode]
	private static void InvokeOnCreatedVideoCaptureResourceDelegate(OnVideoCaptureResourceCreatedCallback callback, nint nativePtr) { }

	[RequiredByNativeCode]
	private static void InvokeOnStartedRecordingVideoToDiskDelegate(OnStartedRecordingVideoCallback callback, long hResult) { }

	[RequiredByNativeCode]
	private static void InvokeOnStoppedRecordingVideoToDiskDelegate(OnStoppedRecordingVideoCallback callback, long hResult) { }

	[RequiredByNativeCode]
	private static void InvokeOnVideoModeStartedDelegate(OnVideoModeStartedCallback callback, long hResult) { }

	[RequiredByNativeCode]
	private static void InvokeOnVideoModeStoppedDelegate(OnVideoModeStoppedCallback callback, long hResult) { }

	private static VideoCaptureResult MakeCaptureResult(long hResult) { }

}

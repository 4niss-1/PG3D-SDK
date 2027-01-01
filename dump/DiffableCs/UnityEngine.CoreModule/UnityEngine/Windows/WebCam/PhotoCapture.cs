namespace UnityEngine.Windows.WebCam;

[MovedFrom("UnityEngine.XR.WSA.WebCam")]
[NativeHeader("PlatformDependent/Win/Webcam/PhotoCapture.h")]
[StaticAccessor("PhotoCapture", StaticAccessorType::DoubleColon (2))]
public class PhotoCapture : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(PhotoCapture photoCapture) { }

	}

	public enum CaptureResultType
	{
		Success = 0,
		UnknownError = 1,
	}

	public delegate OnCapturedToDiskCallback
	{

		public OnCapturedToDiskCallback(object object, nint method) { }

		public virtual void Invoke(PhotoCaptureResult result) { }

	}

	public delegate OnCapturedToMemoryCallback
	{

		public OnCapturedToMemoryCallback(object object, nint method) { }

		public virtual void Invoke(PhotoCaptureResult result, PhotoCaptureFrame photoCaptureFrame) { }

	}

	public delegate OnCaptureResourceCreatedCallback
	{

		public OnCaptureResourceCreatedCallback(object object, nint method) { }

		public virtual void Invoke(PhotoCapture captureObject) { }

	}

	public delegate OnPhotoModeStartedCallback
	{

		public OnPhotoModeStartedCallback(object object, nint method) { }

		public virtual void Invoke(PhotoCaptureResult result) { }

	}

	public delegate OnPhotoModeStoppedCallback
	{

		public OnPhotoModeStoppedCallback(object object, nint method) { }

		public virtual void Invoke(PhotoCaptureResult result) { }

	}

	public struct PhotoCaptureResult
	{
		public CaptureResultType resultType; //Field offset: 0x0
		public long hResult; //Field offset: 0x8

	}

	private static readonly long HR_SUCCESS; //Field offset: 0x0
	internal nint m_NativePtr; //Field offset: 0x10

	private PhotoCapture(nint nativeCaptureObject) { }

	public void Dispose() { }

	[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
	[NativeName("Dispose")]
	private void Dispose_Internal() { }

	private static void Dispose_Internal_Injected(nint _unity_self) { }

	[NativeConditional("(PLATFORM_WIN || PLATFORM_WINRT) && !PLATFORM_XBOXONE")]
	[NativeName("DisposeThreaded")]
	[ThreadAndSerializationSafe]
	private void DisposeThreaded_Internal() { }

	private static void DisposeThreaded_Internal_Injected(nint _unity_self) { }

	protected override void Finalize() { }

	[RequiredByNativeCode]
	private static void InvokeOnCapturedPhotoToDiskDelegate(OnCapturedToDiskCallback callback, long hResult) { }

	[RequiredByNativeCode]
	private static void InvokeOnCapturedPhotoToMemoryDelegate(OnCapturedToMemoryCallback callback, long hResult, nint photoCaptureFramePtr) { }

	[RequiredByNativeCode]
	private static void InvokeOnCreatedResourceDelegate(OnCaptureResourceCreatedCallback callback, nint nativePtr) { }

	[RequiredByNativeCode]
	private static void InvokeOnPhotoModeStartedDelegate(OnPhotoModeStartedCallback callback, long hResult) { }

	[RequiredByNativeCode]
	private static void InvokeOnPhotoModeStoppedDelegate(OnPhotoModeStoppedCallback callback, long hResult) { }

	private static PhotoCaptureResult MakeCaptureResult(long hResult) { }

}

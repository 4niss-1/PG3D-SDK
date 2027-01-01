namespace UnityEngine;

[NativeHeader("Runtime/Graphics/DisplayManager.h")]
[UsedByNativeCode]
public class Display
{
	public delegate DisplaysUpdatedDelegate
	{

		public DisplaysUpdatedDelegate(object object, nint method) { }

		public virtual void Invoke() { }

	}

	public static Display[] displays; //Field offset: 0x0
	private static Display _mainDisplay; //Field offset: 0x8
	private static int m_ActiveEditorGameViewTarget; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static DisplaysUpdatedDelegate onDisplaysUpdated; //Field offset: 0x18
	internal nint nativeDisplay; //Field offset: 0x10

	public RenderBuffer colorBuffer
	{
		 get { } //Length: 156
	}

	public static Display main
	{
		 get { } //Length: 79
	}

	public int renderingHeight
	{
		 get { } //Length: 127
	}

	public int renderingWidth
	{
		 get { } //Length: 127
	}

	public int systemHeight
	{
		 get { } //Length: 127
	}

	public int systemWidth
	{
		 get { } //Length: 127
	}

	private static Display() { }

	internal Display() { }

	internal Display(nint nativeDisplay) { }

	[RequiredByNativeCode]
	internal static void FireDisplaysUpdated() { }

	public RenderBuffer get_colorBuffer() { }

	public static Display get_main() { }

	public int get_renderingHeight() { }

	public int get_renderingWidth() { }

	public int get_systemHeight() { }

	public int get_systemWidth() { }

	[FreeFunction("UnityDisplayManager_GetRenderingBuffersWrapper")]
	private static void GetRenderingBuffersImpl(nint nativeDisplay, out RenderBuffer color, out RenderBuffer depth) { }

	[FreeFunction("UnityDisplayManager_DisplayRenderingResolution")]
	private static void GetRenderingExtImpl(nint nativeDisplay, out int w, out int h) { }

	[FreeFunction("UnityDisplayManager_DisplaySystemResolution")]
	private static void GetSystemExtImpl(nint nativeDisplay, out int w, out int h) { }

	[RequiredByNativeCode]
	internal static void RecreateDisplayList(nint[] nativeDisplay) { }

	public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates) { }

	[FreeFunction("UnityDisplayManager_RelativeMouseAt")]
	private static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry) { }

}

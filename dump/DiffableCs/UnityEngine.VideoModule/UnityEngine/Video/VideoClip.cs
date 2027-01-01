namespace UnityEngine.Video;

[NativeHeader("Modules/Video/Public/VideoClip.h")]
[RequiredByNativeCode]
public sealed class VideoClip : Object
{

	[NativeName("Duration")]
	public double length
	{
		 get { } //Length: 118
	}

	private VideoClip() { }

	public double get_length() { }

	private static double get_length_Injected(nint _unity_self) { }

}

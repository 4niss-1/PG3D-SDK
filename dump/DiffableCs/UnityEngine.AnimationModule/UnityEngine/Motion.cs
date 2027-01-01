namespace UnityEngine;

[NativeHeader("Modules/Animation/Motion.h")]
public class Motion : Object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <isAnimatorMotion>k__BackingField; //Field offset: 0x18

	public bool isLooping
	{
		[NativeMethod("IsLooping")]
		 get { } //Length: 118
	}

	protected Motion() { }

	[NativeMethod("IsLooping")]
	public bool get_isLooping() { }

	private static bool get_isLooping_Injected(nint _unity_self) { }

}

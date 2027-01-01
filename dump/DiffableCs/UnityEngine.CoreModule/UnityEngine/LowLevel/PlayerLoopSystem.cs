namespace UnityEngine.LowLevel;

[MovedFrom("UnityEngine.Experimental.LowLevel")]
public struct PlayerLoopSystem
{
	public delegate UpdateFunction
	{

		public UpdateFunction(object object, nint method) { }

		public virtual void Invoke() { }

	}

	public Type type; //Field offset: 0x0
	public PlayerLoopSystem[] subSystemList; //Field offset: 0x8
	public UpdateFunction updateDelegate; //Field offset: 0x10
	public nint updateFunction; //Field offset: 0x18
	public nint loopConditionFunction; //Field offset: 0x20

	public override string ToString() { }

}

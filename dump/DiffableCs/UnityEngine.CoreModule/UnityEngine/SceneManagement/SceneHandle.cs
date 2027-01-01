namespace UnityEngine.SceneManagement;

[NativeClass("UnitySceneHandle")]
[NativeHeader("Runtime/SceneManager/UnitySceneHandle.h")]
[UsedByNativeCode]
public struct SceneHandle : IEquatable<SceneHandle>
{
	internal EntityId m_Value; //Field offset: 0x0

	public override bool Equals(object obj) { }

	public bool Equals(SceneHandle other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(SceneHandle left, SceneHandle right) { }

	public static int op_Implicit(SceneHandle handle) { }

	public override string ToString() { }

}

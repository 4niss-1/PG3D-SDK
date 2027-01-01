namespace UnityEngine.Rendering.PostProcessing;

public sealed class Vector3Parameter
{

	public Vector3Parameter() { }

	public override void Interp(Vector3 from, Vector3 to, float t) { }

	public static Vector2 op_Implicit(Vector3Parameter prop) { }

	public static Vector4 op_Implicit(Vector3Parameter prop) { }

}

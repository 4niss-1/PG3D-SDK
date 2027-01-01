namespace UnityEngine.Rendering.PostProcessing;

public sealed class Vector4Parameter
{

	public Vector4Parameter() { }

	public override void Interp(Vector4 from, Vector4 to, float t) { }

	public static Vector2 op_Implicit(Vector4Parameter prop) { }

	public static Vector3 op_Implicit(Vector4Parameter prop) { }

}

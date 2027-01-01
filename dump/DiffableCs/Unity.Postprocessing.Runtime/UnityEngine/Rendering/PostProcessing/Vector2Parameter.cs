namespace UnityEngine.Rendering.PostProcessing;

public sealed class Vector2Parameter
{

	public Vector2Parameter() { }

	public override void Interp(Vector2 from, Vector2 to, float t) { }

	public static Vector3 op_Implicit(Vector2Parameter prop) { }

	public static Vector4 op_Implicit(Vector2Parameter prop) { }

}

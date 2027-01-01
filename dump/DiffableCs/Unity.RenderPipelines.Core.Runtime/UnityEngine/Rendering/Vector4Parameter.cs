namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class Vector4Parameter
{

	public Vector4Parameter(Vector4 value, bool overrideState = false) { }

	public override void Interp(Vector4 from, Vector4 to, float t) { }

}

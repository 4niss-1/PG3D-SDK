namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class NoInterpRenderTextureParameter
{

	public NoInterpRenderTextureParameter(RenderTexture value, bool overrideState = false) { }

	public override int GetHashCode() { }

}

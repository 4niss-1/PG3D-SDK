namespace UnityEngine.Rendering.PostProcessing;

public sealed class TextureParameter
{
	public TextureParameterDefault defaultState; //Field offset: 0x20

	public TextureParameter() { }

	public override void Interp(Texture from, Texture to, float t) { }

}

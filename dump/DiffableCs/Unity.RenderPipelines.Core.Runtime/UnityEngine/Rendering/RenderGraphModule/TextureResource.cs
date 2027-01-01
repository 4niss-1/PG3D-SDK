namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("TextureResource ({desc.name})")]
internal class TextureResource
{
	private static int m_TextureCreationIndex; //Field offset: 0x0
	internal TextureUVOriginSelection textureUVOrigin; //Field offset: 0xC0

	public TextureResource() { }

	public override void CreateGraphicsResource() { }

	public override int GetDescHashCode() { }

	public override string GetName() { }

	public override void LogCreation(RenderGraphLogger logger) { }

	public override void LogRelease(RenderGraphLogger logger) { }

	public override void ReleaseGraphicsResource() { }

	public override void UpdateGraphicsResource() { }

}

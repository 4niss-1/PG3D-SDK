namespace UnityEngine.Rendering.RenderGraphModule;

internal class IRenderGraphResource
{
	public bool imported; //Field offset: 0x10
	public bool shared; //Field offset: 0x11
	public bool sharedExplicitRelease; //Field offset: 0x12
	public bool requestFallBack; //Field offset: 0x13
	public uint writeCount; //Field offset: 0x14
	public uint readCount; //Field offset: 0x18
	public int cachedHash; //Field offset: 0x1C
	public int transientPassIndex; //Field offset: 0x20
	public int sharedResourceLastFrameUsed; //Field offset: 0x24

	public IRenderGraphResource() { }

	public virtual void CreateGraphicsResource() { }

	public virtual void CreatePooledGraphicsResource(bool forceResourceCreation) { }

	public virtual int GetDescHashCode() { }

	public virtual string GetName() { }

	public virtual int GetSortIndex() { }

	public virtual void IncrementReadCount() { }

	public virtual uint IncrementWriteCount() { }

	public virtual bool IsCreated() { }

	public virtual void LogCreation(RenderGraphLogger logger) { }

	public virtual void LogRelease(RenderGraphLogger logger) { }

	public virtual bool NeedsFallBack() { }

	public virtual void ReleaseGraphicsResource() { }

	public virtual void ReleasePooledGraphicsResource(int frameIndex) { }

	public virtual void Reset(IRenderGraphResourcePool _ = null) { }

	public virtual void UpdateGraphicsResource() { }

}

namespace UnityEngine.Rendering;

public struct RendererListParams : IEquatable<RendererListParams>
{
	public static readonly RendererListParams Invalid; //Field offset: 0x0
	public CullingResults cullingResults; //Field offset: 0x0
	public DrawingSettings drawSettings; //Field offset: 0x10
	public FilteringSettings filteringSettings; //Field offset: 0xD8
	public ShaderTagId tagName; //Field offset: 0xF8
	public bool isPassTagName; //Field offset: 0xFC
	public Nullable<NativeArray<ShaderTagId>> tagValues; //Field offset: 0x100
	public Nullable<NativeArray<RenderStateBlock>> stateBlocks; //Field offset: 0x118

	internal int numStateBlocks
	{
		 get { } //Length: 100
	}

	internal nint stateBlocksPtr
	{
		 get { } //Length: 145
	}

	internal nint tagsValuePtr
	{
		 get { } //Length: 145
	}

	private static RendererListParams() { }

	public bool Equals(RendererListParams other) { }

	public override bool Equals(object obj) { }

	internal int get_numStateBlocks() { }

	internal nint get_stateBlocksPtr() { }

	internal nint get_tagsValuePtr() { }

	public override int GetHashCode() { }

	internal void Validate() { }

}

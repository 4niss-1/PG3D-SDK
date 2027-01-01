namespace UnityEngine.UIElements.UIR;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRendererUtility.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"Unity.UIElements"})]
internal class Utility
{
	public class GPUBuffer`1 : IDisposable
	{
		private nint buffer; //Field offset: 0x0
		private int elemCount; //Field offset: 0x0
		private int elemStride; //Field offset: 0x0

		internal nint BufferPointer
		{
			 get { } //Length: 7
		}

		public int ElementStride
		{
			 get { } //Length: 6
		}

		public GPUBuffer`1(int elementCount, GPUBufferType type) { }

		public void Dispose() { }

		internal nint get_BufferPointer() { }

		public int get_ElementStride() { }

		public void UpdateRanges(NativeSlice<GfxUpdateBufferRange> ranges, int rangesMin, int rangesMax) { }

	}

	internal enum GPUBufferType
	{
		Vertex = 0,
		Index = 1,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<bool> GraphicsResourcesRecreate; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action EngineUpdate; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action FlushPendingResources; //Field offset: 0x10
	private static ProfilerMarker s_MarkerRaiseEngineUpdate; //Field offset: 0x18

	public static event Action EngineUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action FlushPendingResources
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action<bool> GraphicsResourcesRecreate
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	private static Utility() { }

	[CompilerGenerated]
	public static void add_EngineUpdate(Action value) { }

	[CompilerGenerated]
	public static void add_FlushPendingResources(Action value) { }

	[CompilerGenerated]
	public static void add_GraphicsResourcesRecreate(Action<bool> value) { }

	[ThreadSafe]
	private static nint AllocateBuffer(int elementCount, int elementStride, bool vertexBuffer) { }

	[ThreadSafe]
	public static nint AllocateShaderPropertySheet() { }

	[ThreadSafe]
	public static void ApplyShaderPropertySheet(nint shaderPropertySheet) { }

	[ThreadSafe]
	public static bool CPUFencePassed(uint fence) { }

	[ThreadSafe]
	public static nint CreateStencilState(StencilState stencilState) { }

	private static nint CreateStencilState_Injected(in StencilState stencilState) { }

	[ThreadSafe]
	public static void DisableScissor() { }

	[ThreadSafe]
	public static void DrawRanges(nint ib, nint* vertexStreams, int streamCount, nint ranges, int rangeCount, nint vertexDecl) { }

	[ThreadSafe]
	private static void FreeBuffer(nint buffer) { }

	[ThreadSafe]
	public static RectInt GetActiveViewport() { }

	private static void GetActiveViewport_Injected(out RectInt ret) { }

	[ThreadSafe]
	public static Matrix4x4 GetUnityProjectionMatrix() { }

	private static void GetUnityProjectionMatrix_Injected(out Matrix4x4 ret) { }

	[ThreadSafe]
	public static nint GetVertexDeclaration(VertexAttributeDescriptor[] vertexAttributes) { }

	private static nint GetVertexDeclaration_Injected(ref ManagedSpanWrapper vertexAttributes) { }

	[ThreadSafe]
	public static bool HasMappedBufferRange() { }

	[ThreadSafe]
	public static uint InsertCPUFence() { }

	public static void NotifyOfUIREvents(bool subscribe) { }

	[ThreadSafe]
	public static void ProfileDrawChainBegin() { }

	[ThreadSafe]
	public static void ProfileDrawChainEnd() { }

	[RequiredByNativeCode]
	internal static void RaiseEngineUpdate() { }

	[RequiredByNativeCode]
	internal static void RaiseFlushPendingResources() { }

	[RequiredByNativeCode]
	internal static void RaiseGraphicsResourcesRecreate(bool recreate) { }

	[ThreadSafe]
	public static void ReleasePropertySheet(nint shaderPropertySheet) { }

	[CompilerGenerated]
	public static void remove_EngineUpdate(Action value) { }

	[CompilerGenerated]
	public static void remove_FlushPendingResources(Action value) { }

	[CompilerGenerated]
	public static void remove_GraphicsResourcesRecreate(Action<bool> value) { }

	[ThreadSafe]
	public static void SetAllTextures(nint shaderPropertySheet, nint textureNames, nint texturePtrs, int count) { }

	[ThreadSafe]
	public static void SetPropertyBlock(MaterialPropertyBlock props) { }

	private static void SetPropertyBlock_Injected(nint props) { }

	[ThreadSafe]
	public static void SetScissorRect(RectInt scissorRect) { }

	private static void SetScissorRect_Injected(in RectInt scissorRect) { }

	[ThreadSafe]
	public static void SetStencilState(nint stencilState, int stencilRef) { }

	[ThreadSafe]
	private static void SetVectorArray(nint shaderPropertySheet, int name, Vector4[] values, int count) { }

	public static void SetVectorArray(nint shaderPropertySheet, int nameID, Vector4[] vector4s) { }

	private static void SetVectorArray_Injected(nint shaderPropertySheet, int name, ref ManagedSpanWrapper values, int count) { }

	[ThreadSafe]
	public static void SyncRenderThread() { }

	[ThreadSafe]
	private static void UpdateBufferRanges(nint buffer, nint ranges, int rangeCount, int writeRangeStart, int writeRangeEnd) { }

	[ThreadSafe]
	public static void WaitForCPUFencePassed(uint fence) { }

}

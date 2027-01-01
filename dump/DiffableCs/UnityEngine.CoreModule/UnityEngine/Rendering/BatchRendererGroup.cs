namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Math/Matrix4x4.h")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode]
public class BatchRendererGroup
{
	public delegate OnFinishedCulling
	{

		public OnFinishedCulling(object object, nint method) { }

		public virtual void Invoke(nint customCullingResult) { }

	}

	public delegate OnPerformCulling
	{

		public OnPerformCulling(object object, nint method) { }

		public virtual JobHandle Invoke(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext, BatchCullingOutput cullingOutput, nint userContext) { }

	}

	private nint m_GroupHandle; //Field offset: 0x10
	private OnPerformCulling m_PerformCulling; //Field offset: 0x18
	private OnFinishedCulling m_FinishedCulling; //Field offset: 0x20

	[RequiredByNativeCode]
	private static void InvokeOnFinishedCulling(BatchRendererGroup group, nint customCullingResult) { }

	[RequiredByNativeCode]
	private static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters, nint userContext) { }

}

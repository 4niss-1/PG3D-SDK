namespace UnityEngine.XR;

[NativeConditional("ENABLE_XR")]
[NativeHeader("Modules/XR/Subsystems/Meshing/XRMeshingSubsystem.h")]
[NativeHeader("Modules/XR/XRPrefix.h")]
[UsedByNativeCode]
public class XRMeshSubsystem
{
	[IsReadOnly]
	[NativeConditional("ENABLE_XR")]
	private struct MeshTransformList : IDisposable
	{
		private readonly nint m_Self; //Field offset: 0x0

		public void Dispose() { }

		[FreeFunction("UnityXRMeshTransformList_Dispose")]
		private static void Dispose(nint self) { }

	}


	public XRMeshSubsystem() { }

	[RequiredByNativeCode]
	private void InvokeMeshReadyDelegate(MeshGenerationResult result, Action<MeshGenerationResult> onMeshGenerationComplete) { }

}

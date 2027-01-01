namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/ScriptBindings/VFXManagerBindings.h")]
[NativeHeader("Modules/VFX/Public/VFXManager.h")]
[RequiredByNativeCode]
[StaticAccessor("GetVFXManager()", StaticAccessorType::Dot (0))]
public static class VFXManager
{
	private static readonly VFXCameraXRSettings kDefaultCameraXRSettings; //Field offset: 0x0

	private static VFXManager() { }

	private static void Internal_ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, nint cullResults, nint customPassCullResults) { }

	private static void Internal_ProcessCameraCommand_Injected(nint cam, nint cmd, in VFXCameraXRSettings camXRSettings, nint cullResults, nint customPassCullResults) { }

	public static void ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, CullingResults results) { }

}

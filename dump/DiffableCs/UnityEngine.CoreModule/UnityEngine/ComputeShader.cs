namespace UnityEngine;

[NativeHeader("Runtime/Graphics/RayTracing/RayTracingAccelerationStructure.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[UsedByNativeCode]
public sealed class ComputeShader : Object
{

	public LocalKeyword[] enabledKeywords
	{
		 get { } //Length: 119
		 set { } //Length: 134
	}

	public LocalKeywordSpace keywordSpace
	{
		 get { } //Length: 138
	}

	public string[] shaderKeywords
	{
		 get { } //Length: 119
		 set { } //Length: 134
	}

	private ComputeShader() { }

	public void DisableKeyword(in LocalKeyword keyword) { }

	[FreeFunction("ComputeShaderScripting::DisableKeyword", HasExplicitThis = True)]
	public void DisableKeyword(string keyword) { }

	private static void DisableKeyword_Injected(nint _unity_self, ref ManagedSpanWrapper keyword) { }

	[FreeFunction("ComputeShaderScripting::DisableKeyword", HasExplicitThis = True)]
	private void DisableLocalKeyword(LocalKeyword keyword) { }

	private static void DisableLocalKeyword_Injected(nint _unity_self, in LocalKeyword keyword) { }

	[NativeName("DispatchComputeShader")]
	public void Dispatch(int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	private static void Dispatch_Injected(nint _unity_self, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	public void DispatchIndirect(int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset) { }

	public void DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer, uint argsOffset) { }

	[ExcludeFromDocs]
	public void DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer) { }

	[ExcludeFromDocs]
	public void DispatchIndirect(int kernelIndex, GraphicsBuffer argsBuffer) { }

	public void EnableKeyword(in LocalKeyword keyword) { }

	[FreeFunction("ComputeShaderScripting::EnableKeyword", HasExplicitThis = True)]
	public void EnableKeyword(string keyword) { }

	private static void EnableKeyword_Injected(nint _unity_self, ref ManagedSpanWrapper keyword) { }

	[FreeFunction("ComputeShaderScripting::EnableKeyword", HasExplicitThis = True)]
	private void EnableLocalKeyword(LocalKeyword keyword) { }

	private static void EnableLocalKeyword_Injected(nint _unity_self, in LocalKeyword keyword) { }

	[NativeMethod(Name = "ComputeShaderScripting::FindKernel", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	[RequiredByNativeCode]
	public int FindKernel(string name) { }

	private static int FindKernel_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	public LocalKeyword[] get_enabledKeywords() { }

	public LocalKeywordSpace get_keywordSpace() { }

	private static void get_keywordSpace_Injected(nint _unity_self, out LocalKeywordSpace ret) { }

	public string[] get_shaderKeywords() { }

	[FreeFunction("ComputeShaderScripting::GetEnabledKeywords", HasExplicitThis = True)]
	private LocalKeyword[] GetEnabledKeywords() { }

	private static LocalKeyword[] GetEnabledKeywords_Injected(nint _unity_self) { }

	[NativeMethod(Name = "ComputeShaderScripting::GetKernelThreadGroupSizes", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	public void GetKernelThreadGroupSizes(int kernelIndex, out uint x, out uint y, out uint z) { }

	private static void GetKernelThreadGroupSizes_Injected(nint _unity_self, int kernelIndex, out uint x, out uint y, out uint z) { }

	[FreeFunction("ComputeShaderScripting::GetShaderKeywords", HasExplicitThis = True)]
	private string[] GetShaderKeywords() { }

	private static string[] GetShaderKeywords_Injected(nint _unity_self) { }

	[FreeFunction(Name = "ComputeShaderScripting::HasKernel", HasExplicitThis = True)]
	public bool HasKernel(string name) { }

	private static bool HasKernel_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	[FreeFunction(Name = "ComputeShaderScripting::DispatchIndirect", HasExplicitThis = True)]
	private void Internal_DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer, uint argsOffset) { }

	private static void Internal_DispatchIndirect_Injected(nint _unity_self, int kernelIndex, nint argsBuffer, uint argsOffset) { }

	[FreeFunction(Name = "ComputeShaderScripting::DispatchIndirect", HasExplicitThis = True)]
	private void Internal_DispatchIndirectGraphicsBuffer(int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset) { }

	private static void Internal_DispatchIndirectGraphicsBuffer_Injected(nint _unity_self, int kernelIndex, nint argsBuffer, uint argsOffset) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetBuffer", HasExplicitThis = True)]
	private void Internal_SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer) { }

	private static void Internal_SetBuffer_Injected(nint _unity_self, int kernelIndex, int nameID, nint buffer) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetBuffer", HasExplicitThis = True)]
	private void Internal_SetGraphicsBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	private static void Internal_SetGraphicsBuffer_Injected(nint _unity_self, int kernelIndex, int nameID, nint buffer) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetRayTracingAccelerationStructure", HasExplicitThis = True)]
	private void Internal_SetRayTracingAccelerationStructure(int kernelIndex, int nameID, RayTracingAccelerationStructure accelerationStructure) { }

	private static void Internal_SetRayTracingAccelerationStructure_Injected(nint _unity_self, int kernelIndex, int nameID, nint accelerationStructure) { }

	[FreeFunction("ComputeShaderScripting::IsKeywordEnabled", HasExplicitThis = True)]
	public bool IsKeywordEnabled(string keyword) { }

	public bool IsKeywordEnabled(in LocalKeyword keyword) { }

	private static bool IsKeywordEnabled_Injected(nint _unity_self, ref ManagedSpanWrapper keyword) { }

	[FreeFunction("ComputeShaderScripting::IsKeywordEnabled", HasExplicitThis = True)]
	private bool IsLocalKeywordEnabled(LocalKeyword keyword) { }

	private static bool IsLocalKeywordEnabled_Injected(nint _unity_self, in LocalKeyword keyword) { }

	[FreeFunction("ComputeShaderScripting::IsSupported", HasExplicitThis = True)]
	public bool IsSupported(int kernelIndex) { }

	private static bool IsSupported_Injected(nint _unity_self, int kernelIndex) { }

	public void set_enabledKeywords(LocalKeyword[] value) { }

	public void set_shaderKeywords(string[] value) { }

	public void SetBool(int nameID, bool val) { }

	public void SetBool(string name, bool val) { }

	public void SetBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	public void SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer) { }

	public void SetBuffer(int kernelIndex, string name, GraphicsBuffer buffer) { }

	public void SetBuffer(int kernelIndex, string name, ComputeBuffer buffer) { }

	public void SetConstantBuffer(string name, GraphicsBuffer buffer, int offset, int size) { }

	public void SetConstantBuffer(int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public void SetConstantBuffer(string name, ComputeBuffer buffer, int offset, int size) { }

	public void SetConstantBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetConstantBuffer", HasExplicitThis = True)]
	private void SetConstantComputeBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	private static void SetConstantComputeBuffer_Injected(nint _unity_self, int nameID, nint buffer, int offset, int size) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetConstantBuffer", HasExplicitThis = True)]
	private void SetConstantGraphicsBuffer(int nameID, GraphicsBuffer buffer, int offset, int size) { }

	private static void SetConstantGraphicsBuffer_Injected(nint _unity_self, int nameID, nint buffer, int offset, int size) { }

	[FreeFunction("ComputeShaderScripting::SetEnabledKeywords", HasExplicitThis = True)]
	private void SetEnabledKeywords(LocalKeyword[] keywords) { }

	private static void SetEnabledKeywords_Injected(nint _unity_self, LocalKeyword[] keywords) { }

	public void SetFloat(string name, float val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<float>", HasExplicitThis = True)]
	public void SetFloat(int nameID, float val) { }

	private static void SetFloat_Injected(nint _unity_self, int nameID, float val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<float>", HasExplicitThis = True)]
	private void SetFloatArray(int nameID, float[] values) { }

	private static void SetFloatArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	public void SetFloats(int nameID, float[] values) { }

	public void SetFloats(string name, float[] values) { }

	public void SetInt(string name, int val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<int>", HasExplicitThis = True)]
	public void SetInt(int nameID, int val) { }

	private static void SetInt_Injected(nint _unity_self, int nameID, int val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<int>", HasExplicitThis = True)]
	private void SetIntArray(int nameID, int[] values) { }

	private static void SetIntArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	public void SetInts(string name, int[] values) { }

	public void SetInts(int nameID, int[] values) { }

	public void SetKeyword(in LocalKeyword keyword, bool value) { }

	[FreeFunction("ComputeShaderScripting::SetKeyword", HasExplicitThis = True)]
	private void SetLocalKeyword(LocalKeyword keyword, bool value) { }

	private static void SetLocalKeyword_Injected(nint _unity_self, in LocalKeyword keyword, bool value) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<Matrix4x4f>", HasExplicitThis = True)]
	public void SetMatrix(int nameID, Matrix4x4 val) { }

	public void SetMatrix(string name, Matrix4x4 val) { }

	private static void SetMatrix_Injected(nint _unity_self, int nameID, in Matrix4x4 val) { }

	public void SetMatrixArray(string name, Matrix4x4[] values) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<Matrix4x4f>", HasExplicitThis = True)]
	public void SetMatrixArray(int nameID, Matrix4x4[] values) { }

	private static void SetMatrixArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	public void SetRayTracingAccelerationStructure(int kernelIndex, string name, RayTracingAccelerationStructure accelerationStructure) { }

	public void SetRayTracingAccelerationStructure(int kernelIndex, int nameID, RayTracingAccelerationStructure accelerationStructure) { }

	[NativeMethod(Name = "ComputeShaderScripting::SetRenderTexture", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	private void SetRenderTexture(int kernelIndex, int nameID, RenderTexture texture, int mipLevel, RenderTextureSubElement element) { }

	private static void SetRenderTexture_Injected(nint _unity_self, int kernelIndex, int nameID, nint texture, int mipLevel, RenderTextureSubElement element) { }

	[FreeFunction("ComputeShaderScripting::SetShaderKeywords", HasExplicitThis = True)]
	private void SetShaderKeywords(string[] names) { }

	private static void SetShaderKeywords_Injected(nint _unity_self, string[] names) { }

	[NativeMethod(Name = "ComputeShaderScripting::SetTexture", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	public void SetTexture(int kernelIndex, int nameID, Texture texture, int mipLevel) { }

	public void SetTexture(int kernelIndex, string name, RenderTexture texture, int mipLevel, RenderTextureSubElement element) { }

	public void SetTexture(int kernelIndex, int nameID, Texture texture) { }

	public void SetTexture(int kernelIndex, string name, Texture texture) { }

	public void SetTexture(int kernelIndex, string name, Texture texture, int mipLevel) { }

	public void SetTexture(int kernelIndex, int nameID, RenderTexture texture, int mipLevel, RenderTextureSubElement element) { }

	private static void SetTexture_Injected(nint _unity_self, int kernelIndex, int nameID, nint texture, int mipLevel) { }

	public void SetTextureFromGlobal(int kernelIndex, string name, string globalTextureName) { }

	[NativeMethod(Name = "ComputeShaderScripting::SetTextureFromGlobal", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	public void SetTextureFromGlobal(int kernelIndex, int nameID, int globalTextureNameID) { }

	private static void SetTextureFromGlobal_Injected(nint _unity_self, int kernelIndex, int nameID, int globalTextureNameID) { }

	public void SetVector(string name, Vector4 val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<Vector4f>", HasExplicitThis = True)]
	public void SetVector(int nameID, Vector4 val) { }

	private static void SetVector_Injected(nint _unity_self, int nameID, in Vector4 val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<Vector4f>", HasExplicitThis = True)]
	public void SetVectorArray(int nameID, Vector4[] values) { }

	public void SetVectorArray(string name, Vector4[] values) { }

	private static void SetVectorArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

}

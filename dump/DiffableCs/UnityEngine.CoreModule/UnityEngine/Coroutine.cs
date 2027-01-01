namespace UnityEngine;

[NativeHeader("Runtime/Mono/Coroutine.h")]
[RequiredByNativeCode]
public sealed class Coroutine : YieldInstruction
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(Coroutine coroutine) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	private Coroutine() { }

	protected override void Finalize() { }

	[FreeFunction("Coroutine::CleanupCoroutineGC", True)]
	private static void ReleaseCoroutine(nint ptr) { }

}

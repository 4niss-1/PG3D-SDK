namespace UnityEngine;

[NativeHeader("Runtime/Misc/ObjectDispatcher.h")]
[RequiredByNativeCode]
[StaticAccessor("GetObjectDispatcher()", StaticAccessorType::Dot (0))]
internal sealed class ObjectDispatcher
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__64_0(Object[] changed, nint changedID, nint destroyedID, int changedCount, int destroyedCount, Action<TypeDispatchData> callback) { }

		internal void <.cctor>b__64_1(nint transformed, nint parents, nint localToWorldMatrices, nint positions, nint rotations, nint scales, int count, Action<TransformDispatchData> callback) { }

	}

	private static Action<Object[], nint, nint, int, int, Action<TypeDispatchData>> s_TypeDispatch; //Field offset: 0x0
	private static Action<nint, nint, nint, nint, nint, nint, int, Action<TransformDispatchData>> s_TransformDispatch; //Field offset: 0x8
	private nint m_Ptr; //Field offset: 0x10

	private static ObjectDispatcher() { }

}

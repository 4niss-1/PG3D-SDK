namespace UnityEngine;

[NativeHeader("Runtime/Export/Scripting/AsyncOperation.bindings.h")]
[NativeHeader("Runtime/Misc/AsyncOperation.h")]
[RequiredByNativeCode]
public class AsyncOperation : YieldInstruction
{
	internal static class BindingsMarshaller
	{

		public static AsyncOperation ConvertToManaged(nint ptr) { }

		public static nint ConvertToNative(AsyncOperation asyncOperation) { }

	}

	[VisibleToOtherModules]
	internal nint m_Ptr; //Field offset: 0x10
	private Action<AsyncOperation> m_completeCallback; //Field offset: 0x18

	public event Action<AsyncOperation> completed
	{
		 add { } //Length: 291
		 remove { } //Length: 175
	}

	public bool allowSceneActivation
	{
		[NativeMethod("GetAllowSceneActivation")]
		 get { } //Length: 81
		[NativeMethod("SetAllowSceneActivation")]
		 set { } //Length: 91
	}

	public bool isDone
	{
		[NativeMethod("IsDone")]
		 get { } //Length: 81
	}

	public int priority
	{
		[NativeMethod("SetPriority")]
		 set { } //Length: 88
	}

	public float progress
	{
		[NativeMethod("GetProgress")]
		 get { } //Length: 81
	}

	public AsyncOperation() { }

	protected AsyncOperation(nint ptr) { }

	public void add_completed(Action<AsyncOperation> value) { }

	protected override void Finalize() { }

	[NativeMethod("GetAllowSceneActivation")]
	public bool get_allowSceneActivation() { }

	private static bool get_allowSceneActivation_Injected(nint _unity_self) { }

	[NativeMethod("IsDone")]
	public bool get_isDone() { }

	private static bool get_isDone_Injected(nint _unity_self) { }

	[NativeMethod("GetProgress")]
	public float get_progress() { }

	private static float get_progress_Injected(nint _unity_self) { }

	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("AsyncOperationBindings", StaticAccessorType::DoubleColon (2))]
	private static void InternalDestroy(nint ptr) { }

	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("AsyncOperationBindings", StaticAccessorType::DoubleColon (2))]
	private static void InternalSetManagedObject(nint ptr, AsyncOperation self) { }

	[RequiredByNativeCode]
	internal void InvokeCompletionEvent() { }

	public void remove_completed(Action<AsyncOperation> value) { }

	[NativeMethod("SetAllowSceneActivation")]
	public void set_allowSceneActivation(bool value) { }

	private static void set_allowSceneActivation_Injected(nint _unity_self, bool value) { }

	[NativeMethod("SetPriority")]
	public void set_priority(int value) { }

	private static void set_priority_Injected(nint _unity_self, int value) { }

}

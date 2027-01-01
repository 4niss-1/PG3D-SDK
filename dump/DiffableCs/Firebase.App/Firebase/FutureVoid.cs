namespace Firebase;

internal class FutureVoid : FutureBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public FutureVoid fu; //Field offset: 0x10
		public TaskCompletionSource<int> tcs; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <GetTask>b__0() { }

	}

	public delegate Action
	{

		public Action(object object, nint method) { }

		public virtual void Invoke() { }

	}

	internal delegate SWIG_CompletionDelegate
	{

		public SWIG_CompletionDelegate(object object, nint method) { }

		public virtual void Invoke(int index) { }

	}

	private static Dictionary<int, Action> Callbacks; //Field offset: 0x0
	private static int CallbackIndex; //Field offset: 0x8
	private static object CallbackLock; //Field offset: 0x10
	private HandleRef swigCPtr; //Field offset: 0x28
	private nint callbackData; //Field offset: 0x38
	private SWIG_CompletionDelegate SWIG_CompletionCB; //Field offset: 0x40

	private static FutureVoid() { }

	internal FutureVoid(nint cPtr, bool cMemoryOwn) { }

	public override void Dispose(bool disposing) { }

	public static Task GetTask(FutureVoid fu) { }

	private void SetCompletionData(nint data) { }

	public void SetOnCompletionCallback(Action userCompletionCallback) { }

	[MonoPInvokeCallback(typeof(SWIG_CompletionDelegate))]
	private static void SWIG_CompletionDispatcher(int key) { }

	public static void SWIG_FreeCompletionData(nint data) { }

	internal nint SWIG_OnCompletion(SWIG_CompletionDelegate cs_callback, int cs_key) { }

	private void ThrowIfDisposed() { }

}

namespace Cysharp.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncUniTaskMethodBuilder`1))]
[IsReadOnly]
public struct UniTask`1
{
	[IsReadOnly]
	public struct Awaiter : ICriticalNotifyCompletion
	{
		private readonly UniTask<T> task; //Field offset: 0x0

		public bool IsCompleted
		{
			[DebuggerHidden]
			 get { } //Length: 110
		}

		[DebuggerHidden]
		public Awaiter(in UniTask<T> task) { }

		[DebuggerHidden]
		public bool get_IsCompleted() { }

		[DebuggerHidden]
		public T GetResult() { }

		[DebuggerHidden]
		public void SourceOnCompleted(Action<object> continuation, object state) { }

		[DebuggerHidden]
		public void UnsafeOnCompleted(Action continuation) { }

	}

	private readonly IUniTaskSource<T> source; //Field offset: 0x0
	private readonly T result; //Field offset: 0x0
	private readonly short token; //Field offset: 0x0

	public UniTaskStatus Status
	{
		[DebuggerHidden]
		 get { } //Length: 81
	}

	[DebuggerHidden]
	public UniTask`1(T result) { }

	[DebuggerHidden]
	public UniTask`1(IUniTaskSource<T> source, short token) { }

	[DebuggerHidden]
	public UniTaskStatus get_Status() { }

	[DebuggerHidden]
	public Awaiter<T> GetAwaiter() { }

	public override string ToString() { }

}

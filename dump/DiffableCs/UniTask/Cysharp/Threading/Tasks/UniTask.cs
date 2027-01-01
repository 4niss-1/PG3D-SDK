namespace Cysharp.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncUniTaskMethodBuilder))]
[IsReadOnly]
public struct UniTask
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UniTask <.cctor>b__178_0() { }

	}

	[IsReadOnly]
	public struct Awaiter : ICriticalNotifyCompletion
	{
		private readonly UniTask task; //Field offset: 0x0

		public bool IsCompleted
		{
			[DebuggerHidden]
			 get { } //Length: 141
		}

		[DebuggerHidden]
		public Awaiter(in UniTask task) { }

		[DebuggerHidden]
		public bool get_IsCompleted() { }

		[DebuggerHidden]
		public void GetResult() { }

		[DebuggerHidden]
		public void SourceOnCompleted(Action<object> continuation, object state) { }

		[DebuggerHidden]
		public void UnsafeOnCompleted(Action continuation) { }

	}

	private sealed class CanceledResultSource : IUniTaskSource
	{
		private readonly CancellationToken cancellationToken; //Field offset: 0x10

		public CanceledResultSource(CancellationToken cancellationToken) { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class CanceledResultSource`1 : IUniTaskSource<T>, IUniTaskSource
	{
		private readonly CancellationToken cancellationToken; //Field offset: 0x0

		public CanceledResultSource`1(CancellationToken cancellationToken) { }

		private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public T GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private static class CanceledUniTaskCache`1
	{
		public static readonly UniTask<T> Task; //Field offset: 0x0

		private static CanceledUniTaskCache`1() { }

	}

	private sealed class DelayFramePromise : IUniTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayFramePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		private static TaskPool<DelayFramePromise> pool; //Field offset: 0x0
		private DelayFramePromise nextNode; //Field offset: 0x10
		private int initialFrame; //Field offset: 0x18
		private int delayFrameCount; //Field offset: 0x1C
		private CancellationToken cancellationToken; //Field offset: 0x20
		private int currentFrameCount; //Field offset: 0x28
		private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x30

		public DelayFramePromise NextNode
		{
			 get { } //Length: 5
		}

		private static DelayFramePromise() { }

		private DelayFramePromise() { }

		public static IUniTaskSource Create(int delayFrameCount, PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public DelayFramePromise get_NextNode() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public bool MoveNext() { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class DelayIgnoreTimeScalePromise : IUniTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayIgnoreTimeScalePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		private static TaskPool<DelayIgnoreTimeScalePromise> pool; //Field offset: 0x0
		private DelayIgnoreTimeScalePromise nextNode; //Field offset: 0x10
		private float delayFrameTimeSpan; //Field offset: 0x18
		private float elapsed; //Field offset: 0x1C
		private int initialFrame; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private UniTaskCompletionSourceCore<object> core; //Field offset: 0x30

		public DelayIgnoreTimeScalePromise NextNode
		{
			 get { } //Length: 5
		}

		private static DelayIgnoreTimeScalePromise() { }

		private DelayIgnoreTimeScalePromise() { }

		public static IUniTaskSource Create(TimeSpan delayFrameTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public DelayIgnoreTimeScalePromise get_NextNode() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public bool MoveNext() { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class DelayPromise : IUniTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayPromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		private static TaskPool<DelayPromise> pool; //Field offset: 0x0
		private DelayPromise nextNode; //Field offset: 0x10
		private int initialFrame; //Field offset: 0x18
		private float delayTimeSpan; //Field offset: 0x1C
		private float elapsed; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private UniTaskCompletionSourceCore<object> core; //Field offset: 0x30

		public DelayPromise NextNode
		{
			 get { } //Length: 5
		}

		private static DelayPromise() { }

		private DelayPromise() { }

		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public DelayPromise get_NextNode() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public bool MoveNext() { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class DelayRealtimePromise : IUniTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayRealtimePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		private static TaskPool<DelayRealtimePromise> pool; //Field offset: 0x0
		private DelayRealtimePromise nextNode; //Field offset: 0x10
		private long delayTimeSpanTicks; //Field offset: 0x18
		private ValueStopwatch stopwatch; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x30

		public DelayRealtimePromise NextNode
		{
			 get { } //Length: 5
		}

		private static DelayRealtimePromise() { }

		private DelayRealtimePromise() { }

		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public DelayRealtimePromise get_NextNode() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public bool MoveNext() { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class ExceptionResultSource : IUniTaskSource
	{
		private readonly ExceptionDispatchInfo exception; //Field offset: 0x10
		private bool calledGet; //Field offset: 0x18

		public ExceptionResultSource(Exception exception) { }

		protected override void Finalize() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class ExceptionResultSource`1 : IUniTaskSource<T>, IUniTaskSource
	{
		private readonly ExceptionDispatchInfo exception; //Field offset: 0x0
		private bool calledGet; //Field offset: 0x0

		public ExceptionResultSource`1(Exception exception) { }

		private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		protected override void Finalize() { }

		public T GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class WaitUntilPromise : IUniTaskSource, IPlayerLoopItem, ITaskPoolNode<WaitUntilPromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		private static TaskPool<WaitUntilPromise> pool; //Field offset: 0x0
		private WaitUntilPromise nextNode; //Field offset: 0x10
		private Func<bool> predicate; //Field offset: 0x18
		private CancellationToken cancellationToken; //Field offset: 0x20
		private UniTaskCompletionSourceCore<object> core; //Field offset: 0x28

		public WaitUntilPromise NextNode
		{
			 get { } //Length: 5
		}

		private static WaitUntilPromise() { }

		private WaitUntilPromise() { }

		public static IUniTaskSource Create(Func<bool> predicate, PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public WaitUntilPromise get_NextNode() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public bool MoveNext() { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class WaitWhilePromise : IUniTaskSource, IPlayerLoopItem, ITaskPoolNode<WaitWhilePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		private static TaskPool<WaitWhilePromise> pool; //Field offset: 0x0
		private WaitWhilePromise nextNode; //Field offset: 0x10
		private Func<bool> predicate; //Field offset: 0x18
		private CancellationToken cancellationToken; //Field offset: 0x20
		private UniTaskCompletionSourceCore<object> core; //Field offset: 0x28

		public WaitWhilePromise NextNode
		{
			 get { } //Length: 5
		}

		private static WaitWhilePromise() { }

		private WaitWhilePromise() { }

		public static IUniTaskSource Create(Func<bool> predicate, PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public WaitWhilePromise get_NextNode() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public bool MoveNext() { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class WhenAnyLRPromise`1 : IUniTaskSource<ValueTuple<bool, T>>, IUniTaskSource
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T> <>9; //Field offset: 0x0
			public static Action<object> <>9__2_0; //Field offset: 0x0
			public static Action<object> <>9__2_1; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal void <.ctor>b__2_0(object state) { }

			internal void <.ctor>b__2_1(object state) { }

		}

		private int completedCount; //Field offset: 0x0
		private UniTaskCompletionSourceCore<ValueTuple<bool, T>> core; //Field offset: 0x0

		public WhenAnyLRPromise`1(UniTask<T> leftTask, UniTask rightTask) { }

		private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public ValueTuple<bool, T> GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private static void TryLeftInvokeContinuation(WhenAnyLRPromise<T> self, in Awaiter<T> awaiter) { }

		private static void TryRightInvokeContinuation(WhenAnyLRPromise<T> self, in Awaiter awaiter) { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class WhenAnyPromise : IUniTaskSource<int>, IUniTaskSource
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Action<object> <>9__2_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal void <.ctor>b__2_0(object state) { }

		}

		private int completedCount; //Field offset: 0x10
		private UniTaskCompletionSourceCore<int> core; //Field offset: 0x18

		public WhenAnyPromise(UniTask[] tasks, int tasksLength) { }

		private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public int GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private static void TryInvokeContinuation(WhenAnyPromise self, in Awaiter awaiter, int i) { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class YieldPromise : IUniTaskSource, IPlayerLoopItem, ITaskPoolNode<YieldPromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

		}

		private static TaskPool<YieldPromise> pool; //Field offset: 0x0
		private YieldPromise nextNode; //Field offset: 0x10
		private CancellationToken cancellationToken; //Field offset: 0x18
		private UniTaskCompletionSourceCore<object> core; //Field offset: 0x20

		public YieldPromise NextNode
		{
			 get { } //Length: 5
		}

		private static YieldPromise() { }

		private YieldPromise() { }

		public static IUniTaskSource Create(PlayerLoopTiming timing, CancellationToken cancellationToken, out short token) { }

		public YieldPromise get_NextNode() { }

		public void GetResult(short token) { }

		public UniTaskStatus GetStatus(short token) { }

		public bool MoveNext() { }

		public void OnCompleted(Action<object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public UniTaskStatus UnsafeGetStatus() { }

	}

	private static readonly UniTask CanceledUniTask; //Field offset: 0x0
	public static readonly UniTask CompletedTask; //Field offset: 0x10
	private readonly IUniTaskSource source; //Field offset: 0x0
	private readonly short token; //Field offset: 0x8

	public UniTaskStatus Status
	{
		[DebuggerHidden]
		 get { } //Length: 81
	}

	private static UniTask() { }

	[DebuggerHidden]
	public UniTask(IUniTaskSource source, short token) { }

	public static UniTask Delay(int millisecondsDelay, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null) { }

	public static UniTask Delay(TimeSpan delayTimeSpan, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null) { }

	public static UniTask Delay(int millisecondsDelay, DelayType delayType, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null) { }

	public static UniTask Delay(TimeSpan delayTimeSpan, DelayType delayType, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null) { }

	public static UniTask DelayFrame(int delayFrameCount, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null) { }

	public static UniTask<T> FromCanceled(CancellationToken cancellationToken = null) { }

	public static UniTask FromCanceled(CancellationToken cancellationToken = null) { }

	public static UniTask FromException(Exception ex) { }

	public static UniTask<T> FromException(Exception ex) { }

	public static UniTask<T> FromResult(T value) { }

	[DebuggerHidden]
	public UniTaskStatus get_Status() { }

	[DebuggerHidden]
	public Awaiter GetAwaiter() { }

	public static SwitchToMainThreadAwaitable SwitchToMainThread(CancellationToken cancellationToken = null) { }

	public override string ToString() { }

	public static UniTask WaitUntil(Func<bool> predicate, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null) { }

	public static UniTask WaitWhile(Func<bool> predicate, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null) { }

	public static UniTask<ValueTuple<bool, T>> WhenAny(UniTask<T> leftTask, UniTask rightTask) { }

	public static UniTask<int> WhenAny(UniTask[] tasks) { }

	public static UniTask Yield(PlayerLoopTiming timing, CancellationToken cancellationToken) { }

	public static YieldAwaitable Yield() { }

}

namespace Cysharp.Threading.Tasks.Triggers;

public abstract class AsyncTriggerBase`1 : MonoBehaviour
{
	private sealed class AsyncTriggerEnumerator : MoveNextSource, IUniTaskAsyncEnumerator<T>, ITriggerHandler<T>
	{
		private static Action<object> cancellationCallback; //Field offset: 0x0
		private readonly AsyncTriggerBase<T> parent; //Field offset: 0x0
		private CancellationToken cancellationToken; //Field offset: 0x0
		private CancellationTokenRegistration registration; //Field offset: 0x0
		private bool isDisposed; //Field offset: 0x0
		[CompilerGenerated]
		private T <Current>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private ITriggerHandler<T> <Cysharp.Threading.Tasks.ITriggerHandler<T>.Prev>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private ITriggerHandler<T> <Cysharp.Threading.Tasks.ITriggerHandler<T>.Next>k__BackingField; //Field offset: 0x0

		private T Current
		{
			[CompilerGenerated]
			 set { } //Length: 18
		}

		private ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.Next
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 16
		}

		private ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.Prev
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		private static AsyncTriggerEnumerator() { }

		public AsyncTriggerEnumerator(AsyncTriggerBase<T> parent, CancellationToken cancellationToken) { }

		private static void CancellationCallback(object state) { }

		[CompilerGenerated]
		private ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.get_Next() { }

		[CompilerGenerated]
		private ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.get_Prev() { }

		[CompilerGenerated]
		private void Cysharp.Threading.Tasks.ITriggerHandler<T>.set_Next(ITriggerHandler<T> value) { }

		[CompilerGenerated]
		private void Cysharp.Threading.Tasks.ITriggerHandler<T>.set_Prev(ITriggerHandler<T> value) { }

		public UniTask DisposeAsync() { }

		public void OnCompleted() { }

		public void OnNext(T value) { }

		[CompilerGenerated]
		private void set_Current(T value) { }

	}

	private class AwakeMonitor : IPlayerLoopItem
	{
		private readonly AsyncTriggerBase<T> trigger; //Field offset: 0x0

		public AwakeMonitor(AsyncTriggerBase<T> trigger) { }

		public bool MoveNext() { }

	}

	private TriggerEvent<T> triggerEvent; //Field offset: 0x0
	protected internal bool calledAwake; //Field offset: 0x0
	protected internal bool calledDestroy; //Field offset: 0x0

	protected AsyncTriggerBase`1() { }

	internal void AddHandler(ITriggerHandler<T> handler) { }

	private void Awake() { }

	public IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

	private void OnDestroy() { }

	protected void RaiseEvent(T value) { }

	internal void RemoveHandler(ITriggerHandler<T> handler) { }

}

namespace System.Collections.Concurrent;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView`1))]
public class ConcurrentQueue`1 : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	[CompilerGenerated]
	private sealed class <Enumerate>d__28 : IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public Segment<T> head; //Field offset: 0x0
		public Segment<T> tail; //Field offset: 0x0
		public int tailTail; //Field offset: 0x0
		public int headHead; //Field offset: 0x0
		public ConcurrentQueue<T> <>4__this; //Field offset: 0x0
		private int <headTail>5__2; //Field offset: 0x0
		private int <i>5__3; //Field offset: 0x0
		private Segment<T> <s>5__4; //Field offset: 0x0
		private int <i>5__5; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <Enumerate>d__28(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[DebuggerDisplay("Capacity = {Capacity}")]
	internal sealed class Segment
	{
		[DebuggerDisplay("Item = {Item}, SequenceNumber = {SequenceNumber}")]
		internal struct Slot
		{
			public T Item; //Field offset: 0x0
			public int SequenceNumber; //Field offset: 0x0

		}

		internal readonly Slot<T>[] _slots; //Field offset: 0x0
		internal readonly int _slotsMask; //Field offset: 0x0
		internal PaddedHeadAndTail _headAndTail; //Field offset: 0x0
		internal bool _preservedForObservation; //Field offset: 0x0
		internal bool _frozenForEnqueues; //Field offset: 0x0
		internal Segment<T> _nextSegment; //Field offset: 0x0

		internal int Capacity
		{
			 get { } //Length: 26
		}

		internal int FreezeOffset
		{
			 get { } //Length: 28
		}

		public Segment(int boundedLength) { }

		internal void EnsureFrozenForEnqueues() { }

		internal int get_Capacity() { }

		internal int get_FreezeOffset() { }

		public bool TryDequeue(out T item) { }

		public bool TryEnqueue(T item) { }

		public bool TryPeek(out T result, bool resultUsed) { }

	}

	private object _crossSegmentLock; //Field offset: 0x0
	private Segment<T> _tail; //Field offset: 0x0
	private Segment<T> _head; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 856
	}

	public bool IsEmpty
	{
		 get { } //Length: 192
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 73
	}

	public ConcurrentQueue`1() { }

	public void CopyTo(T[] array, int index) { }

	public void Enqueue(T item) { }

	private void EnqueueSlow(T item) { }

	[IteratorStateMachine(typeof(<Enumerate>d__28))]
	private IEnumerator<T> Enumerate(Segment<T> head, int headHead, Segment<T> tail, int tailTail) { }

	public int get_Count() { }

	public bool get_IsEmpty() { }

	private static int GetCount(Segment<T> s, int head, int tail) { }

	private static long GetCount(Segment<T> head, int headHead, Segment<T> tail, int tailTail) { }

	public IEnumerator<T> GetEnumerator() { }

	private T GetItemWhenAvailable(Segment<T> segment, int i) { }

	private void SnapForObservation(out Segment<T> head, out int headHead, out Segment<T> tail, out int tailTail) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	public bool TryDequeue(out T result) { }

	private bool TryDequeueSlow(out T item) { }

	private bool TryPeek(out T result, bool resultUsed) { }

}

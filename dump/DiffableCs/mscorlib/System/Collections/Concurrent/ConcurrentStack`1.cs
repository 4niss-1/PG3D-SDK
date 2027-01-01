namespace System.Collections.Concurrent;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView`1))]
public class ConcurrentStack`1 : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__35 : IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public Node<T> head; //Field offset: 0x0
		private Node<T> <current>5__2; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 172
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 173
		}

		[DebuggerHidden]
		public <GetEnumerator>d__35(int <>1__state) { }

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

	private class Node
	{
		internal readonly T _value; //Field offset: 0x0
		internal Node<T> _next; //Field offset: 0x0

	}

	private Node<T> _head; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 110
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 73
	}

	public ConcurrentStack`1() { }

	public int get_Count() { }

	public IEnumerator<T> GetEnumerator() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__35))]
	private IEnumerator<T> GetEnumerator(Node<T> head) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private List<T> ToList() { }

	private List<T> ToList(Node<T> curr) { }

}

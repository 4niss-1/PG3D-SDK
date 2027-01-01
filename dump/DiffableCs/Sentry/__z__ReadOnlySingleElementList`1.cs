//Type is in global namespace

[CompilerGenerated]
internal sealed class <>z__ReadOnlySingleElementList`1 : IEnumerable, ICollection, IList, IEnumerable<T>, IReadOnlyCollection<T>, IReadOnlyList<T>, ICollection<T>, IList<T>
{
	private sealed class Enumerator : IDisposable, IEnumerator, IEnumerator<T>
	{
		[CompilerGenerated]
		private readonly T _item; //Field offset: 0x0
		[CompilerGenerated]
		private bool _moveNextCalled; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
		{
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 5
		}

		public Enumerator(T item) { }

		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly T _item; //Field offset: 0x0

	private int System.Collections.Generic.ICollection<T>.Count
	{
		 get { } //Length: 6
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private T System.Collections.Generic.IList<T>.this[]
	{
		 get { } //Length: 77
		 set { } //Length: 57
	}

	private int System.Collections.Generic.IReadOnlyCollection<T>.Count
	{
		 get { } //Length: 6
	}

	private T System.Collections.Generic.IReadOnlyList<T>.this[]
	{
		 get { } //Length: 77
	}

	private int System.Collections.ICollection.Count
	{
		 get { } //Length: 6
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 4
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 3
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 3
	}

	private object System.Collections.IList.this[]
	{
		 get { } //Length: 77
		 set { } //Length: 57
	}

	public <>z__ReadOnlySingleElementList`1(T item) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private void System.Collections.Generic.ICollection<T>.Clear() { }

	private bool System.Collections.Generic.ICollection<T>.Contains(T item) { }

	private void System.Collections.Generic.ICollection<T>.CopyTo(T[] array, int arrayIndex) { }

	private int System.Collections.Generic.ICollection<T>.get_Count() { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private int System.Collections.Generic.IList<T>.IndexOf(T item) { }

	private void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private int System.Collections.Generic.IReadOnlyCollection<T>.get_Count() { }

	private T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private int System.Collections.ICollection.get_Count() { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

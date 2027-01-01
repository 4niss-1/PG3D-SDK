namespace System.Runtime.CompilerServices;

[DefaultMember("Item")]
public sealed class ReadOnlyCollectionBuilder`1 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
{
	private class Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private readonly ReadOnlyCollectionBuilder<T> _builder; //Field offset: 0x0
		private readonly int _version; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private T _current; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 66
		}

		internal Enumerator(ReadOnlyCollectionBuilder<T> builder) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private T[] _items; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private int _version; //Field offset: 0x0

	public int Capacity
	{
		 set { } //Length: 264
	}

	public int Count
	{
		 get { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 123
		 set { } //Length: 149
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 3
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

	private object System.Collections.IList.Item
	{
		 get { } //Length: 138
		 set { } //Length: 391
	}

	public ReadOnlyCollectionBuilder`1() { }

	public ReadOnlyCollectionBuilder`1(int capacity) { }

	public void Add(T item) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	private void EnsureCapacity(int min) { }

	public int get_Count() { }

	public T get_Item(int index) { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	private static bool IsCompatibleObject(object value) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, T value) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

	public T[] ToArray() { }

	public ReadOnlyCollection<T> ToReadOnlyCollection() { }

	private static void ValidateNullValue(object value, string argument) { }

}

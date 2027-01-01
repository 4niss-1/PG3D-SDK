namespace MoonSharp.Interpreter.DataStructs;

[DefaultMember("Item")]
internal class FastStack`1 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private T[] m_Storage; //Field offset: 0x0
	private int m_HeadIdx; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 43
		 set { } //Length: 61
	}

	private int System.Collections.Generic.ICollection<T>.Count
	{
		 get { } //Length: 4
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private T System.Collections.Generic.IList<T>.Item
	{
		 get { } //Length: 43
		 set { } //Length: 61
	}

	public FastStack`1(int maxCapacity) { }

	public void Clear() { }

	public void CropAtCount(int p) { }

	public void Expand(int size) { }

	public int get_Count() { }

	public T get_Item(int index) { }

	public T Peek(int idxofs = 0) { }

	public T Pop() { }

	public T Push(T item) { }

	public void RemoveLast(int cnt = 1) { }

	public void Set(int idxofs, T item) { }

	public void set_Item(int index, T value) { }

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

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void Zero(int index) { }

	private void Zero(int from, int to) { }

}

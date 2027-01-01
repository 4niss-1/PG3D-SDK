namespace System;

[DefaultMember("Item")]
[IsReadOnly]
public struct ArraySegment`1 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private readonly T[] _array; //Field offset: 0x0
		private readonly int _start; //Field offset: 0x0
		private readonly int _end; //Field offset: 0x0
		private int _current; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 78
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 154
		}

		internal Enumerator(ArraySegment<T> arraySegment) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[CompilerGenerated]
	private static readonly ArraySegment<T> <Empty>k__BackingField; //Field offset: 0x0
	private readonly T[] _array; //Field offset: 0x0
	private readonly int _offset; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0

	public T[] Array
	{
		 get { } //Length: 4
	}

	public int Count
	{
		 get { } //Length: 4
	}

	public static ArraySegment<T> Empty
	{
		[CompilerGenerated]
		 get { } //Length: 158
	}

	public int Offset
	{
		 get { } //Length: 4
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private T System.Collections.Generic.IList<T>.Item
	{
		 get { } //Length: 194
		 set { } //Length: 208
	}

	private T System.Collections.Generic.IReadOnlyList<T>.Item
	{
		 get { } //Length: 194
	}

	private static ArraySegment`1() { }

	public ArraySegment`1(T[] array) { }

	public ArraySegment`1(T[] array, int offset, int count) { }

	public void CopyTo(T[] destination, int destinationIndex) { }

	public bool Equals(ArraySegment<T> obj) { }

	public override bool Equals(object obj) { }

	public T[] get_Array() { }

	public int get_Count() { }

	[CompilerGenerated]
	public static ArraySegment<T> get_Empty() { }

	public int get_Offset() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public ArraySegment<T> Slice(int index, int count) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private void System.Collections.Generic.ICollection<T>.Clear() { }

	private bool System.Collections.Generic.ICollection<T>.Contains(T item) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private int System.Collections.Generic.IList<T>.IndexOf(T item) { }

	private void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowInvalidOperationIfDefault() { }

	public T[] ToArray() { }

}

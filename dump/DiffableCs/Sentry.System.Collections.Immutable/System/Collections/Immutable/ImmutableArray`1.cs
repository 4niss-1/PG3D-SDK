namespace System.Collections.Immutable;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DefaultMember("Item")]
[NonVersionable]
[Nullable(0)]
[NullableContext(1)]
internal struct ImmutableArray`1 : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IEquatable<ImmutableArray<T>>, IList, ICollection, IImmutableArray, IStructuralComparable, IStructuralEquatable, IImmutableList<T>
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableArrayBuilderDebuggerProxy`1))]
	[DefaultMember("Item")]
	[Nullable(0)]
	public sealed class Builder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__50 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private T <>2__current; //Field offset: 0x0
			public Builder<T> <>4__this; //Field offset: 0x0
			private int <i>5__2; //Field offset: 0x0

			private T System.Collections.Generic.IEnumerator<T>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 21
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 54
			}

			[DebuggerHidden]
			public <GetEnumerator>d__50(int <>1__state) { }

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

		private T[] _elements; //Field offset: 0x0
		private int _count; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 26
		}

		public int Count
		{
			 get { } //Length: 4
			 set { } //Length: 279
		}

		public T Item
		{
			 get { } //Length: 105
			 set { } //Length: 100
		}

		private bool System.Collections.Generic.ICollection<T>.IsReadOnly
		{
			 get { } //Length: 3
		}

		internal Builder(int capacity) { }

		public void Add(T item) { }

		public void Clear() { }

		public bool Contains(T item) { }

		public void CopyTo(T[] array, int index) { }

		private void EnsureCapacity(int capacity) { }

		public int get_Capacity() { }

		public int get_Count() { }

		public T get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__50))]
		public IEnumerator<T> GetEnumerator() { }

		public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

		public int IndexOf(T item) { }

		public void Insert(int index, T item) { }

		public ImmutableArray<T> MoveToImmutable() { }

		public bool Remove(T element) { }

		public void RemoveAt(int index) { }

		public void set_Count(int value) { }

		public void set_Item(int index, T value) { }

		private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private static void ThrowIndexOutOfRangeException() { }

	}

	[Nullable(0)]
	public struct Enumerator
	{
		private readonly T[] _array; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 56
		}

		internal Enumerator(T[] array) { }

		public T get_Current() { }

		public bool MoveNext() { }

	}

	private class EnumeratorObject : IEnumerator<T>, IEnumerator, IDisposable
	{
		private static readonly IEnumerator<T> s_EmptyEnumerator; //Field offset: 0x0
		private readonly T[] _array; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 136
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 171
		}

		private static EnumeratorObject() { }

		private EnumeratorObject(T[] array) { }

		internal static IEnumerator<T> Create(T[] array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static readonly ImmutableArray<T> Empty; //Field offset: 0x0
	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	internal T[] array; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsDefault
	{
		 get { } //Length: 8
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsEmpty
	{
		[NonVersionable]
		 get { } //Length: 29
	}

	public T Item
	{
		[NonVersionable]
		 get { } //Length: 55
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public int Length
	{
		[NonVersionable]
		 get { } //Length: 25
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int System.Collections.Generic.ICollection<T>.Count
	{
		 get { } //Length: 171
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private T System.Collections.Generic.IList<T>.Item
	{
		 get { } //Length: 223
		 set { } //Length: 57
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int System.Collections.Generic.IReadOnlyCollection<T>.Count
	{
		 get { } //Length: 171
	}

	private T System.Collections.Generic.IReadOnlyList<T>.Item
	{
		 get { } //Length: 223
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int System.Collections.ICollection.Count
	{
		 get { } //Length: 171
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 57
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 3
	}

	[Nullable(2)]
	private object System.Collections.IList.Item
	{
		 get { } //Length: 250
		 set { } //Length: 57
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Nullable(2)]
	private Array System.Collections.Immutable.IImmutableArray.Array
	{
		 get { } //Length: 4
	}

	private static ImmutableArray`1() { }

	internal ImmutableArray`1(T[] items) { }

	public ReadOnlySpan<T> AsSpan() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] destination, int destinationIndex) { }

	[NonVersionable]
	public bool Equals(ImmutableArray<T> other) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public bool get_IsDefault() { }

	[NonVersionable]
	public bool get_IsEmpty() { }

	[NonVersionable]
	public T get_Item(int index) { }

	[NonVersionable]
	public int get_Length() { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public int IndexOf(T item, int startIndex, int count, IEqualityComparer<T> equalityComparer) { }

	public int IndexOf(T item) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private void System.Collections.Generic.ICollection<T>.Clear() { }

	private int System.Collections.Generic.ICollection<T>.get_Count() { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private T System.Collections.Generic.IList<T>.get_Item(int index) { }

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

	private Array System.Collections.Immutable.IImmutableArray.get_Array() { }

	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	private void ThrowInvalidOperationIfNotInitialized() { }

	internal void ThrowNullRefIfNotInitialized() { }

}

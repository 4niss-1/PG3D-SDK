namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableEnumerableDebuggerProxy`1))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableList`1 : IImmutableList<T>, IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>, IList<T>, ICollection<T>, IList, ICollection, IOrderedCollection<T>
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableListBuilderDebuggerProxy`1))]
	[DefaultMember("Item")]
	[Nullable(0)]
	public sealed class Builder
	{
		private int _version; //Field offset: 0x0

		internal int Version
		{
			 get { } //Length: 4
		}

		internal int get_Version() { }

	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	[NullableContext(0)]
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable, ISecurePooledObjectUser
	{
		private static readonly SecureObjectPool<Stack<RefAsValueType<Node<T>>>, Enumerator<T>> s_EnumeratingStacks; //Field offset: 0x0
		private readonly Builder<T> _builder; //Field offset: 0x0
		private readonly int _poolUserId; //Field offset: 0x0
		private readonly int _startIndex; //Field offset: 0x0
		private readonly int _count; //Field offset: 0x0
		private int _remainingCount; //Field offset: 0x0
		private readonly bool _reversed; //Field offset: 0x0
		private Node<T> _root; //Field offset: 0x0
		private SecurePooledObject<Stack<RefAsValueType<Node<T>>>> _stack; //Field offset: 0x0
		private Node<T> _current; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(1)]
		public T Current
		{
			[NullableContext(1)]
			 get { } //Length: 243
		}

		[Nullable(2)]
		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 194
		}

		private int System.Collections.Immutable.ISecurePooledObjectUser.PoolUserId
		{
			 get { } //Length: 4
		}

		private static Enumerator() { }

		internal Enumerator(Node<T> root, Builder<T> builder = null, int startIndex = -1, int count = -1, bool reversed = false) { }

		public void Dispose() { }

		[NullableContext(1)]
		public T get_Current() { }

		public bool MoveNext() { }

		private Node<T> NextBranch(Node<T> node) { }

		private Node<T> PreviousBranch(Node<T> node) { }

		private void PushNext(Node<T> node) { }

		public void Reset() { }

		private void ResetStack() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private int System.Collections.Immutable.ISecurePooledObjectUser.get_PoolUserId() { }

		private void ThrowIfChanged() { }

		private void ThrowIfDisposed() { }

	}

	[DebuggerDisplay("{_key}")]
	[DefaultMember("Item")]
	[Nullable(0)]
	internal sealed class Node : IEnumerable<T>, IEnumerable
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
		internal static readonly Node<T> EmptyNode; //Field offset: 0x0
		private T _key; //Field offset: 0x0
		private bool _frozen; //Field offset: 0x0
		private byte _height; //Field offset: 0x0
		private int _count; //Field offset: 0x0
		private Node<T> _left; //Field offset: 0x0
		private Node<T> _right; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 4
		}

		public int Height
		{
			 get { } //Length: 5
		}

		public bool IsEmpty
		{
			 get { } //Length: 9
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Left
		{
			 get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
		public Node<T> Right
		{
			 get { } //Length: 5
		}

		public T Value
		{
			 get { } //Length: 11
		}

		private static Node() { }

		private Node() { }

		private static bool Contains(Node<T> node, T value, IEqualityComparer<T> equalityComparer) { }

		internal bool Contains(T item, IEqualityComparer<T> equalityComparer) { }

		internal void CopyTo(T[] array, int arrayIndex) { }

		internal void CopyTo(Array array, int arrayIndex) { }

		internal void Freeze() { }

		public int get_Count() { }

		public int get_Height() { }

		public bool get_IsEmpty() { }

		public Node<T> get_Left() { }

		public Node<T> get_Right() { }

		public T get_Value() { }

		[NullableContext(0)]
		public Enumerator<T> GetEnumerator() { }

		internal int IndexOf(T item, IEqualityComparer<T> equalityComparer) { }

		internal int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

		internal T ItemRef(int index) { }

		[ExcludeFromCodeCoverage]
		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[ExcludeFromCodeCoverage]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public static readonly ImmutableList<T> Empty; //Field offset: 0x0
	private readonly Node<T> _root; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 26
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public bool IsEmpty
	{
		 get { } //Length: 42
	}

	public T Item
	{
		 get { } //Length: 46
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private T System.Collections.Generic.IList<T>.Item
	{
		 get { } //Length: 61
		 set { } //Length: 57
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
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

	[Nullable(2)]
	private object System.Collections.IList.Item
	{
		 get { } //Length: 61
		 set { } //Length: 57
	}

	private T System.Collections.Immutable.IOrderedCollection<T>.Item
	{
		 get { } //Length: 61
	}

	private static ImmutableList`1() { }

	internal ImmutableList`1() { }

	public bool Contains(T value) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	[NullableContext(0)]
	public Enumerator<T> GetEnumerator() { }

	public int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

	public int IndexOf(T value) { }

	private static bool IsCompatibleObject(object value) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private void System.Collections.Generic.ICollection<T>.Clear() { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private T System.Collections.Generic.IList<T>.get_Item(int index) { }

	private void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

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

	private T System.Collections.Immutable.IOrderedCollection<T>.get_Item(int index) { }

}

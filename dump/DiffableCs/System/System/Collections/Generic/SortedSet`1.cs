namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
public class SortedSet`1 : ISet<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		public int index; //Field offset: 0x0
		public int count; //Field offset: 0x0
		public T[] array; //Field offset: 0x0

		public <>c__DisplayClass52_0() { }

		internal bool <CopyTo>b__0(Node<T> node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public int index; //Field offset: 0x0
		public object[] objects; //Field offset: 0x0

		public <>c__DisplayClass53_0() { }

		internal bool <System.Collections.ICollection.CopyTo>b__0(Node<T> node) { }

	}

	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
	{
		private static readonly Node<T> s_dummyNode; //Field offset: 0x0
		private SortedSet<T> _tree; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private Stack<Node<T>> _stack; //Field offset: 0x0
		private Node<T> _current; //Field offset: 0x0
		private bool _reverse; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 59
		}

		internal bool NotStartedOrEnded
		{
			 get { } //Length: 9
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		private static Enumerator() { }

		internal Enumerator(SortedSet<T> set) { }

		internal Enumerator(SortedSet<T> set, bool reverse) { }

		public void Dispose() { }

		public T get_Current() { }

		internal bool get_NotStartedOrEnded() { }

		private void Initialize() { }

		public bool MoveNext() { }

		internal void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

		private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	internal sealed class Node
	{
		[CompilerGenerated]
		private T <Item>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Node<T> <Left>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Node<T> <Right>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private NodeColor <Color>k__BackingField; //Field offset: 0x0

		public NodeColor Color
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public bool Is2Node
		{
			 get { } //Length: 180
		}

		public bool Is4Node
		{
			 get { } //Length: 152
		}

		public bool IsBlack
		{
			 get { } //Length: 8
		}

		public bool IsRed
		{
			 get { } //Length: 8
		}

		public T Item
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public Node<T> Left
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Node<T> Right
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Node(T item, NodeColor color) { }

		public void ColorBlack() { }

		public void ColorRed() { }

		public Node<T> DeepClone(int count) { }

		[CompilerGenerated]
		public NodeColor get_Color() { }

		public bool get_Is2Node() { }

		public bool get_Is4Node() { }

		public bool get_IsBlack() { }

		public bool get_IsRed() { }

		[CompilerGenerated]
		public T get_Item() { }

		[CompilerGenerated]
		public Node<T> get_Left() { }

		[CompilerGenerated]
		public Node<T> get_Right() { }

		public TreeRotation GetRotation(Node<T> current, Node<T> sibling) { }

		public Node<T> GetSibling(Node<T> node) { }

		public static bool IsNonNullRed(Node<T> node) { }

		public static bool IsNullOrBlack(Node<T> node) { }

		public void Merge2Nodes() { }

		public void ReplaceChild(Node<T> child, Node<T> newChild) { }

		public Node<T> Rotate(TreeRotation rotation) { }

		public Node<T> RotateLeft() { }

		public Node<T> RotateLeftRight() { }

		public Node<T> RotateRight() { }

		public Node<T> RotateRightLeft() { }

		[CompilerGenerated]
		public void set_Color(NodeColor value) { }

		[CompilerGenerated]
		public void set_Item(T value) { }

		[CompilerGenerated]
		public void set_Left(Node<T> value) { }

		[CompilerGenerated]
		public void set_Right(Node<T> value) { }

		public Node<T> ShallowClone() { }

		public void Split4Node() { }

	}

	internal sealed class TreeSubSet : ISerializable, IDeserializationCallback
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public List<T> toRemove; //Field offset: 0x0

			public <>c__DisplayClass9_0() { }

			internal bool <Clear>b__0(Node<T> n) { }

		}

		private SortedSet<T> _underlying; //Field offset: 0x0
		private T _min; //Field offset: 0x0
		private T _max; //Field offset: 0x0
		private bool _lBoundActive; //Field offset: 0x0
		private bool _uBoundActive; //Field offset: 0x0

		internal override T MaxInternal
		{
			 get { } //Length: 202
		}

		internal override T MinInternal
		{
			 get { } //Length: 202
		}

		public TreeSubSet(SortedSet<T> Underlying, T Min, T Max, bool lowerBoundActive, bool upperBoundActive) { }

		[CompilerGenerated]
		private bool <VersionCheckImpl>b__20_0(Node<T> n) { }

		internal override bool AddIfNotPresent(T item) { }

		internal override bool BreadthFirstTreeWalk(TreeWalkPredicate<T> action) { }

		public override void Clear() { }

		public override bool Contains(T item) { }

		internal override bool DoRemove(T item) { }

		internal override Node<T> FindNode(T item) { }

		internal override T get_MaxInternal() { }

		internal override T get_MinInternal() { }

		protected override void GetObjectData(SerializationInfo info, StreamingContext context) { }

		public override SortedSet<T> GetViewBetween(T lowerValue, T upperValue) { }

		internal override bool InOrderTreeWalk(TreeWalkPredicate<T> action) { }

		internal override bool IsWithinRange(T item) { }

		protected override void OnDeserialization(object sender) { }

		private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

		private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

		internal override void VersionCheck() { }

		private void VersionCheckImpl() { }

	}

	private Node<T> root; //Field offset: 0x0
	private IComparer<T> comparer; //Field offset: 0x0
	private int count; //Field offset: 0x0
	private int version; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0
	private SerializationInfo siInfo; //Field offset: 0x0

	public IComparer<T> Comparer
	{
		 get { } //Length: 5
	}

	public int Count
	{
		 get { } //Length: 37
	}

	public T Max
	{
		 get { } //Length: 20
	}

	internal virtual T MaxInternal
	{
		 get { } //Length: 37
	}

	public T Min
	{
		 get { } //Length: 20
	}

	internal virtual T MinInternal
	{
		 get { } //Length: 37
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
		 get { } //Length: 107
	}

	public SortedSet`1() { }

	public SortedSet`1(IComparer<T> comparer) { }

	public SortedSet`1(IEnumerable<T> collection, IComparer<T> comparer) { }

	protected SortedSet`1(SerializationInfo info, StreamingContext context) { }

	public bool Add(T item) { }

	private void AddAllElements(IEnumerable<T> collection) { }

	internal virtual bool AddIfNotPresent(T item) { }

	internal virtual bool BreadthFirstTreeWalk(TreeWalkPredicate<T> action) { }

	public virtual void Clear() { }

	private static Node<T> ConstructRootFromSortedArray(T[] arr, int startIndex, int endIndex, Node<T> redNode) { }

	public virtual bool Contains(T item) { }

	private bool ContainsAllElements(IEnumerable<T> collection) { }

	public void CopyTo(T[] array, int index) { }

	public void CopyTo(T[] array, int index, int count) { }

	internal virtual bool DoRemove(T item) { }

	internal virtual Node<T> FindNode(T item) { }

	internal Node<T> FindRange(T from, T to, bool lowerBoundActive, bool upperBoundActive) { }

	public IComparer<T> get_Comparer() { }

	public int get_Count() { }

	public T get_Max() { }

	internal virtual T get_MaxInternal() { }

	public T get_Min() { }

	internal virtual T get_MinInternal() { }

	public Enumerator<T> GetEnumerator() { }

	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public virtual SortedSet<T> GetViewBetween(T lowerValue, T upperValue) { }

	private bool HasEqualComparer(SortedSet<T> other) { }

	internal virtual bool InOrderTreeWalk(TreeWalkPredicate<T> action) { }

	private void InsertionBalance(Node<T> current, ref Node<T> parent, Node<T> grandParent, Node<T> greatGrandParent) { }

	public bool IsSupersetOf(IEnumerable<T> other) { }

	internal virtual bool IsWithinRange(T item) { }

	private static int Log2(int value) { }

	protected virtual void OnDeserialization(object sender) { }

	public bool Remove(T item) { }

	private void ReplaceChildOrRoot(Node<T> parent, Node<T> child, Node<T> newChild) { }

	private void ReplaceNode(Node<T> match, Node<T> parentOfMatch, Node<T> successor, Node<T> parentOfSuccessor) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	public void UnionWith(IEnumerable<T> other) { }

	internal void UpdateVersion() { }

	internal virtual void VersionCheck() { }

}

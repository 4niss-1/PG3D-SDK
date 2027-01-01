namespace UnityEngine.InputSystem;

[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
public struct InputControlList`1 : IList<TControl>, ICollection<TControl>, IEnumerable<TControl>, IEnumerable, IReadOnlyList<TControl>, IReadOnlyCollection<TControl>, IDisposable
{
	private struct Enumerator : IEnumerator<TControl>, IEnumerator, IDisposable
	{
		private readonly ulong* m_Indices; //Field offset: 0x0
		private readonly int m_Count; //Field offset: 0x0
		private int m_Current; //Field offset: 0x0

		public TControl Current
		{
			 get { } //Length: 140
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 54
		}

		public Enumerator(InputControlList<TControl> list) { }

		public void Dispose() { }

		public TControl get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private const ulong kInvalidIndex; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0
	private NativeArray<ulong> m_Indices; //Field offset: 0x0
	private readonly Allocator m_Allocator; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 61
		 set { } //Length: 241
	}

	public int Count
	{
		 get { } //Length: 3
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public TControl Item
	{
		 get { } //Length: 240
		 set { } //Length: 254
	}

	public InputControlList`1(Allocator allocator, int initialCapacity = 0) { }

	public InputControlList`1(IEnumerable<TControl> values, Allocator allocator = 4) { }

	public InputControlList`1(TControl[] values) { }

	public void Add(TControl item) { }

	public void AddRange(IEnumerable<TControl> list, int count = -1, int destinationIndex = -1) { }

	public void AddSlice(TList list, int count = -1, int destinationIndex = -1, int sourceIndex = 0) { }

	internal void AppendTo(ref TControl[] array, ref int count) { }

	public void Clear() { }

	public bool Contains(TControl item, int startIndex, int count = -1) { }

	public bool Contains(TControl item) { }

	public void CopyTo(TControl[] array, int arrayIndex) { }

	public void Dispose() { }

	private static TControl FromIndex(ulong index) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public TControl get_Item(int index) { }

	public IEnumerator<TControl> GetEnumerator() { }

	public int IndexOf(TControl item) { }

	public int IndexOf(TControl item, int startIndex, int count = -1) { }

	public void Insert(int index, TControl item) { }

	public bool Remove(TControl item) { }

	public void RemoveAt(int index) { }

	public void Resize(int size) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, TControl value) { }

	public void Sort(int startIndex, int count, TCompare comparer) { }

	public void SwapElements(int index1, int index2) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public TControl[] ToArray(bool dispose = false) { }

	private static ulong ToIndex(TControl control) { }

	public override string ToString() { }

}

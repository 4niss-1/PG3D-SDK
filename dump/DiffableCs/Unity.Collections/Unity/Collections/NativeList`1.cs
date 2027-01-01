namespace Unity.Collections;

[DebuggerDisplay("Length = {m_ListData == null ? default : m_ListData->Length}, Capacity = {m_ListData == null ? default : m_ListData->Capacity}")]
[DebuggerTypeProxy(typeof(NativeListDebugView`1))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
[NativeContainer]
public struct NativeList`1 : IDisposable, INativeList<T>, IIndexable<T>, IEnumerable<T>, IEnumerable
{
	[NativeDisableUnsafePtrRestriction]
	internal UnsafeList<T>* m_ListData; //Field offset: 0x0

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public T Item
	{
		 get { } //Length: 140
		 set { } //Length: 137
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 36
	}

	public NativeList`1(int initialCapacity, AllocatorHandle allocator) { }

	public void Add(in T value) { }

	public NativeArray<T> AsArray() { }

	public void Clear() { }

	public void Dispose() { }

	public T ElementAt(int index) { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	public T get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(AllocatorHandle)})]
	internal void Initialize(int initialCapacity, ref U allocator) { }

	public void Resize(int length, NativeArrayOptions options) { }

	public void ResizeUninitialized(int length) { }

	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

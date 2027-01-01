namespace Unity.Collections;

[DebuggerDisplay("Length = {Length}")]
[DebuggerTypeProxy(typeof(NativeSliceDebugView`1))]
[DefaultMember("Item")]
[NativeContainer]
[NativeContainerSupportsMinMaxWriteRestriction]
public struct NativeSlice`1 : IEnumerable<T>, IEnumerable, IEquatable<NativeSlice<T>>
{
	[ExcludeFromDocs]
	public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private NativeSlice<T> m_Array; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 222
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 249
		}

		public Enumerator(ref NativeSlice<T> array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[NativeDisableUnsafePtrRestriction]
	internal byte* m_Buffer; //Field offset: 0x0
	internal int m_Stride; //Field offset: 0x0
	internal int m_Length; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 234
		[WriteAccessRequired]
		 set { } //Length: 200
	}

	public int Length
	{
		 get { } //Length: 6
	}

	public int Stride
	{
		 get { } //Length: 4
	}

	public NativeSlice`1(NativeSlice<T> slice, int start, int length) { }

	public NativeSlice`1(NativeArray<T> array) { }

	public NativeSlice`1(NativeArray<T> array, int start, int length) { }

	[WriteAccessRequired]
	public void CopyFrom(NativeSlice<T> slice) { }

	public bool Equals(NativeSlice<T> other) { }

	public override bool Equals(object obj) { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public int get_Stride() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public static NativeSlice<T> op_Implicit(NativeArray<T> array) { }

	[WriteAccessRequired]
	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

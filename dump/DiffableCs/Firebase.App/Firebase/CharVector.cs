namespace Firebase;

[DefaultMember("Item")]
internal class CharVector : IDisposable, IEnumerable, IList<byte>, ICollection<byte>, IEnumerable<byte>
{
	public sealed class CharVectorEnumerator : IEnumerator, IEnumerator<byte>, IDisposable
	{
		private CharVector collectionRef; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18
		private object currentObject; //Field offset: 0x20
		private int currentSize; //Field offset: 0x28

		public byte Current
		{
			 get { } //Length: 298
		}

		private object global::System.Collections.IEnumerator.Current
		{
			 get { } //Length: 323
		}

		public CharVectorEnumerator(CharVector collection) { }

		public void Dispose() { }

		public byte get_Current() { }

		private object global::System.Collections.IEnumerator.get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 291
	}

	public bool IsReadOnly
	{
		 get { } //Length: 5
	}

	public byte Item
	{
		 get { } //Length: 306
		 set { } //Length: 318
	}

	internal CharVector(nint cPtr, bool cMemoryOwn) { }

	public void Add(byte x) { }

	public void Clear() { }

	public bool Contains(byte value) { }

	public void CopyTo(byte[] array) { }

	public void CopyTo(byte[] array, int arrayIndex) { }

	public void CopyTo(int index, byte[] array, int arrayIndex, int count) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public byte get_Item(int index) { }

	private byte getitem(int index) { }

	private byte getitemcopy(int index) { }

	private IEnumerator<byte> global::System.Collections.Generic.IEnumerable<System.Byte>.GetEnumerator() { }

	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	public int IndexOf(byte value) { }

	public void Insert(int index, byte x) { }

	public bool Remove(byte value) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, byte value) { }

	private void setitem(int index, byte val) { }

	private uint size() { }

}

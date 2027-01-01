namespace System.Collections;

[DefaultMember("Item")]
public sealed class BitArray : ICollection, IEnumerable, ICloneable
{
	private class BitArrayEnumeratorSimple : IEnumerator, ICloneable
	{
		private BitArray bitarray; //Field offset: 0x10
		private int index; //Field offset: 0x18
		private int version; //Field offset: 0x1C
		private bool currentElement; //Field offset: 0x20

		public virtual object Current
		{
			 get { } //Length: 272
		}

		internal BitArrayEnumeratorSimple(BitArray bitarray) { }

		public object Clone() { }

		public virtual object get_Current() { }

		public virtual bool MoveNext() { }

		public void Reset() { }

	}

	private int[] m_array; //Field offset: 0x10
	private int m_length; //Field offset: 0x18
	private int _version; //Field offset: 0x1C
	private object _syncRoot; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 4
	}

	public bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public bool Item
	{
		 get { } //Length: 8
		 set { } //Length: 287
	}

	public int Length
	{
		 get { } //Length: 4
		 set { } //Length: 406
	}

	public object SyncRoot
	{
		 get { } //Length: 104
	}

	public BitArray(int length) { }

	public BitArray(int length, bool defaultValue) { }

	public BitArray(byte[] bytes) { }

	public BitArray(int[] values) { }

	public BitArray(BitArray bits) { }

	public object Clone() { }

	public void CopyTo(Array array, int index) { }

	public bool Get(int index) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public bool get_Item(int index) { }

	public int get_Length() { }

	public object get_SyncRoot() { }

	private static int GetArrayLength(int n, int div) { }

	public IEnumerator GetEnumerator() { }

	public BitArray Or(BitArray value) { }

	public void Set(int index, bool value) { }

	public void set_Item(int index, bool value) { }

	public void set_Length(int value) { }

	public void SetAll(bool value) { }

	public BitArray Xor(BitArray value) { }

}

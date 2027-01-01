namespace Firebase;

[DefaultMember("Item")]
internal class StringList : IDisposable, IEnumerable, IList<string>, ICollection<string>, IEnumerable<string>
{
	public sealed class StringListEnumerator : IEnumerator, IEnumerator<string>, IDisposable
	{
		private StringList collectionRef; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18
		private object currentObject; //Field offset: 0x20
		private int currentSize; //Field offset: 0x28

		public string Current
		{
			 get { } //Length: 288
		}

		private object global::System.Collections.IEnumerator.Current
		{
			 get { } //Length: 288
		}

		public StringListEnumerator(StringList collection) { }

		public void Dispose() { }

		public string get_Current() { }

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

	public string Item
	{
		 get { } //Length: 325
		 set { } //Length: 337
	}

	internal StringList(nint cPtr, bool cMemoryOwn) { }

	public StringList() { }

	public void Add(string x) { }

	public void Clear() { }

	public bool Contains(string value) { }

	public void CopyTo(int index, string[] array, int arrayIndex, int count) { }

	public void CopyTo(string[] array, int arrayIndex) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public string get_Item(int index) { }

	internal static HandleRef getCPtr(StringList obj) { }

	private string getitem(int index) { }

	private string getitemcopy(int index) { }

	private IEnumerator<string> global::System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	public int IndexOf(string value) { }

	public void Insert(int index, string x) { }

	public bool Remove(string value) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, string value) { }

	private void setitem(int index, string val) { }

	private uint size() { }

}

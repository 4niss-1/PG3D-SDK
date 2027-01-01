namespace Firebase;

[DefaultMember("Item")]
internal class StringStringMap : IDisposable, IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	public sealed class StringStringMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, string>>, IDisposable
	{
		private StringStringMap collectionRef; //Field offset: 0x10
		private IList<string> keyCollection; //Field offset: 0x18
		private int currentIndex; //Field offset: 0x20
		private object currentObject; //Field offset: 0x28
		private int currentSize; //Field offset: 0x30

		public KeyValuePair<string, string> Current
		{
			 get { } //Length: 357
		}

		private object global::System.Collections.IEnumerator.Current
		{
			 get { } //Length: 84
		}

		public StringStringMapEnumerator(StringStringMap collection) { }

		public void Dispose() { }

		public KeyValuePair<string, string> get_Current() { }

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
		 get { } //Length: 362
		 set { } //Length: 358
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 1165
	}

	public ICollection<string> Values
	{
		 get { } //Length: 840
	}

	internal StringStringMap(nint cPtr, bool cMemoryOwn) { }

	public StringStringMap() { }

	public void Add(string key, string value) { }

	public void Add(KeyValuePair<string, string> item) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<string, string> item) { }

	public bool ContainsKey(string key) { }

	public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex) { }

	private nint create_iterator_begin() { }

	private void destroy_iterator(nint swigiterator) { }

	public virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public string get_Item(string key) { }

	public ICollection<string> get_Keys() { }

	private string get_next_key(nint swigiterator) { }

	public ICollection<string> get_Values() { }

	internal static HandleRef getCPtr(StringStringMap obj) { }

	public StringStringMapEnumerator GetEnumerator() { }

	private string getitem(string key) { }

	private IEnumerator<KeyValuePair<string, string>> global::System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator() { }

	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	public bool Remove(KeyValuePair<string, string> item) { }

	public bool Remove(string key) { }

	public void set_Item(string key, string value) { }

	private void setitem(string key, string x) { }

	private uint size() { }

	public bool TryGetValue(string key, out string value) { }

}

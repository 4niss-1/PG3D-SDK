namespace System.Runtime.Remoting.Messaging;

[DefaultMember("Item")]
internal class MessageDictionary : IDictionary, ICollection, IEnumerable
{
	private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private MessageDictionary _methodDictionary; //Field offset: 0x10
		private IDictionaryEnumerator _hashtableEnum; //Field offset: 0x18
		private int _posMethod; //Field offset: 0x20

		public object Current
		{
			 get { } //Length: 84
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 435
		}

		public object Key
		{
			 get { } //Length: 28
		}

		public object Value
		{
			 get { } //Length: 29
		}

		public DictionaryEnumerator(MessageDictionary methodDictionary) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private IDictionary _internalProperties; //Field offset: 0x10
	protected IMethodMessage _message; //Field offset: 0x18
	private string[] _methodKeys; //Field offset: 0x20
	private bool _ownProperties; //Field offset: 0x28

	public int Count
	{
		 get { } //Length: 106
	}

	internal IDictionary InternalDictionary
	{
		 get { } //Length: 162
	}

	public bool IsFixedSize
	{
		 get { } //Length: 3
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public object Item
	{
		 get { } //Length: 283
		 set { } //Length: 337
	}

	public ICollection Keys
	{
		 get { } //Length: 966
	}

	public string[] MethodKeys
	{
		 set { } //Length: 13
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	public ICollection Values
	{
		 get { } //Length: 1033
	}

	public MessageDictionary(IMethodMessage message) { }

	public void Add(object key, object value) { }

	protected virtual IDictionary AllocInternalProperties() { }

	public void Clear() { }

	public bool Contains(object key) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	internal IDictionary get_InternalDictionary() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public object get_Item(object key) { }

	public ICollection get_Keys() { }

	public object get_SyncRoot() { }

	public ICollection get_Values() { }

	public IDictionaryEnumerator GetEnumerator() { }

	public IDictionary GetInternalProperties() { }

	protected virtual object GetMethodProperty(string key) { }

	internal bool HasUserData() { }

	private bool IsOverridenKey(string key) { }

	public void Remove(object key) { }

	public void set_Item(object key, object value) { }

	public void set_MethodKeys(string[] value) { }

	protected virtual void SetMethodProperty(string key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

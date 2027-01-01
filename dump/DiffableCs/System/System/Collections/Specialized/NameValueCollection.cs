namespace System.Collections.Specialized;

[DefaultMember("Item")]
public class NameValueCollection : NameObjectCollectionBase
{
	private string[] _all; //Field offset: 0x50
	private string[] _allKeys; //Field offset: 0x58

	public virtual string[] AllKeys
	{
		 get { } //Length: 59
	}

	public string Item
	{
		 get { } //Length: 20
	}

	public string Item
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public NameValueCollection() { }

	protected NameValueCollection(SerializationInfo info, StreamingContext context) { }

	internal NameValueCollection(DBNull dummy) { }

	public NameValueCollection(int capacity) { }

	public NameValueCollection(int capacity, IEqualityComparer equalityComparer) { }

	public virtual void Add(string name, string value) { }

	public virtual string Get(string name) { }

	public virtual string Get(int index) { }

	public virtual string[] get_AllKeys() { }

	public string get_Item(int index) { }

	public string get_Item(string name) { }

	private static string GetAsOneString(ArrayList list) { }

	private static string[] GetAsStringArray(ArrayList list) { }

	public virtual string GetKey(int index) { }

	public virtual string[] GetValues(int index) { }

	public virtual string[] GetValues(string name) { }

	protected void InvalidateCachedArrays() { }

	public virtual void Remove(string name) { }

	public virtual void Set(string name, string value) { }

	public void set_Item(string name, string value) { }

}

namespace System.Collections.Specialized;

[DefaultMember("Item")]
public class StringDictionary : IEnumerable
{
	internal Hashtable contents; //Field offset: 0x10

	public virtual int Count
	{
		 get { } //Length: 42
	}

	public virtual string Item
	{
		 get { } //Length: 184
		 set { } //Length: 157
	}

	public virtual ICollection Keys
	{
		 get { } //Length: 42
	}

	public virtual ICollection Values
	{
		 get { } //Length: 42
	}

	public StringDictionary() { }

	public virtual void Add(string key, string value) { }

	internal IDictionary<string, string> AsGenericDictionary() { }

	public virtual void Clear() { }

	public virtual bool ContainsKey(string key) { }

	public virtual bool ContainsValue(string value) { }

	public virtual int get_Count() { }

	public virtual string get_Item(string key) { }

	public virtual ICollection get_Keys() { }

	public virtual ICollection get_Values() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual void Remove(string key) { }

	public virtual void set_Item(string key, string value) { }

}

namespace System.Configuration;

[DefaultMember("Item")]
public class SettingsPropertyValueCollection : ICollection, IEnumerable, ICloneable
{

	public int Count
	{
		 get { } //Length: 44
	}

	public bool IsSynchronized
	{
		 get { } //Length: 44
	}

	public SettingsPropertyValue Item
	{
		 get { } //Length: 44
	}

	public object SyncRoot
	{
		 get { } //Length: 44
	}

	public SettingsPropertyValueCollection() { }

	public void Add(SettingsPropertyValue property) { }

	public void Clear() { }

	public object Clone() { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public SettingsPropertyValue get_Item(string name) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	public void Remove(string name) { }

	public void SetReadOnly() { }

}

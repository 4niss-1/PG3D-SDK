namespace System.Security.Cryptography;

[DefaultMember("Item")]
public sealed class OidCollection : ICollection, IEnumerable
{
	private readonly List<Oid> _list; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 60
	}

	public bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public Oid Item
	{
		 get { } //Length: 81
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	public OidCollection() { }

	public int Add(Oid oid) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public Oid get_Item(int index) { }

	public object get_SyncRoot() { }

	public OidEnumerator GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

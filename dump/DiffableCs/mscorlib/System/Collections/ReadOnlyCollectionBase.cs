namespace System.Collections;

public abstract class ReadOnlyCollectionBase : ICollection, IEnumerable
{
	private ArrayList _list; //Field offset: 0x10

	public virtual int Count
	{
		 get { } //Length: 48
	}

	protected ArrayList InnerList
	{
		 get { } //Length: 161
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 48
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 48
	}

	protected ReadOnlyCollectionBase() { }

	public virtual int get_Count() { }

	protected ArrayList get_InnerList() { }

	public virtual IEnumerator GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

}

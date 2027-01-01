namespace System.ComponentModel;

[DefaultMember("Item")]
public class ListSortDescriptionCollection : IList, ICollection, IEnumerable
{
	private ArrayList _sorts; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 42
	}

	public ListSortDescription Item
	{
		 get { } //Length: 152
		 set { } //Length: 78
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 4
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 3
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 3
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 152
		 set { } //Length: 78
	}

	public ListSortDescriptionCollection() { }

	public ListSortDescriptionCollection(ListSortDescription[] sorts) { }

	public bool Contains(object value) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public ListSortDescription get_Item(int index) { }

	public int IndexOf(object value) { }

	public void set_Item(int index, ListSortDescription value) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

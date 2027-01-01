namespace System.Diagnostics;

[DefaultMember("Item")]
public class TraceListenerCollection : IList, ICollection, IEnumerable
{
	private ArrayList list; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 42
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
		 get { } //Length: 42
		 set { } //Length: 272
	}

	internal TraceListenerCollection() { }

	public int Add(TraceListener listener) { }

	public void Clear() { }

	public int get_Count() { }

	public IEnumerator GetEnumerator() { }

	internal void InitializeListener(TraceListener listener) { }

	public void RemoveAt(int index) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private int System.Collections.IList.Add(object value) { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

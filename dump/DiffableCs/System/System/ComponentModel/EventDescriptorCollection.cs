namespace System.ComponentModel;

[DefaultMember("Item")]
public class EventDescriptorCollection : ICollection, IEnumerable, IList
{
	private class ArraySubsetEnumerator : IEnumerator
	{
		private readonly Array _array; //Field offset: 0x10
		private readonly int _total; //Field offset: 0x18
		private int _current; //Field offset: 0x1C

		public object Current
		{
			 get { } //Length: 108
		}

		public ArraySubsetEnumerator(Array array, int count) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	public static readonly EventDescriptorCollection Empty; //Field offset: 0x0
	private EventDescriptor[] _events; //Field offset: 0x10
	private string[] _namedSort; //Field offset: 0x18
	private readonly IComparer _comparer; //Field offset: 0x20
	private bool _eventsOwned; //Field offset: 0x28
	private bool _needSort; //Field offset: 0x29
	private readonly bool _readOnly; //Field offset: 0x2A
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x2C

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public virtual EventDescriptor Item
	{
		 get { } //Length: 126
	}

	public virtual EventDescriptor Item
	{
		 get { } //Length: 23
	}

	private int System.Collections.ICollection.Count
	{
		 get { } //Length: 4
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 3
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 5
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 5
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 20
		 set { } //Length: 421
	}

	private static EventDescriptorCollection() { }

	private EventDescriptorCollection(EventDescriptor[] events, int eventCount, string[] namedSort, IComparer comparer) { }

	public EventDescriptorCollection(EventDescriptor[] events) { }

	public EventDescriptorCollection(EventDescriptor[] events, bool readOnly) { }

	public int Add(EventDescriptor value) { }

	public void Clear() { }

	public bool Contains(EventDescriptor value) { }

	private void EnsureEventsOwned() { }

	private void EnsureSize(int sizeNeeded) { }

	public virtual EventDescriptor Find(string name, bool ignoreCase) { }

	[CompilerGenerated]
	public int get_Count() { }

	public virtual EventDescriptor get_Item(int index) { }

	public virtual EventDescriptor get_Item(string name) { }

	public IEnumerator GetEnumerator() { }

	public int IndexOf(EventDescriptor value) { }

	public void Insert(int index, EventDescriptor value) { }

	protected void InternalSort(IComparer sorter) { }

	protected void InternalSort(string[] names) { }

	public void Remove(EventDescriptor value) { }

	public void RemoveAt(int index) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	public virtual EventDescriptorCollection Sort(IComparer comparer) { }

	public virtual EventDescriptorCollection Sort(string[] names, IComparer comparer) { }

	public virtual EventDescriptorCollection Sort() { }

	public virtual EventDescriptorCollection Sort(string[] names) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private int System.Collections.ICollection.get_Count() { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

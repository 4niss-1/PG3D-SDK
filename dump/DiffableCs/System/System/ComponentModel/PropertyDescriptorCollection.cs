namespace System.ComponentModel;

[DefaultMember("Item")]
public class PropertyDescriptorCollection : ICollection, IEnumerable, IList, IDictionary
{
	private class PropertyDescriptorEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private PropertyDescriptorCollection _owner; //Field offset: 0x10
		private int _index; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 165
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 117
		}

		public object Key
		{
			 get { } //Length: 75
		}

		public object Value
		{
			 get { } //Length: 75
		}

		public PropertyDescriptorEnumerator(PropertyDescriptorCollection owner) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	public static readonly PropertyDescriptorCollection Empty; //Field offset: 0x0
	private IDictionary _cachedFoundProperties; //Field offset: 0x10
	private bool _cachedIgnoreCase; //Field offset: 0x18
	private PropertyDescriptor[] _properties; //Field offset: 0x20
	private readonly string[] _namedSort; //Field offset: 0x28
	private readonly IComparer _comparer; //Field offset: 0x30
	private bool _propsOwned; //Field offset: 0x38
	private bool _needSort; //Field offset: 0x39
	private bool _readOnly; //Field offset: 0x3A
	private readonly object _internalSyncObject; //Field offset: 0x40
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x48

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public virtual PropertyDescriptor Item
	{
		 get { } //Length: 126
	}

	public virtual PropertyDescriptor Item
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

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 5
	}

	private bool System.Collections.IDictionary.IsReadOnly
	{
		 get { } //Length: 5
	}

	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 89
		 set { } //Length: 1091
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 202
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 201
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
		 set { } //Length: 558
	}

	private static PropertyDescriptorCollection() { }

	private PropertyDescriptorCollection(PropertyDescriptor[] properties, int propCount, string[] namedSort, IComparer comparer) { }

	public PropertyDescriptorCollection(PropertyDescriptor[] properties) { }

	public PropertyDescriptorCollection(PropertyDescriptor[] properties, bool readOnly) { }

	public int Add(PropertyDescriptor value) { }

	public void Clear() { }

	public bool Contains(PropertyDescriptor value) { }

	public void CopyTo(Array array, int index) { }

	private void EnsurePropsOwned() { }

	private void EnsureSize(int sizeNeeded) { }

	public virtual PropertyDescriptor Find(string name, bool ignoreCase) { }

	[CompilerGenerated]
	public int get_Count() { }

	public virtual PropertyDescriptor get_Item(int index) { }

	public virtual PropertyDescriptor get_Item(string name) { }

	public virtual IEnumerator GetEnumerator() { }

	public int IndexOf(PropertyDescriptor value) { }

	public void Insert(int index, PropertyDescriptor value) { }

	protected void InternalSort(string[] names) { }

	protected void InternalSort(IComparer sorter) { }

	public void Remove(PropertyDescriptor value) { }

	public void RemoveAt(int index) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	public virtual PropertyDescriptorCollection Sort() { }

	public virtual PropertyDescriptorCollection Sort(string[] names) { }

	public virtual PropertyDescriptorCollection Sort(string[] names, IComparer comparer) { }

	public virtual PropertyDescriptorCollection Sort(IComparer comparer) { }

	private int System.Collections.ICollection.get_Count() { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private void System.Collections.IDictionary.Add(object key, object value) { }

	private void System.Collections.IDictionary.Clear() { }

	private bool System.Collections.IDictionary.Contains(object key) { }

	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	private object System.Collections.IDictionary.get_Item(object key) { }

	private ICollection System.Collections.IDictionary.get_Keys() { }

	private ICollection System.Collections.IDictionary.get_Values() { }

	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	private void System.Collections.IDictionary.Remove(object key) { }

	private void System.Collections.IDictionary.set_Item(object key, object value) { }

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

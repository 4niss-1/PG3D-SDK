namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
public abstract class JContainer : JToken, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable, ITypedList, IBindingList, ICollection, IList, INotifyCollectionChanged
{
	[Nullable(2)]
	internal ListChangedEventHandler _listChanged; //Field offset: 0x30
	[Nullable(2)]
	internal AddingNewEventHandler _addingNew; //Field offset: 0x38
	[Nullable(2)]
	internal NotifyCollectionChangedEventHandler _collectionChanged; //Field offset: 0x40
	[Nullable(2)]
	private object _syncRoot; //Field offset: 0x48
	private bool _busy; //Field offset: 0x50

	[Nullable(2)]
	public event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[NullableContext(2)]
		 add { } //Length: 159
		[NullableContext(2)]
		 remove { } //Length: 159
	}

	public event ListChangedEventHandler ListChanged
	{
		 add { } //Length: 159
		 remove { } //Length: 159
	}

	protected abstract IList<JToken> ChildrenTokens
	{
		 get { } //Length: 0
	}

	public int Count
	{
		 get { } //Length: 91
	}

	[Nullable(2)]
	public override JToken First
	{
		[NullableContext(2)]
		 get { } //Length: 138
	}

	public override bool HasValues
	{
		 get { } //Length: 97
	}

	[Nullable(2)]
	public override JToken Last
	{
		[NullableContext(2)]
		 get { } //Length: 139
	}

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Item
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 107
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 3
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 3
	}

	[Nullable(2)]
	private object System.Collections.IList.Item
	{
		[NullableContext(2)]
		 get { } //Length: 20
		[NullableContext(2)]
		 set { } //Length: 67
	}

	private bool System.ComponentModel.IBindingList.AllowEdit
	{
		 get { } //Length: 3
	}

	private bool System.ComponentModel.IBindingList.AllowNew
	{
		 get { } //Length: 3
	}

	private bool System.ComponentModel.IBindingList.AllowRemove
	{
		 get { } //Length: 3
	}

	private bool System.ComponentModel.IBindingList.IsSorted
	{
		 get { } //Length: 3
	}

	private ListSortDirection System.ComponentModel.IBindingList.SortDirection
	{
		 get { } //Length: 3
	}

	[Nullable(2)]
	private PropertyDescriptor System.ComponentModel.IBindingList.SortProperty
	{
		[NullableContext(2)]
		 get { } //Length: 3
	}

	private bool System.ComponentModel.IBindingList.SupportsChangeNotification
	{
		 get { } //Length: 3
	}

	private bool System.ComponentModel.IBindingList.SupportsSearching
	{
		 get { } //Length: 3
	}

	private bool System.ComponentModel.IBindingList.SupportsSorting
	{
		 get { } //Length: 3
	}

	internal JContainer() { }

	internal JContainer(JContainer other, JsonCloneSettings settings) { }

	[NullableContext(2)]
	public virtual void Add(object content) { }

	[NullableContext(2)]
	public void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	public void add_ListChanged(ListChangedEventHandler value) { }

	internal void AddAndSkipParentCheck(JToken token) { }

	internal void CheckReentrancy() { }

	public override JEnumerable<JToken> Children() { }

	internal virtual void ClearItems() { }

	[NullableContext(2)]
	internal virtual bool ContainsItem(JToken item) { }

	internal bool ContentsEqual(JContainer container) { }

	internal int ContentsHashCode() { }

	internal virtual void CopyItemsTo(Array array, int arrayIndex) { }

	internal static JToken CreateFromContent(object content) { }

	internal JToken EnsureParentToken(JToken item, bool skipParentCheck, bool copyAnnotations) { }

	[NullableContext(2)]
	private JToken EnsureValue(object value) { }

	protected abstract IList<JToken> get_ChildrenTokens() { }

	public int get_Count() { }

	[NullableContext(2)]
	public override JToken get_First() { }

	public override bool get_HasValues() { }

	[NullableContext(2)]
	public override JToken get_Last() { }

	internal virtual JToken GetItem(int index) { }

	[NullableContext(2)]
	internal abstract int IndexOfItem(JToken item) { }

	[NullableContext(2)]
	internal virtual bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	[NullableContext(2)]
	internal bool IsMultiContent(object content) { }

	internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue) { }

	[NullableContext(2)]
	public void Merge(object content, JsonMergeSettings settings) { }

	internal static void MergeEnumerableContent(JContainer target, IEnumerable content, JsonMergeSettings settings) { }

	internal abstract void MergeItem(object content, JsonMergeSettings settings) { }

	protected virtual void OnAddingNew(AddingNewEventArgs e) { }

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	protected virtual void OnListChanged(ListChangedEventArgs e) { }

	internal void ReadContentFrom(JsonReader r, JsonLoadSettings settings) { }

	[NullableContext(2)]
	private static JProperty ReadProperty(JsonReader r, JsonLoadSettings settings, IJsonLineInfo lineInfo, JContainer parent) { }

	internal void ReadTokenFrom(JsonReader reader, JsonLoadSettings options) { }

	[NullableContext(2)]
	public void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	public void remove_ListChanged(ListChangedEventHandler value) { }

	public void RemoveAll() { }

	[NullableContext(2)]
	internal virtual bool RemoveItem(JToken item) { }

	internal virtual void RemoveItemAt(int index) { }

	internal virtual void ReplaceItem(JToken existing, JToken replacement) { }

	[NullableContext(2)]
	internal virtual void SetItem(int index, JToken item) { }

	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Add(JToken item) { }

	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Clear() { }

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Contains(JToken item) { }

	private void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.CopyTo(JToken[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Remove(JToken item) { }

	private JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.get_Item(int index) { }

	private int System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.IndexOf(JToken item) { }

	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Insert(int index, JToken item) { }

	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.set_Item(int index, JToken value) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	[NullableContext(2)]
	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	[NullableContext(2)]
	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	[NullableContext(2)]
	private object System.Collections.IList.get_Item(int index) { }

	[NullableContext(2)]
	private int System.Collections.IList.IndexOf(object value) { }

	[NullableContext(2)]
	private void System.Collections.IList.Insert(int index, object value) { }

	[NullableContext(2)]
	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	[NullableContext(2)]
	private void System.Collections.IList.set_Item(int index, object value) { }

	private void System.ComponentModel.IBindingList.AddIndex(PropertyDescriptor property) { }

	private object System.ComponentModel.IBindingList.AddNew() { }

	private void System.ComponentModel.IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction) { }

	private int System.ComponentModel.IBindingList.Find(PropertyDescriptor property, object key) { }

	private bool System.ComponentModel.IBindingList.get_AllowEdit() { }

	private bool System.ComponentModel.IBindingList.get_AllowNew() { }

	private bool System.ComponentModel.IBindingList.get_AllowRemove() { }

	private bool System.ComponentModel.IBindingList.get_IsSorted() { }

	private ListSortDirection System.ComponentModel.IBindingList.get_SortDirection() { }

	[NullableContext(2)]
	private PropertyDescriptor System.ComponentModel.IBindingList.get_SortProperty() { }

	private bool System.ComponentModel.IBindingList.get_SupportsChangeNotification() { }

	private bool System.ComponentModel.IBindingList.get_SupportsSearching() { }

	private bool System.ComponentModel.IBindingList.get_SupportsSorting() { }

	private void System.ComponentModel.IBindingList.RemoveIndex(PropertyDescriptor property) { }

	private void System.ComponentModel.IBindingList.RemoveSort() { }

	private PropertyDescriptorCollection System.ComponentModel.ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors) { }

	private string System.ComponentModel.ITypedList.GetListName(PropertyDescriptor[] listAccessors) { }

	[NullableContext(2)]
	internal bool TryAdd(object content) { }

	[NullableContext(2)]
	internal bool TryAddInternal(int index, object content, bool skipParentCheck, bool copyAnnotations) { }

	private void ValidateContent(object content) { }

	internal virtual void ValidateToken(JToken o, JToken existing) { }

}

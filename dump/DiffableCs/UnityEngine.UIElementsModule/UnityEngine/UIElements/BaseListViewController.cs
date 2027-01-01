namespace UnityEngine.UIElements;

public abstract class BaseListViewController : CollectionViewController
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action itemsSourceSizeChanged; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<IEnumerable<int>> itemsAdded; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<IEnumerable<int>> itemsRemoved; //Field offset: 0x40

	public event Action<IEnumerable<int>> itemsAdded
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<IEnumerable<int>> itemsRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action itemsSourceSizeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	protected BaseListView baseListView
	{
		 get { } //Length: 114
	}

	protected BaseListViewController() { }

	[CompilerGenerated]
	internal static bool <AddItems>g__IsGenericList|19_0(Type t) { }

	[CompilerGenerated]
	public void add_itemsAdded(Action<IEnumerable<int>> value) { }

	[CompilerGenerated]
	public void add_itemsRemoved(Action<IEnumerable<int>> value) { }

	[CompilerGenerated]
	public void add_itemsSourceSizeChanged(Action value) { }

	public virtual void AddItems(int itemCount) { }

	private static Array AddToArray(Array source, int itemCount) { }

	public virtual void ClearItems() { }

	private void EnsureItemSourceCanBeResized() { }

	protected BaseListView get_baseListView() { }

	internal override void InvokeBindItem(ReusableCollectionItem reusableItem, int index) { }

	internal override void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	public virtual void Move(int index, int newIndex) { }

	public virtual bool NeedsDragHandle(int index) { }

	internal void PostInitRegistration(ReusableListViewItem listItem) { }

	protected void RaiseItemsAdded(IEnumerable<int> indices) { }

	protected void RaiseItemsRemoved(IEnumerable<int> indices) { }

	protected void RaiseOnSizeChanged() { }

	[CompilerGenerated]
	public void remove_itemsAdded(Action<IEnumerable<int>> value) { }

	[CompilerGenerated]
	public void remove_itemsRemoved(Action<IEnumerable<int>> value) { }

	[CompilerGenerated]
	public void remove_itemsSourceSizeChanged(Action value) { }

	private static Array RemoveFromArray(Array source, List<int> indicesToRemove) { }

	public virtual void RemoveItem(int index) { }

	internal virtual void RemoveItems(int itemCount) { }

	public virtual void RemoveItems(List<int> indices) { }

	internal override void SetBindingContext(ReusableCollectionItem reusableItem, int index) { }

	private void Swap(int lhs, int rhs) { }

}

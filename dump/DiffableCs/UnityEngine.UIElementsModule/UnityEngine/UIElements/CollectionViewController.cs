namespace UnityEngine.UIElements;

public abstract class CollectionViewController : IDisposable
{
	private BaseVerticalCollectionView m_View; //Field offset: 0x10
	private IList m_ItemsSource; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action itemsSourceChanged; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<int, int> itemIndexChanged; //Field offset: 0x28

	public event Action<int, int> itemIndexChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action itemsSourceChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public virtual IList itemsSource
	{
		 get { } //Length: 5
		 set { } //Length: 162
	}

	protected BaseVerticalCollectionView view
	{
		 get { } //Length: 5
	}

	protected CollectionViewController() { }

	[CompilerGenerated]
	public void add_itemIndexChanged(Action<int, int> value) { }

	[CompilerGenerated]
	public void add_itemsSourceChanged(Action value) { }

	protected abstract void BindItem(VisualElement element, int index) { }

	protected abstract void DestroyItem(VisualElement element) { }

	public virtual void Dispose() { }

	public virtual IList get_itemsSource() { }

	protected BaseVerticalCollectionView get_view() { }

	public virtual int GetIdForIndex(int index) { }

	public virtual int GetIndexForId(int id) { }

	public virtual object GetItemForIndex(int index) { }

	public virtual int GetItemsCount() { }

	internal virtual int GetItemsMinCount() { }

	internal virtual void InvokeBindItem(ReusableCollectionItem reusableItem, int index) { }

	internal virtual void InvokeDestroyItem(ReusableCollectionItem reusableItem) { }

	internal virtual void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	internal virtual void InvokeUnbindItem(ReusableCollectionItem reusableItem, int index) { }

	protected abstract VisualElement MakeItem() { }

	protected virtual void PrepareView() { }

	internal virtual void PreRefresh() { }

	protected void RaiseItemIndexChanged(int srcIndex, int dstIndex) { }

	protected void RaiseItemsSourceChanged() { }

	[CompilerGenerated]
	public void remove_itemIndexChanged(Action<int, int> value) { }

	[CompilerGenerated]
	public void remove_itemsSourceChanged(Action value) { }

	public virtual void set_itemsSource(IList value) { }

	internal virtual void SetBindingContext(ReusableCollectionItem reusableItem, int index) { }

	private protected void SetHierarchyViewModelWithoutNotify(HierarchyViewModel source) { }

	public void SetView(BaseVerticalCollectionView collectionView) { }

	protected abstract void UnbindItem(VisualElement element, int index) { }

}

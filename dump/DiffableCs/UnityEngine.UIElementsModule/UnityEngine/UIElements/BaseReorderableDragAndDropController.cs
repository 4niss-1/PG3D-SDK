namespace UnityEngine.UIElements;

internal abstract class BaseReorderableDragAndDropController : ICollectionDragAndDropController, IDragAndDropController<IListDragAndDropArgs>, IReorderable
{
	protected readonly BaseVerticalCollectionView m_View; //Field offset: 0x10
	protected List<int> m_SortedSelectedIds; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <enableReordering>k__BackingField; //Field offset: 0x20

	public virtual bool enableReordering
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected BaseReorderableDragAndDropController(BaseVerticalCollectionView view) { }

	public virtual bool CanDrop() { }

	public virtual bool CanStartDrag(IEnumerable<int> itemIds) { }

	protected virtual int CompareId(int id1, int id2) { }

	public virtual void DragCleanup() { }

	[CompilerGenerated]
	public virtual bool get_enableReordering() { }

	public IEnumerable<int> GetSortedSelectedIds() { }

	public virtual void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition) { }

	public abstract DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args) { }

	public virtual void OnDrop(IListDragAndDropArgs args) { }

	[CompilerGenerated]
	public virtual void set_enableReordering(bool value) { }

	public virtual StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIds, bool skipText = false) { }

}

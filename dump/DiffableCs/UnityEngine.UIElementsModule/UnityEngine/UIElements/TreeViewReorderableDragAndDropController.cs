namespace UnityEngine.UIElements;

internal class TreeViewReorderableDragAndDropController : BaseReorderableDragAndDropController
{
	protected class DropData
	{
		public int[] expandedIdsBeforeDrag; //Field offset: 0x10
		public int[] draggedIds; //Field offset: 0x18
		public int lastItemId; //Field offset: 0x20
		public float expandItemBeginTimerMs; //Field offset: 0x24
		public Vector2 expandItemBeginPosition; //Field offset: 0x28

		public DropData() { }

	}

	protected DropData m_DropData; //Field offset: 0x28
	protected readonly BaseTreeView m_TreeView; //Field offset: 0x30
	private IVisualElementScheduledItem m_ExpandDropItemScheduledItem; //Field offset: 0x38
	private Action m_ExpandDropItemCallback; //Field offset: 0x40

	public TreeViewReorderableDragAndDropController(BaseTreeView view) { }

	public override bool CanDrop() { }

	protected override int CompareId(int id1, int id2) { }

	private void DelayExpandDropItem() { }

	public override void DragCleanup() { }

	private void ExpandDropItem() { }

	public override void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition) { }

	public override DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args) { }

	public override void OnDrop(IListDragAndDropArgs args) { }

	private void RestoreExpanded(List<int> ids) { }

	public override StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIds, bool skipText = false) { }

}

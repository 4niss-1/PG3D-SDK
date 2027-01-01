namespace UnityEngine.UIElements;

internal class ListViewReorderableDragAndDropController : BaseReorderableDragAndDropController
{
	protected readonly BaseListView m_ListView; //Field offset: 0x28

	public ListViewReorderableDragAndDropController(BaseListView view) { }

	public override DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args) { }

	public override void OnDrop(IListDragAndDropArgs args) { }

}

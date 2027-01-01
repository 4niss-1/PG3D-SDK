namespace UnityEngine.UIElements;

public abstract class MultiColumnTreeViewController : BaseTreeViewController
{
	private MultiColumnController m_ColumnController; //Field offset: 0x68

	public MultiColumnController columnController
	{
		 get { } //Length: 5
	}

	protected MultiColumnTreeViewController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns) { }

	protected override void BindItem(VisualElement element, int index) { }

	protected override void DestroyItem(VisualElement element) { }

	public override void Dispose() { }

	public MultiColumnController get_columnController() { }

	public override int GetIdForIndex(int index) { }

	public override int GetIndexForId(int id) { }

	public override object GetItemForIndex(int index) { }

	internal override void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	protected override VisualElement MakeItem() { }

	protected override void PrepareView() { }

	internal override void PreRefresh() { }

	protected override void UnbindItem(VisualElement element, int index) { }

}

namespace UnityEngine.UIElements;

public class DefaultMultiColumnTreeViewController`1 : MultiColumnTreeViewController
{
	private TreeDataController<T> m_TreeDataController; //Field offset: 0x0

	public override IList itemsSource
	{
		 get { } //Length: 25
		 set { } //Length: 275
	}

	private TreeDataController<T> treeDataController
	{
		 get { } //Length: 131
	}

	public DefaultMultiColumnTreeViewController`1(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns) { }

	[CompilerGenerated]
	private HierarchyNode <SetRootItems>b__7_0(HierarchyNode node) { }

	[CompilerGenerated]
	private void <SetRootItems>b__7_1(int id, HierarchyNode node) { }

	public override IList get_itemsSource() { }

	private TreeDataController<T> get_treeDataController() { }

	public override object GetItemForIndex(int index) { }

	public override void set_itemsSource(IList value) { }

	public void SetRootItems(IList<TreeViewItemData<T>> items) { }

}

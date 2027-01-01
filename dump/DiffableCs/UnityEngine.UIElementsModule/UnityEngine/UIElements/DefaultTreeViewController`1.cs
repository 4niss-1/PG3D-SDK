namespace UnityEngine.UIElements;

public class DefaultTreeViewController`1 : TreeViewController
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

	public DefaultTreeViewController`1() { }

	[CompilerGenerated]
	private HierarchyNode <SetRootItems>b__6_0(HierarchyNode node) { }

	[CompilerGenerated]
	private void <SetRootItems>b__6_1(int id, HierarchyNode node) { }

	public override IList get_itemsSource() { }

	private TreeDataController<T> get_treeDataController() { }

	public override object GetItemForIndex(int index) { }

	public override void set_itemsSource(IList value) { }

	public void SetRootItems(IList<TreeViewItemData<T>> items) { }

}

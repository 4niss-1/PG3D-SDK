namespace UnityEngine.UIElements;

internal sealed class TreeDataController`1
{
	private Dictionary<HierarchyNode, TreeViewItemData<T>> m_NodeToItemDataDictionary; //Field offset: 0x0
	private Stack<IEnumerator<TreeViewItemData<T>>> m_ItemStack; //Field offset: 0x0
	private Stack<HierarchyNode> m_NodeStack; //Field offset: 0x0

	public TreeDataController`1() { }

	internal void ClearNodeToDataDictionary() { }

	internal void ConvertTreeViewItemDataToHierarchy(IEnumerable<TreeViewItemData<T>> list, Func<HierarchyNode, HierarchyNode> createNode, Action<int, HierarchyNode> updateDictionary) { }

	public T GetDataForNode(HierarchyNode node) { }

	internal void UpdateNodeToDataDictionary(HierarchyNode node, TreeViewItemData<T> item) { }

}

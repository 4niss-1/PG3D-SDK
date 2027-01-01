namespace Unity.Hierarchy;

public interface IHierarchyProperty`1
{

	public T GetValue(in HierarchyNode node) { }

	public void SetValue(in HierarchyNode node, T value) { }

}

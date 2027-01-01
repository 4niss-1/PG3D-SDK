namespace Unity.Hierarchy;

[IsReadOnly]
public struct HierarchyPropertyUnmanaged`1 : IEquatable<HierarchyPropertyUnmanaged<T>>, IHierarchyProperty<T>
{
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x0
	internal readonly HierarchyPropertyId m_Property; //Field offset: 0x0

	internal HierarchyPropertyUnmanaged`1(Hierarchy hierarchy, in HierarchyPropertyId property) { }

	[ExcludeFromDocs]
	public bool Equals(HierarchyPropertyUnmanaged<T> other) { }

	[ExcludeFromDocs]
	public override bool Equals(object obj) { }

	[ExcludeFromDocs]
	public override int GetHashCode() { }

	public T GetValue(in HierarchyNode node) { }

	public void SetValue(in HierarchyNode node, T value) { }

	[ExcludeFromDocs]
	public override string ToString() { }

	private T Unity.Hierarchy.IHierarchyProperty<T>.GetValue(in HierarchyNode node) { }

	private void Unity.Hierarchy.IHierarchyProperty<T>.SetValue(in HierarchyNode node, T value) { }

}

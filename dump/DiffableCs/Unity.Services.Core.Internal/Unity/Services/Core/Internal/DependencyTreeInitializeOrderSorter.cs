namespace Unity.Services.Core.Internal;

internal struct DependencyTreeInitializeOrderSorter
{
	private enum ExplorationMark
	{
		None = 0,
		Viewed = 1,
		Sorted = 2,
	}

	public readonly DependencyTree Tree; //Field offset: 0x0
	public readonly ICollection<int> Target; //Field offset: 0x8
	private Dictionary<int, ExplorationMark> m_PackageTypeHashExplorationHistory; //Field offset: 0x10

	public DependencyTreeInitializeOrderSorter(DependencyTree tree, ICollection<int> target) { }

	private IEnumerable<int> GetDependencyTypeHashesFor(int packageTypeHash) { }

	private IReadOnlyCollection<int> GetPackageTypeHashes() { }

	private int GetPackageTypeHashFor(int componentTypeHash) { }

	private void MarkPackage(int packageTypeHash, ExplorationMark mark) { }

	private void RemoveUnprovidedOptionalDependencies(IList<int> dependencyTypeHashes) { }

	private void RemoveUnprovidedOptionalDependenciesFromTree() { }

	public void SortRegisteredPackagesIntoTarget() { }

	private void SortTreeThrough(int packageTypeHash) { }

	private void SortTreeThrough(IEnumerable<int> dependencyTypeHashes) { }

}

namespace Unity.Services.Core.Internal;

internal class DependencyTree
{
	public readonly Dictionary<int, IInitializablePackage> PackageTypeHashToInstance; //Field offset: 0x10
	public readonly Dictionary<int, int> ComponentTypeHashToPackageTypeHash; //Field offset: 0x18
	public readonly Dictionary<int, List<int>> PackageTypeHashToComponentTypeHashDependencies; //Field offset: 0x20
	public readonly Dictionary<int, IServiceComponent> ComponentTypeHashToInstance; //Field offset: 0x28

	internal DependencyTree() { }

	internal DependencyTree(Dictionary<int, IInitializablePackage> packageToInstance, Dictionary<int, int> componentToPackage, Dictionary<int, List<int>> packageToComponentDependencies, Dictionary<int, IServiceComponent> componentToInstance) { }

}

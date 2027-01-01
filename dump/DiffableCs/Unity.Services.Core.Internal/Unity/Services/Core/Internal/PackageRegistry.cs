namespace Unity.Services.Core.Internal;

internal class PackageRegistry : IPackageRegistry
{
	[CompilerGenerated]
	private DependencyTree <Tree>k__BackingField; //Field offset: 0x10

	public DependencyTree Tree
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PackageRegistry(DependencyTree tree) { }

	private void AddComponentDependencyToPackage(int componentTypeHash, int packageTypeHash) { }

	[CompilerGenerated]
	public DependencyTree get_Tree() { }

	public void RegisterDependency(int packageTypeHash) { }

	public void RegisterOptionalDependency(int packageTypeHash) { }

	public CoreRegistration RegisterPackage(TPackage package) { }

	public void RegisterProvision(int packageTypeHash) { }

	[CompilerGenerated]
	public void set_Tree(DependencyTree value) { }

}

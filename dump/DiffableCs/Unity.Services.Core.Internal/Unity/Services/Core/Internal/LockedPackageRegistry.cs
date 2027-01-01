namespace Unity.Services.Core.Internal;

internal class LockedPackageRegistry : IPackageRegistry
{
	[CompilerGenerated]
	private readonly IPackageRegistry <Registry>k__BackingField; //Field offset: 0x10

	[NotNull]
	internal IPackageRegistry Registry
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DependencyTree Tree
	{
		 get { } //Length: 70
	}

	public LockedPackageRegistry(IPackageRegistry registryToLock) { }

	[CompilerGenerated]
	internal IPackageRegistry get_Registry() { }

	public DependencyTree get_Tree() { }

	public void RegisterDependency(int packageTypeHash) { }

	public void RegisterOptionalDependency(int packageTypeHash) { }

	public CoreRegistration RegisterPackage(TPackage package) { }

	public void RegisterProvision(int packageTypeHash) { }

}

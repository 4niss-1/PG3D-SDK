namespace Unity.Services.Core.Internal;

internal class LockedComponentRegistry : IComponentRegistry
{
	[CompilerGenerated]
	private readonly IComponentRegistry <Registry>k__BackingField; //Field offset: 0x10

	[NotNull]
	internal IComponentRegistry Registry
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LockedComponentRegistry(IComponentRegistry registryToLock) { }

	[CompilerGenerated]
	internal IComponentRegistry get_Registry() { }

	public TComponent GetServiceComponent() { }

	public void RegisterServiceComponent(TComponent component) { }

	public void ResetProvidedComponents(IDictionary<int, IServiceComponent> componentTypeHashToInstance) { }

}

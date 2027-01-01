namespace Unity.Services.Core.Internal;

internal class ComponentRegistry : IComponentRegistry
{
	[CompilerGenerated]
	private readonly Dictionary<int, IServiceComponent> <ComponentTypeHashToInstance>k__BackingField; //Field offset: 0x10

	[NotNull]
	internal Dictionary<int, IServiceComponent> ComponentTypeHashToInstance
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ComponentRegistry() { }

	[CompilerGenerated]
	internal Dictionary<int, IServiceComponent> get_ComponentTypeHashToInstance() { }

	public TComponent GetServiceComponent() { }

	private bool IsComponentTypeRegistered(int componentTypeHash) { }

	public void RegisterServiceComponent(TComponent component) { }

	public void ResetProvidedComponents(IDictionary<int, IServiceComponent> componentTypeHashToInstance) { }

}

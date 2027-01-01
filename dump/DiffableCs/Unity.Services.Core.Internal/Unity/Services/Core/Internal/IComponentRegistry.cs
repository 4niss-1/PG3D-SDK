namespace Unity.Services.Core.Internal;

internal interface IComponentRegistry
{

	public TComponent GetServiceComponent() { }

	public void RegisterServiceComponent(TComponent component) { }

	public void ResetProvidedComponents(IDictionary<int, IServiceComponent> componentTypeHashToInstance) { }

}

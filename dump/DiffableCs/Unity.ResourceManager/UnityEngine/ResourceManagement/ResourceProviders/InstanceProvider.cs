namespace UnityEngine.ResourceManagement.ResourceProviders;

public class InstanceProvider : IInstanceProvider
{
	private Dictionary<GameObject, AsyncOperationHandle<GameObject>> m_InstanceObjectToPrefabHandle; //Field offset: 0x10

	public InstanceProvider() { }

	public GameObject ProvideInstance(ResourceManager resourceManager, AsyncOperationHandle<GameObject> prefabHandle, InstantiationParameters instantiateParameters) { }

	public void ReleaseInstance(ResourceManager resourceManager, GameObject instance) { }

}

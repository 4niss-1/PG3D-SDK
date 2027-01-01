namespace UnityEngine.ResourceManagement.ResourceProviders;

public class SceneProvider : ISceneProvider2, ISceneProvider
{
	private class SceneOp : IUpdateReceiver
	{
		private bool m_ActivateOnLoad; //Field offset: 0xA0
		private SceneInstance m_Inst; //Field offset: 0xA8
		private IResourceLocation m_Location; //Field offset: 0xB8
		private LoadSceneParameters m_LoadSceneParameters; //Field offset: 0xC0
		private SceneReleaseMode m_ReleaseMode; //Field offset: 0xC8
		private int m_Priority; //Field offset: 0xCC
		private AsyncOperationHandle<IList<AsyncOperationHandle>> m_DepOp; //Field offset: 0xD0
		private ResourceManager m_ResourceManager; //Field offset: 0xE8
		private ISceneProvider2 m_provider; //Field offset: 0xF0

		protected override string DebugName
		{
			 get { } //Length: 247
		}

		protected override float Progress
		{
			 get { } //Length: 184
		}

		public SceneOp(ResourceManager rm, ISceneProvider2 provider) { }

		protected override void Destroy() { }

		protected override void Execute() { }

		protected override string get_DebugName() { }

		protected override float get_Progress() { }

		public override void GetDependencies(List<AsyncOperationHandle> deps) { }

		internal override DownloadStatus GetDownloadStatus(HashSet<object> visited) { }

		public void Init(IResourceLocation location, LoadSceneMode loadSceneMode, bool activateOnLoad, int priority, AsyncOperationHandle<IList<AsyncOperationHandle>> depOp) { }

		public void Init(IResourceLocation location, LoadSceneParameters loadSceneParameters, SceneReleaseMode releaseMode, bool activateOnLoad, int priority, AsyncOperationHandle<IList<AsyncOperationHandle>> depOp) { }

		private AsyncOperation InternalLoad(string path, bool loadingFromBundle, LoadSceneParameters loadSceneParameters) { }

		internal SceneInstance InternalLoadScene(IResourceLocation location, bool loadingFromBundle, LoadSceneParameters loadSceneParameters, bool activateOnLoad, int priority) { }

		protected override bool InvokeWaitForCompletion() { }

		private void UnityEngine.ResourceManagement.IUpdateReceiver.Update(float unscaledDeltaTime) { }

	}

	private class UnloadSceneOp
	{
		private SceneInstance m_Instance; //Field offset: 0xA0
		private AsyncOperationHandle<SceneInstance> m_sceneLoadHandle; //Field offset: 0xB0
		private UnloadSceneOptions m_UnloadOptions; //Field offset: 0xC8

		protected override float Progress
		{
			 get { } //Length: 61
		}

		public UnloadSceneOp() { }

		protected override void Execute() { }

		protected override float get_Progress() { }

		public void Init(AsyncOperationHandle<SceneInstance> sceneLoadHandle, UnloadSceneOptions options) { }

		protected override bool InvokeWaitForCompletion() { }

		private void UnloadSceneCompleted(AsyncOperation obj) { }

	}


	public SceneProvider() { }

	public AsyncOperationHandle<SceneInstance> ProvideScene(ResourceManager resourceManager, IResourceLocation location, LoadSceneMode loadSceneMode, bool activateOnLoad, int priority) { }

	public AsyncOperationHandle<SceneInstance> ProvideScene(ResourceManager resourceManager, IResourceLocation location, LoadSceneParameters loadSceneParameters, bool activateOnLoad, int priority) { }

	public AsyncOperationHandle<SceneInstance> ProvideScene(ResourceManager resourceManager, IResourceLocation location, LoadSceneParameters loadSceneParameters, SceneReleaseMode releaseMode, bool activateOnLoad, int priority) { }

	public AsyncOperationHandle<SceneInstance> ReleaseScene(ResourceManager resourceManager, AsyncOperationHandle<SceneInstance> sceneLoadHandle) { }

	private AsyncOperationHandle<SceneInstance> UnityEngine.ResourceManagement.ResourceProviders.ISceneProvider2.ReleaseScene(ResourceManager resourceManager, AsyncOperationHandle<SceneInstance> sceneLoadHandle, UnloadSceneOptions unloadOptions) { }

}

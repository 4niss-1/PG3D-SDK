namespace UnityEngine.ResourceManagement.ResourceProviders;

public abstract class ResourceProviderBase : IResourceProvider, IInitializableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public ResourceProviderBase <>4__this; //Field offset: 0x10
		public string id; //Field offset: 0x18
		public string data; //Field offset: 0x20

		public <>c__DisplayClass10_0() { }

		internal bool <InitializeAsync>b__0() { }

	}

	private class BaseInitAsyncOp
	{
		private Func<bool> m_CallBack; //Field offset: 0x98

		public BaseInitAsyncOp() { }

		protected override void Execute() { }

		public void Init(Func<bool> callback) { }

		protected override bool InvokeWaitForCompletion() { }

	}

	protected string m_ProviderId; //Field offset: 0x10
	protected ProviderBehaviourFlags m_BehaviourFlags; //Field offset: 0x18

	public virtual string ProviderId
	{
		 get { } //Length: 93
	}

	private ProviderBehaviourFlags UnityEngine.ResourceManagement.ResourceProviders.IResourceProvider.BehaviourFlags
	{
		 get { } //Length: 4
	}

	protected ResourceProviderBase() { }

	public virtual bool CanProvide(Type t, IResourceLocation location) { }

	public virtual string get_ProviderId() { }

	public virtual Type GetDefaultType(IResourceLocation location) { }

	public virtual bool Initialize(string id, string data) { }

	public virtual AsyncOperationHandle<bool> InitializeAsync(ResourceManager rm, string id, string data) { }

	public abstract void Provide(ProvideHandle provideHandle) { }

	public virtual void Release(IResourceLocation location, object obj) { }

	public override string ToString() { }

	private ProviderBehaviourFlags UnityEngine.ResourceManagement.ResourceProviders.IResourceProvider.get_BehaviourFlags() { }

}

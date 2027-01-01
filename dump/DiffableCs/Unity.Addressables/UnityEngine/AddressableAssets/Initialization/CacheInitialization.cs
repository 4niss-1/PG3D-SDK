namespace UnityEngine.AddressableAssets.Initialization;

public class CacheInitialization : IInitializableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public CacheInitialization <>4__this; //Field offset: 0x10
		public string id; //Field offset: 0x18
		public string data; //Field offset: 0x20

		public <>c__DisplayClass1_0() { }

		internal bool <InitializeAsync>b__0() { }

	}

	private class CacheInitOp : IUpdateReceiver
	{
		private Func<bool> m_Callback; //Field offset: 0x98
		private bool m_UpdateRequired; //Field offset: 0xA0

		public CacheInitOp() { }

		protected override void Execute() { }

		public void Init(Func<bool> callback) { }

		protected override bool InvokeWaitForCompletion() { }

		public void Update(float unscaledDeltaTime) { }

	}


	public static string RootPath
	{
		 get { } //Length: 105
	}

	public CacheInitialization() { }

	public static string get_RootPath() { }

	public bool Initialize(string id, string dataStr) { }

	public virtual AsyncOperationHandle<bool> InitializeAsync(ResourceManager rm, string id, string data) { }

}

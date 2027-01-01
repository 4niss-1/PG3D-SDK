namespace UnityEngine.Purchasing.Extension;

internal class UnityUtil : IUtil
{
	private static readonly List<RuntimePlatform> s_PcControlledPlatforms; //Field offset: 0x0
	private IThreadUtils m_ThreadUtils; //Field offset: 0x10
	private IMonoBehaviourUtil m_MonoBehaviourUtils; //Field offset: 0x18

	public event Action<bool> focusChanged
	{
		 add { } //Length: 73
		 remove { } //Length: 73
	}

	public string gameVersion
	{
		 get { } //Length: 64
	}

	public string unityVersion
	{
		 get { } //Length: 64
	}

	private static UnityUtil() { }

	[Preserve]
	public UnityUtil(IThreadUtils threadUtils, IMonoBehaviourUtil monoBehaviorUtil) { }

	public void add_focusChanged(Action<bool> value) { }

	public string get_gameVersion() { }

	public string get_unityVersion() { }

	public void OpenURL(string url) { }

	public void remove_focusChanged(Action<bool> value) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

	public void RunOnMainThread(Action runnable) { }

	private object Uniject.IUtil.InitiateCoroutine(IEnumerator start) { }

}

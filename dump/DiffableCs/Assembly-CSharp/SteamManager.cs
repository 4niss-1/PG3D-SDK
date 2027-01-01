//Type is in global namespace

[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
	protected static bool 丁丙丈丌丗丌丂丑万; //Field offset: 0x0
	protected static SteamManager 丈专丑丂丝丘丕世丏; //Field offset: 0x8
	protected bool 丂一一丙专丄与东专; //Field offset: 0x20
	protected SteamAPIWarningMessageHook_t 丏一丈三丑丌世丕丌; //Field offset: 0x28

	public static bool 三丄丏丙丑下丏丝丅
	{
		 get { } //Length: 231
	}

	protected static SteamManager 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 225
	}

	public SteamManager() { }

	protected virtual void Awake() { }

	public static bool get_Initialized() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void InitOnPlayMode() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnEnable() { }

	protected virtual void Update() { }

	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void 丈业丌丒丆丁丘丛下(int 业下一丝丆业丁与丅, StringBuilder 世丌下三七丗七丄丘) { }

	protected static SteamManager 与丟丏丏丌丛丟专丝() { }

}

//Type is in global namespace

[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
	protected static bool 且丗丄丛丑丌三与丑; //Field offset: 0x0
	protected static SteamManager 丞世世丟丐下丛丒丌; //Field offset: 0x8
	protected bool 七世丗丐丄丟丑丆丝; //Field offset: 0x20
	protected SteamAPIWarningMessageHook_t 下上上丐丟东三丟上; //Field offset: 0x28

	public static bool 万上且东三不丈丑丗
	{
		 get { } //Length: 231
	}

	protected static SteamManager 下专专丆丞下东丂万
	{
		 get { } //Length: 225
	}

	public SteamManager() { }

	protected override void Awake() { }

	public static bool get_Initialized() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void InitOnPlayMode() { }

	protected override void OnDestroy() { }

	protected override void OnEnable() { }

	protected override void Update() { }

	protected static SteamManager 专丅丈丅丗七一丕丛() { }

	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void 丟下丑与丌丘不丏东(int 丝不专丒丑专东丆丙, StringBuilder 丟丁七丂万丅丌丝丅) { }

}

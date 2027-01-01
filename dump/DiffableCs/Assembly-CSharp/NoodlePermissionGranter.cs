//Type is in global namespace

public class NoodlePermissionGranter : MonoBehaviour
{
	public enum 下丗丕丂三丟一七丝
	{
		WRITE_EXTERNAL_STORAGE = 0,
		ACCESS_COARSE_LOCATION = 1,
	}

	public static Action<bool> PermissionRequestCallback; //Field offset: 0x0
	private const string 专七丌专丕丄三专世; //Field offset: 0x0
	private const string 丆丙与一业丕丙万业; //Field offset: 0x0
	private const string 世东丌丏业丅下丄丁; //Field offset: 0x0
	private const string 丝丌七丗丘与丙丙丘; //Field offset: 0x0
	public static EventHandler<EventArgs> PermissionRequestFinished; //Field offset: 0x8
	private static NoodlePermissionGranter 丆丐丗丘与丒丟丛万; //Field offset: 0x10
	private static bool 丘丄丆丅三丅丂丞丈; //Field offset: 0x18
	private static AndroidJavaClass 丟丐丈世丂丞丞丟丛; //Field offset: 0x20
	private static AndroidJavaObject 下丟丄三丏与上丞下; //Field offset: 0x28

	public NoodlePermissionGranter() { }

	public void Awake() { }

	public static void GrantPermission(下丗丕丂三丟一七丝 丈东丂丙业丕丂万丏) { }

	private void permissionRequestCallbackInternal(string message) { }

	private static void 丐下丕七世丙丙丆丁() { }

}

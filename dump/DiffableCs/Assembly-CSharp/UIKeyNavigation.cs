//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Navigation")]
public class UIKeyNavigation : MonoBehaviour
{
	public enum 业丙丗丟丅丆且丙三
	{
		None = 0,
		Vertical = 1,
		Horizontal = 2,
		Explicit = 3,
	}

	public static 与丂一丂丄且下丂一<UIKeyNavigation> list; //Field offset: 0x0
	public static int mLastFrame; //Field offset: 0x8
	public 业丙丗丟丅丆且丙三 constraint; //Field offset: 0x20
	public GameObject onUp; //Field offset: 0x28
	public GameObject onDown; //Field offset: 0x30
	public GameObject onLeft; //Field offset: 0x38
	public GameObject onRight; //Field offset: 0x40
	public GameObject onClick; //Field offset: 0x48
	public GameObject onTab; //Field offset: 0x50
	public bool startsSelected; //Field offset: 0x58
	private bool 一丐丟与丑三不下丂; //Field offset: 0x59

	public bool 丅丐丟丙丞下七丅丗
	{
		 get { } //Length: 301
	}

	public static UIKeyNavigation 丐与丆丟三七专丘东
	{
		 get { } //Length: 165
	}

	private static UIKeyNavigation() { }

	public UIKeyNavigation() { }

	public GameObject Get(Vector3 丒业丘丑且一与业丂, float 丈丘专丁丒万丄丒丝 = 1, float 专丝丌不丞丁丕上丂 = 1) { }

	public static UIKeyNavigation get_current() { }

	public bool get_isColliderEnabled() { }

	public GameObject GetDown() { }

	public GameObject GetLeft() { }

	public GameObject GetRight() { }

	public GameObject GetUp() { }

	protected virtual void OnClick() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void OnKey(KeyCode 丈丟丐与三丕丈万七) { }

	public virtual void OnNavigate(KeyCode 丈丟丐与三丕丈万七) { }

	private void Start() { }

	private static bool 丁丒丑丄业七丅丅丝(GameObject 七丙丛丕丘七且丒不) { }

	protected static Vector3 世丄丅三上不不七一(GameObject 七丙丛丕丘七且丒不) { }

}

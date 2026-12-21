//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Key Navigation")]
public class UIKeyNavigation : MonoBehaviour
{
	internal enum 丆下丒不一七丘丄丅 : int
	{
		None = 0,
		Vertical = 1,
		Horizontal = 2,
		Explicit = 3,
	}

	public static 丆不丆丐丈世丕东丏<UIKeyNavigation> list; //Field offset: 0x0
	public static int mLastFrame; //Field offset: 0x8
	public 丆下丒不一七丘丄丅 constraint; //Field offset: 0x20
	public GameObject onUp; //Field offset: 0x28
	public GameObject onDown; //Field offset: 0x30
	public GameObject onLeft; //Field offset: 0x38
	public GameObject onRight; //Field offset: 0x40
	public GameObject onClick; //Field offset: 0x48
	public GameObject onTab; //Field offset: 0x50
	public bool startsSelected; //Field offset: 0x58
	private bool 丒专丝不世丞业丐万; //Field offset: 0x59

	public bool 丗丙丒不丄丐丁丙下
	{
		 get { } //Length: 301
	}

	public static UIKeyNavigation 丙丂与丘丂丁丂丛丈
	{
		 get { } //Length: 165
	}

	private static UIKeyNavigation() { }

	public UIKeyNavigation() { }

	public GameObject Get(Vector3 丗与东丁丐丅丑专丒, float 且三业与丅一丐丒丝 = 1, float 丞丘丞丒丅三三丞丅 = 1) { }

	public static UIKeyNavigation get_current() { }

	public bool get_isColliderEnabled() { }

	public GameObject GetDown() { }

	public GameObject GetLeft() { }

	public GameObject GetRight() { }

	public GameObject GetUp() { }

	protected override void OnClick() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void OnKey(KeyCode 一且丂业丕万且丆与) { }

	public override void OnNavigate(KeyCode 一且丂业丕万且丆与) { }

	private void Start() { }

	private static bool 丁丏七世丑丝一丕七(GameObject 东丂东下丂与下丂与) { }

	protected static Vector3 丄业三业下丘丈丅丏(GameObject 东丂东下丂与下丂与) { }

}

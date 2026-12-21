//Type is in global namespace

[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour
{
	internal enum 丆下丒不一七丘丄丅 : int
	{
		Fit = 0,
		Fill = 1,
		FitWidth = 2,
		FitHeight = 3,
	}

	internal enum 且丏万丌下丞与丂丐 : int
	{
		Flexible = 0,
		Constrained = 1,
		ConstrainedOnMobiles = 2,
	}

	public static List<UIRoot> list; //Field offset: 0x0
	internal static Dictionary<Transform, UIPanel> 世丆与丛世丕不丈丘; //Field offset: 0x8
	internal static Dictionary<Transform, UIWidget> 丗丙丒且世丆与丒丅; //Field offset: 0x10
	public 且丏万丌下丞与丂丐 scalingStyle; //Field offset: 0x20
	public int manualWidth; //Field offset: 0x24
	public int manualHeight; //Field offset: 0x28
	public int minimumHeight; //Field offset: 0x2C
	public int maximumHeight; //Field offset: 0x30
	public bool fitWidth; //Field offset: 0x34
	public bool fitHeight; //Field offset: 0x35
	public bool adjustByDPI; //Field offset: 0x36
	public bool shrinkPortraitUI; //Field offset: 0x37
	private Transform 业专丑万丘丂丑世七; //Field offset: 0x38

	public float 丏丈且丑且丘丒不丄
	{
		 get { } //Length: 279
	}

	public 且丏万丌下丞与丂丐 丏三业丘丅丛一丐不
	{
		 get { } //Length: 11
	}

	public 丆下丒不一七丘丄丅 丑丛丟丟下丗丛上丙
	{
		 get { } //Length: 39
	}

	public int 专丆丄下东丛专丗丘
	{
		 get { } //Length: 396
	}

	private static UIRoot() { }

	public UIRoot() { }

	protected override void Awake() { }

	public static void Broadcast(string 丝与丟丂万丗丆丞丕) { }

	public static void Broadcast(string 丝与丟丂万丗丆丞丕, object 丂不万丛不且七且一) { }

	public int get_activeHeight() { }

	public 且丏万丌下丞与丂丐 get_activeScaling() { }

	public 丆下丒不一七丘丄丅 get_constraint() { }

	public float get_pixelSizeAdjustment() { }

	public static float GetPixelSizeAdjustment(GameObject 东丂东下丂与下丂与) { }

	public float GetPixelSizeAdjustment(int 丗丕丒丏业丐三丗丟) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void Start() { }

	private void Update() { }

	public void UpdateScale(bool 不丂东丙东丛丅丞丟 = true) { }

}

//Type is in global namespace

[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour
{
	public enum 丆丙丐与不七上丟丆
	{
		Flexible = 0,
		Constrained = 1,
		ConstrainedOnMobiles = 2,
	}

	public enum 业丙丗丟丅丆且丙三
	{
		Fit = 0,
		Fill = 1,
		FitWidth = 2,
		FitHeight = 3,
	}

	public static List<UIRoot> list; //Field offset: 0x0
	internal static Dictionary<Transform, UIPanel> 丏世上丒丛丕丒上丌; //Field offset: 0x8
	internal static Dictionary<Transform, UIWidget> 丒丒万丝三丆丙丆丁; //Field offset: 0x10
	public 丆丙丐与不七上丟丆 scalingStyle; //Field offset: 0x20
	public int manualWidth; //Field offset: 0x24
	public int manualHeight; //Field offset: 0x28
	public int minimumHeight; //Field offset: 0x2C
	public int maximumHeight; //Field offset: 0x30
	public bool fitWidth; //Field offset: 0x34
	public bool fitHeight; //Field offset: 0x35
	public bool adjustByDPI; //Field offset: 0x36
	public bool shrinkPortraitUI; //Field offset: 0x37
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x38

	public 业丙丗丟丅丆且丙三 七丟不丕七上与丆丕
	{
		 get { } //Length: 39
	}

	public 丆丙丐与不七上丟丆 丙丂万丛丂且丅丛丑
	{
		 get { } //Length: 11
	}

	public int 东与丌丆丈丅专丑丟
	{
		 get { } //Length: 396
	}

	public float 丟丛丏丅丛七三一三
	{
		 get { } //Length: 279
	}

	private static UIRoot() { }

	public UIRoot() { }

	protected virtual void Awake() { }

	public static void Broadcast(string 丛丌丝丟三丘丂丏丐) { }

	public static void Broadcast(string 丛丌丝丟三丘丂丏丐, object 且丗丘丟世丅丘丘业) { }

	public int get_activeHeight() { }

	public 丆丙丐与不七上丟丆 get_activeScaling() { }

	public 业丙丗丟丅丆且丙三 get_constraint() { }

	public float get_pixelSizeAdjustment() { }

	public static float GetPixelSizeAdjustment(GameObject 七丙丛丕丘七且丒不) { }

	public float GetPixelSizeAdjustment(int 丁丞丆丐丑不下丑世) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void Start() { }

	private void Update() { }

	public void UpdateScale(bool 不丙三丕下七丙丌丞 = true) { }

}

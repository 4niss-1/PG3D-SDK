//Type is in global namespace

internal sealed class GestureCamera : PGBehaviour, 丟下万万且丐丑丑丂
{
	public static GestureCamera instance; //Field offset: 0x0
	public Camera camera; //Field offset: 0x50
	public Transform pivot; //Field offset: 0x58
	public DragGesture dragGesture; //Field offset: 0x60
	public PinchGesture pinchGesture; //Field offset: 0x68
	public RotateGesture rotateGesture; //Field offset: 0x70
	public Vector3 cameraMoveStart; //Field offset: 0x78
	public bool limitByRadius; //Field offset: 0x84
	public float Radius; //Field offset: 0x88
	public Vector3 cameraMoveRect; //Field offset: 0x8C
	public float minZoomValue; //Field offset: 0x98
	public float maxZoomValue; //Field offset: 0x9C
	private float 上下东业丁东不一丁; //Field offset: 0xA0
	public bool isClanWar; //Field offset: 0xA4
	[Range(0, 1)]
	[SerializeField]
	internal float minZoomForTopDownView; //Field offset: 0xA8
	internal bool 业七上丕与与丂丗业; //Field offset: 0xAC
	internal bool 上上下丑丏丆世丟丟; //Field offset: 0xAD
	private float 丘万下三专丟世与与; //Field offset: 0xB0
	private GameObject 七一与丝丟丅丅丕丕; //Field offset: 0xB8
	private Vector3 世万丐丞与丂世东丐; //Field offset: 0xC0
	private float 丌专丒上与丄丏丛世; //Field offset: 0xCC
	private bool 丕丟丅七丗丌丗上丞; //Field offset: 0xD0
	private float 丛丄丙丆不业丈东世; //Field offset: 0xD4
	private float 丈上丘丘丁业东丄万; //Field offset: 0xD8
	private bool 丙丕丌丞丑丞丏丐丑; //Field offset: 0xDC
	private Vector3 不丘专丑丞万丒丈丞; //Field offset: 0xE0
	private float 与上下丞世三七丏下; //Field offset: 0xEC
	private bool 不丐丈专丝丑丟丙丄; //Field offset: 0xF0
	private Quaternion 丘上与专且丑万丕万; //Field offset: 0xF4
	private bool 丙丟丛丐三丂丝丟七; //Field offset: 0x104
	private Quaternion 丕丌丄与与下上丌丂; //Field offset: 0x108
	private float 丄丑与丙丆世丐丌丞; //Field offset: 0x118

	public Transform 丅丞丙丟七丁东丙与
	{
		 get { } //Length: 7
	}

	public Vector3 专丂下不三丛专七上
	{
		 get { } //Length: 71
		 set { } //Length: 128
	}

	public static float 世且丒丆三丅丘丏不
	{
		 get { } //Length: 183
		 set { } //Length: 146
	}

	public float 丞专丏丘丟上下七丏
	{
		 get { } //Length: 9
		 set { } //Length: 1147
	}

	public GestureCamera() { }

	private void Awake() { }

	public Transform get_CameraTransform() { }

	public Vector3 get_Position() { }

	public float get_ZoomValue() { }

	public static float get_ZoomValue01() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_Position(Vector3 丁丗世下七丒丑丏丒) { }

	public void set_ZoomValue(float 丁丗世下七丒丑丏丒) { }

	public static void set_ZoomValue01(float 丁丗世下七丒丑丏丒) { }

	public void SmoothMove(Vector3 丘丘丒下且七下丄丁, float 丒与丟七不丁丌上丞) { }

	public void SmoothRotate(Quaternion 下丘丁丂丌不且上万, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothRotate(Vector3 不三丏丏三丁丙世丘, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothRotateX(Vector3 不三丏丏三丁丙世丘, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothRotateY(Vector3 不三丏丏三丁丙世丘, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothZoom(float 下丐上丌丁丈世不丂, float 三与丛业三上丝丐丑) { }

	internal Vector3 七丑不业三业丛业丏(Vector3 不丘专丑丞万丒丈丞) { }

	internal Vector3 丈丛丂专上上丑丛丕(Vector2 丏世一世丅丛三万丗, bool 世丞下丟与丗丞不丒 = false) { }

	private void 不丈丒丈七三丝丄丌() { }

	private void 丏丗世丆丈丄丈丕三() { }

	private void 丑丕一不丄丘丌专三() { }

	private void 世丈业三丘丏丏丂丐() { }

	private void 丛丕丒万丝上丑丈七() { }

	private void 东且丅丕丘且丞丁丒() { }

	internal void 丝不上丒万丞东丐丙(Vector3 不与且丐丐一上世一) { }

	private void 丞丆世世丏丈业且丟() { }

}

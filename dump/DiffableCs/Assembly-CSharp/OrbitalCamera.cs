//Type is in global namespace

internal sealed class OrbitalCamera : PGBehaviour, 一上三下丂丑东丛丒
{
	public static OrbitalCamera instance; //Field offset: 0x0
	public Camera camera; //Field offset: 0x50
	public Transform pivot; //Field offset: 0x58
	public DragGesture dragGesture; //Field offset: 0x60
	public PinchGesture pinchGesture; //Field offset: 0x68
	public float rotateSensitivity; //Field offset: 0x70
	public float minZoomValue; //Field offset: 0x74
	public float maxZoomValue; //Field offset: 0x78
	private float 丙世业丑丁丟丙丟业; //Field offset: 0x7C
	private float 三丞丂与丂七与七丄; //Field offset: 0x80
	private bool 丘东丈丌丐丄丈丛不; //Field offset: 0x84
	private float 不七且世万丆丄丅业; //Field offset: 0x88
	private float 丘专世且丝丒丙三丑; //Field offset: 0x8C
	private bool 丙丂丈丌丌丝下丘丟; //Field offset: 0x90
	private Quaternion 与丟丒专七三丁丕丄; //Field offset: 0x94
	private float 丕丌丅万万丒丄丛丌; //Field offset: 0xA4
	private GameObject 丆丗丛丙下丈丌上丌; //Field offset: 0xA8

	public float 丌丅丑三丈丝上丌东
	{
		 get { } //Length: 6
		 set { } //Length: 146
	}

	public override Transform 丏东丒丞丒不七七与
	{
		 get { } //Length: 7
	}

	public static float 且世丒七不万上丄丅
	{
		 get { } //Length: 171
		 set { } //Length: 140
	}

	public OrbitalCamera() { }

	private void Awake() { }

	public override Transform get_CameraTransform() { }

	public float get_ZoomValue() { }

	public static float get_ZoomValue01() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_ZoomValue(float 丒丂丐丘丂三丅丐丕) { }

	public static void set_ZoomValue01(float 丒丂丐丘丂三丅丐丕) { }

	public override void SmoothMove(Vector3 七万丁丞丒丒丘丛万, float 丘丝下上七与丈丝七) { }

	public override void SmoothRotate(Quaternion 与丟丒专七三丁丕丄, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothRotate(Vector3 不丏上丟不丅丏丅上, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothRotateX(Vector3 不丏上丟不丅丏丅上, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothRotateY(Vector3 不丏上丟不丅丏丅上, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothZoom(float 丟丕丆一丂丁专东不, float 万丐丙丝下丛丁丛业) { }

	private void 七下丕上一丈东丗丕() { }

	private void 不丗七与丞不三丌丝() { }

	private void 丙东丈丝且丘世东一() { }

	internal Vector3 丞丈专丞丅丞一丘下(Vector2 业丆丟丏万不丈丈一, bool 丁东丂丙丁丘下上丙 = false) { }

}

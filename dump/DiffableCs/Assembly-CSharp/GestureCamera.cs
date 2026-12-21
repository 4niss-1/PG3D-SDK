//Type is in global namespace

internal sealed class GestureCamera : PGBehaviour, 一上三下丂丑东丛丒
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
	private float 丙世业丑丁丟丙丟业; //Field offset: 0xA0
	public bool isClanWar; //Field offset: 0xA4
	[Range(0, 1)]
	[SerializeField]
	internal float minZoomForTopDownView; //Field offset: 0xA8
	internal bool 丁丁丌丂丘丄业丅丑; //Field offset: 0xAC
	internal bool 世丈丅丌不丆丗东不; //Field offset: 0xAD
	private float 世一丝三丗丄丂丅丘; //Field offset: 0xB0
	private GameObject 丆丗丛丙下丈丌上丌; //Field offset: 0xB8
	private Vector3 不丙世丒丐丈不丞丐; //Field offset: 0xC0
	private float 三丞丂与丂七与七丄; //Field offset: 0xCC
	private bool 一丅上七丂丞且三丞; //Field offset: 0xD0
	private float 丐业丄丐与东丂丗丁; //Field offset: 0xD4
	private float 丂丞丗丁丏丁丛丐丐; //Field offset: 0xD8
	private bool 丆东丄东丄丈世且丅; //Field offset: 0xDC
	private Vector3 丕万业丏丄丑丐下丛; //Field offset: 0xE0
	private float 丁专丈丏丁丗专丝七; //Field offset: 0xEC
	private bool 东丟丅上丅七世七与; //Field offset: 0xF0
	private Quaternion 丐三丞万七丏丕东丄; //Field offset: 0xF4
	private bool 业不丂丈丕丐东丈东; //Field offset: 0x104
	private Quaternion 业丘下下丐丂丌丒业; //Field offset: 0x108
	private float 丕丌丅万万丒丄丛丌; //Field offset: 0x118

	public float 丌丅丑三丈丝上丌东
	{
		 get { } //Length: 9
		 set { } //Length: 1147
	}

	public override Transform 丏东丒丞丒不七七与
	{
		 get { } //Length: 7
	}

	public Vector3 且专丐丄丆丈上丙丈
	{
		 get { } //Length: 71
		 set { } //Length: 128
	}

	public static float 且世丒七不万上丄丅
	{
		 get { } //Length: 183
		 set { } //Length: 146
	}

	public GestureCamera() { }

	private void Awake() { }

	public override Transform get_CameraTransform() { }

	public Vector3 get_Position() { }

	public float get_ZoomValue() { }

	public static float get_ZoomValue01() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_Position(Vector3 丒丂丐丘丂三丅丐丕) { }

	public void set_ZoomValue(float 丒丂丐丘丂三丅丐丕) { }

	public static void set_ZoomValue01(float 丒丂丐丘丂三丅丐丕) { }

	public override void SmoothMove(Vector3 七万丁丞丒丒丘丛万, float 丘丝下上七与丈丝七) { }

	public override void SmoothRotate(Quaternion 与丟丒专七三丁丕丄, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothRotate(Vector3 不丏上丟不丅丏丅上, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothRotateX(Vector3 不丏上丟不丅丏丅上, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothRotateY(Vector3 不丏上丟不丅丏丅上, float 丕丌丅万万丒丄丛丌) { }

	public override void SmoothZoom(float 丟丕丆一丂丁专东不, float 万丐丙丝下丛丁丛业) { }

	private void 七下丕上一丈东丗丕() { }

	private void 七丟上丟丙丅上丘三() { }

	private void 丌丛丟丁丟丁不丝丞() { }

	private void 不丗七与丞不三丌丝() { }

	private void 丗专下丞东丒丞丙丐() { }

	private void 丕且丛丛一丏一丘丑() { }

	internal void 世丑丅不业丈丞丌七(Vector3 与丘丅上丄七业下丁) { }

	private void 丙东丈丝且丘世东一() { }

	internal Vector3 东丛丞丝与且世万丈(Vector3 丕万业丏丄丑丐下丛) { }

	internal Vector3 丞丈专丞丅丞一丘下(Vector2 业丆丟丏万不丈丈一, bool 丁东丂丙丁丘下上丙 = false) { }

}

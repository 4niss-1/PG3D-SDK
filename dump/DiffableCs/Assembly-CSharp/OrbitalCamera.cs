//Type is in global namespace

internal sealed class OrbitalCamera : PGBehaviour, 丟下万万且丐丑丑丂
{
	public static OrbitalCamera instance; //Field offset: 0x0
	public Camera camera; //Field offset: 0x50
	public Transform pivot; //Field offset: 0x58
	public DragGesture dragGesture; //Field offset: 0x60
	public PinchGesture pinchGesture; //Field offset: 0x68
	public float rotateSensitivity; //Field offset: 0x70
	public float minZoomValue; //Field offset: 0x74
	public float maxZoomValue; //Field offset: 0x78
	private float 上下东业丁东不一丁; //Field offset: 0x7C
	private float 丌专丒上与丄丏丛世; //Field offset: 0x80
	private bool 东丗与东七世丌丟丛; //Field offset: 0x84
	private float 七丏东上丆丐下与丙; //Field offset: 0x88
	private float 丆丌丂东丆丐专且与; //Field offset: 0x8C
	private bool 三与东七丟且丄七丞; //Field offset: 0x90
	private Quaternion 下丘丁丂丌不且上万; //Field offset: 0x94
	private float 丄丑与丙丆世丐丌丞; //Field offset: 0xA4
	private GameObject 七一与丝丟丅丅丕丕; //Field offset: 0xA8

	public Transform 丅丞丙丟七丁东丙与
	{
		 get { } //Length: 7
	}

	public static float 世且丒丆三丅丘丏不
	{
		 get { } //Length: 171
		 set { } //Length: 140
	}

	public float 丞专丏丘丟上下七丏
	{
		 get { } //Length: 6
		 set { } //Length: 146
	}

	public OrbitalCamera() { }

	private void Awake() { }

	public Transform get_CameraTransform() { }

	public float get_ZoomValue() { }

	public static float get_ZoomValue01() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_ZoomValue(float 丁丗世下七丒丑丏丒) { }

	public static void set_ZoomValue01(float 丁丗世下七丒丑丏丒) { }

	public void SmoothMove(Vector3 丘丘丒下且七下丄丁, float 丒与丟七不丁丌上丞) { }

	public void SmoothRotate(Quaternion 下丘丁丂丌不且上万, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothRotate(Vector3 不三丏丏三丁丙世丘, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothRotateX(Vector3 不三丏丏三丁丙世丘, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothRotateY(Vector3 不三丏丏三丁丙世丘, float 丄丑与丙丆世丐丌丞) { }

	public void SmoothZoom(float 下丐上丌丁丈世不丂, float 三与丛业三上丝丐丑) { }

	internal Vector3 丈丛丂专上上丑丛丕(Vector2 丏世一世丅丛三万丗, bool 世丞下丟与丗丞不丒 = false) { }

	private void 不丈丒丈七三丝丄丌() { }

	private void 丑丕一不丄丘丌专三() { }

	private void 丞丆世世丏丈业且丟() { }

}

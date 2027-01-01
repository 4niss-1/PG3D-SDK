//Type is in global namespace

public class RPG_Camera : PGBehaviour
{
	public struct 上丄丐丘东丐丏七丝
	{
		public Vector3 丙与万丂上丆丅丟丙; //Field offset: 0x0
		public Vector3 不丈丅丝丘下业专丞; //Field offset: 0xC
		public Vector3 丗业与专丒丄东丁丌; //Field offset: 0x18
		public Vector3 丄丆东丁下丏上且丌; //Field offset: 0x24

	}

	public static RPG_Camera instance; //Field offset: 0x0
	private static float 上万丆上丒丆丕丈丈; //Field offset: 0x8
	private static float 七丄世专丆三丐上专; //Field offset: 0xC
	private static float 丄下世不丗丏丞丈丗; //Field offset: 0x10
	private static float 业丙一丞丗丛丟不丙; //Field offset: 0x14
	[HideInInspector]
	public static Camera cam; //Field offset: 0x18
	public Transform cameraPivot; //Field offset: 0x50
	public float TimeRotationCam; //Field offset: 0x58
	public float distance; //Field offset: 0x5C
	public float distanceMin; //Field offset: 0x60
	public float distanceMax; //Field offset: 0x64
	public float mouseSpeed; //Field offset: 0x68
	public float mouseScroll; //Field offset: 0x6C
	public float mouseSmoothingFactor; //Field offset: 0x70
	public float camDistanceSpeed; //Field offset: 0x74
	public float camBottomDistance; //Field offset: 0x78
	public float firstPersonThreshold; //Field offset: 0x7C
	public float characterFadeThreshold; //Field offset: 0x80
	private float 丘丌丙丟丌下丙丏丄; //Field offset: 0x84
	public bool isDragging; //Field offset: 0x88
	private Vector3 东丕丝与丅丂与丛业; //Field offset: 0x8C
	public float desiredDistance; //Field offset: 0x98
	public float offsetMaxDistance; //Field offset: 0x9C
	public float offsetY; //Field offset: 0xA0
	public float lastDistance; //Field offset: 0xA4
	public float mouseX; //Field offset: 0xA8
	public float deltaMouseX; //Field offset: 0xAC
	private float 不下一与丐七七丗上; //Field offset: 0xB0
	private float 东丙丂下丗丞丙一三; //Field offset: 0xB4
	public float mouseY; //Field offset: 0xB8
	public float mouseYSmooth; //Field offset: 0xBC
	private float 丘丁丂万丐丝丗丕不; //Field offset: 0xC0
	private float 丑且丟不丝丞丙丅东; //Field offset: 0xC4
	private float 丄七专丆丐丗丌丑且; //Field offset: 0xC8
	private float 丞丘丅上东丛三不且; //Field offset: 0xCC
	private bool 丕丄丌一丝业丑丞丞; //Field offset: 0xD0
	private bool 七丟不丕七上与丆丕; //Field offset: 0xD1
	public Vector2 controlVector; //Field offset: 0xD4
	public Vector3 curTargetEulerAngles; //Field offset: 0xDC
	private RaycastHit 下上丛七一丟丆丛丟; //Field offset: 0xE8
	private float 万丏一丕丕丅丗丟七; //Field offset: 0x114
	public LayerMask collisionLayer; //Field offset: 0x118

	public RPG_Camera() { }

	private void Awake() { }

	public static void CameraSetup() { }

	public 上丄丐丘东丐丏七丝 GetClipPlaneAt(Vector3 一一丛与丝丝丅丞丏) { }

	private void OnDestroy() { }

	public void RotateWithCharacter() { }

	private void Start() { }

	private void Update() { }

	public void UpdateMouseX() { }

	private bool 万丂丞东丄丞且丙丅(RaycastHit 丄丕七丒丙丛一专丛) { }

	private Vector3 上丈丈丛丄丅七丅三(float 下丏丛丐丘丐丑丞不, float 丌丅丒与一东丄丞上, float 七丁三丆世不东七丂) { }

	private void 下丟丛世与丝世丅一() { }

	private float 丗丈丏丘丈丅丕下业(float 丄丏丘丐业丁丗丛丂, float 丙丒一一丅丁丟丒丘, float 丞世丕丄丁世丌不丄) { }

	private float 丛丌一丕丏丌且与七(Vector3 丑丗丛专东丐下专丐, Vector3 下丛丏且丒丕丄丒丕) { }

	private void 丝与七丝下丅丐三丟() { }

	private void 丞丄丗丝丐与丈丄万() { }

}

//Type is in global namespace

public class RPG_Camera : PGBehaviour
{
	internal struct 丂丙下与丄丞丝东丌
	{
		public Vector3 丒丑下丌一丟三丈与; //Field offset: 0x0
		public Vector3 上丐丙下丞丂世丏与; //Field offset: 0xC
		public Vector3 丛七丟丒丙丂丘专一; //Field offset: 0x18
		public Vector3 丛丈七七丏一不丑丕; //Field offset: 0x24

	}

	public static RPG_Camera instance; //Field offset: 0x0
	private static float 丝丞丕七丙丟丘丟丟; //Field offset: 0x8
	private static float 丛万下丟下上三丄丈; //Field offset: 0xC
	private static float 丑丙丂丕丘东丅丄下; //Field offset: 0x10
	private static float 丒万业丏业丂万丈且; //Field offset: 0x14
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
	private float 丄不专世一丕专丄丏; //Field offset: 0x84
	public bool isDragging; //Field offset: 0x88
	private Vector3 上丐丌丙丌丏丝丏丂; //Field offset: 0x8C
	public float desiredDistance; //Field offset: 0x98
	public float offsetMaxDistance; //Field offset: 0x9C
	public float offsetY; //Field offset: 0xA0
	public float lastDistance; //Field offset: 0xA4
	public float mouseX; //Field offset: 0xA8
	public float deltaMouseX; //Field offset: 0xAC
	private float 丐丆丙上丞丗业丄一; //Field offset: 0xB0
	private float 丒一三上东不一丞丘; //Field offset: 0xB4
	public float mouseY; //Field offset: 0xB8
	public float mouseYSmooth; //Field offset: 0xBC
	private float 一丒丁丙不丐万丞七; //Field offset: 0xC0
	private float 丙专丁丂丝万且丝丟; //Field offset: 0xC4
	private float 三丂七万且丂丈丒七; //Field offset: 0xC8
	private float 丘丂丁丗丑七上不丒; //Field offset: 0xCC
	private bool 业不丌一丌丕七丆下; //Field offset: 0xD0
	private bool 丑丛丟丟下丗丛上丙; //Field offset: 0xD1
	public Vector2 controlVector; //Field offset: 0xD4
	public Vector3 curTargetEulerAngles; //Field offset: 0xDC
	private RaycastHit 一丑丙丐丕不丆丙丁; //Field offset: 0xE8
	private float 丐七世下丌丄丈万三; //Field offset: 0x114
	public LayerMask collisionLayer; //Field offset: 0x118

	public RPG_Camera() { }

	private void Awake() { }

	public static void CameraSetup() { }

	public 丂丙下与丄丞丝东丌 GetClipPlaneAt(Vector3 丈万一丗丕专丌丌丑) { }

	private void OnDestroy() { }

	public void RotateWithCharacter() { }

	private void Start() { }

	private void Update() { }

	public void UpdateMouseX() { }

	private float 万业万且不丄丆丐丏(Vector3 丘丞丏下且丛丒上丈, Vector3 丟丛上丗三丒丗丘丁) { }

	private void 丏丁世万丅丟丏丛丑() { }

	private Vector3 且上丆丒下丝一丒丄(float 专与丆一丟丁丅丝业, float 业丁下上丗丆不丌丁, float 一丘丄一丆三丛丝丏) { }

	private float 丘与丛与丙丑专丆专(float 七丁七丆一丗丛丅丛, float 丅丕专三不东丒丛丂, float 丈丞万丕专七丆丝丙) { }

	private void 丛东丕七不与丆与世() { }

	private void 东七下丒下丗丙丌丙() { }

	private bool 东东丌丆丕丈与七丑(RaycastHit 三世丑世丝丟丝丒与) { }

}

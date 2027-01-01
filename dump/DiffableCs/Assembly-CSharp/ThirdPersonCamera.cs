//Type is in global namespace

internal class ThirdPersonCamera : BaseCamera
{
	public struct 上丄丐丘东丐丏七丝
	{
		public Vector3 丙与万丂上丆丅丟丙; //Field offset: 0x0
		public Vector3 不丈丅丝丘下业专丞; //Field offset: 0xC
		public Vector3 丗业与专丒丄东丁丌; //Field offset: 0x18
		public Vector3 丄丆东丁下丏上且丌; //Field offset: 0x24

	}

	[CompilerGenerated]
	private sealed class 丗丌业且万丞业丈丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ThirdPersonCamera <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丗丌业且万丞业丈丅(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public static float startMouseXForShattle; //Field offset: 0x0
	private static float 上万丆上丒丆丕丈丈; //Field offset: 0x4
	private static float 七丄世专丆三丐上专; //Field offset: 0x8
	private static float 丄下世不丗丏丞丈丗; //Field offset: 0xC
	private static float 业丙一丞丗丛丟不丙; //Field offset: 0x10
	public Transform gunPivot; //Field offset: 0xA8
	public Transform cameraVisualPivot; //Field offset: 0xB0
	public float TimeRotationCam; //Field offset: 0xB8
	public float distanceMin; //Field offset: 0xBC
	public float mouseSpeed; //Field offset: 0xC0
	public float mouseScroll; //Field offset: 0xC4
	public float mouseSmoothingFactor; //Field offset: 0xC8
	public float camDistanceSpeed; //Field offset: 0xCC
	public float camBottomDistance; //Field offset: 0xD0
	public float firstPersonThreshold; //Field offset: 0xD4
	public float characterFadeThreshold; //Field offset: 0xD8
	public float speedRotateXOnGo; //Field offset: 0xDC
	public bool isDragging; //Field offset: 0xE0
	private bool 丛东与丘丒与一丟丁; //Field offset: 0xE1
	private Vector3 东丕丝与丅丂与丛业; //Field offset: 0xE4
	public float desiredDistance; //Field offset: 0xF0
	public float offsetMaxDistance; //Field offset: 0xF4
	public float offsetY; //Field offset: 0xF8
	public float lastDistance; //Field offset: 0xFC
	public float deltaMouseX; //Field offset: 0x100
	private float 不下一与丐七七丗上; //Field offset: 0x104
	private float 东丙丂下丗丞丙一三; //Field offset: 0x108
	public float mouseYSmooth; //Field offset: 0x10C
	private float 丘丁丂万丐丝丗丕不; //Field offset: 0x110
	public float mouseYMin; //Field offset: 0x114
	public float mouseYMax; //Field offset: 0x118
	private float 丞丘丅上东丛三不且; //Field offset: 0x11C
	private bool 丕丄丌一丝业丑丞丞; //Field offset: 0x120
	internal float 丗且上丛丑丒三丛丙; //Field offset: 0x124
	public Vector2 controlVector; //Field offset: 0x128
	public Vector3 curTargetEulerAngles; //Field offset: 0x130
	[SerializeField]
	private float clipMoveTime; //Field offset: 0x13C
	private RaycastHit 下上丛七一丟丆丛丟; //Field offset: 0x140
	private float 万丏一丕丕丅丗丟七; //Field offset: 0x16C
	public LayerMask collisionLayer; //Field offset: 0x170
	private Vector3 专丂三与丑专丝丂东; //Field offset: 0x174
	private Quaternion 一丝丒业万丗专且丄; //Field offset: 0x180
	[SerializeField]
	private float shoulderZoomCamDistance; //Field offset: 0x190
	[SerializeField]
	private float shoulderZoomCamSpeed; //Field offset: 0x194
	[SerializeField]
	private float shoulderZoomFovChangeSpeed; //Field offset: 0x198
	private Coroutine 七丂丞丌丆下丅丐万; //Field offset: 0x1A0
	private float 世万丈丟丛丛万丘东; //Field offset: 0x1A8
	private float 丄丅业丑丞上丅七丄; //Field offset: 0x1AC
	private float 丝七丄丟丟丑丅丛丁; //Field offset: 0x1B0
	public float z; //Field offset: 0x1B4
	public Vector3 offsetLook; //Field offset: 0x1B8
	private bool 丏丕丐丄且且且丏七; //Field offset: 0x1C4

	public ThirdPersonCamera() { }

	protected override void Awake() { }

	public 上丄丐丘东丐丏七丝 GetClipPlaneAt(Vector3 一一丛与丝丝丅丞丏) { }

	private void LateUpdate() { }

	[Obsolete]
	internal override void OnDestroy() { }

	public void SetFollowPivot() { }

	private void Start() { }

	internal override void 一丑三丛七业丙且丈() { }

	[Obsolete]
	internal override void 丁丆丐丙丆丁丂丕七() { }

	[IteratorStateMachine(typeof(丗丌业且万丞业丈丅))]
	private IEnumerator 丄丗专丑三丄三丐一() { }

	internal override void 丅丄丏与东丂专丌三(Vector2 丝丛丑七丝丁丌三世, float 丗丁丈丕丄丌丏业丝, bool 上丛丐东丌一丒丗丑, bool 丆七七丑且万丛丕丁 = false, bool 丅丛丌专丄丛丙业丈 = false) { }

	internal override void 丅丑丂丕不不丙不丝(Quaternion 万世丅东业且丅下丅 = null) { }

	private bool 万丂丞东丄丞且丙丅(RaycastHit 丄丕七丒丙丛一专丛) { }

	private Vector3 上丈丈丛丄丅七丅三(float 下丏丛丐丘丐丑丞不, float 丌丅丒与一东丄丞上, float 七丁三丆世不东七丂) { }

	[Obsolete]
	internal override void 上丝丘世丒丐不丆丑() { }

	private void 下丟丛世与丝世丅一() { }

	[Obsolete]
	internal override void 专丙丁丟丆丝丅丌东() { }

	private float 丗丈丏丘丈丅丕下业(float 丄丏丘丐业丁丗丛丂, float 丙丒一一丅丁丟丒丘, float 丞世丕丄丁世丌不丄) { }

	[Obsolete]
	internal override void 丗丙丞专丝丝丐丂丞() { }

	[Obsolete]
	internal override void 丕七丅丝丁且业且丅() { }

	[Obsolete]
	internal override void 世丒下丝丝丆丝业丅() { }

	internal override void 世丟丟万丂下七业万(Vector2 丝丛丑七丝丁丌三世, bool 七下丘丞三丌丆丑丞 = false) { }

	private void 丘丄七丈丂三上丟下() { }

	[Obsolete]
	internal override void 丙丅丂丆且专丁丅丏() { }

	[Obsolete]
	internal override void 丙上丙上丗下丟丅丕() { }

	internal override void 业上丅不丙丆与七丄(Quaternion 不专且丕三丏丏丟专) { }

	private void 业且丂万丌丄丏三下() { }

	[Obsolete]
	internal override void 丛一丗丑丘丕不丑三(Transform 业与丙丈丌丘丟丕丝, Transform 世与丑下业世上丛丈 = null) { }

	private void 丛丅丄上丄丟万丛世(string 东与丑三丅丘业世东) { }

	private float 丛丌一丕丏丌且与七(Vector3 丑丗丛专东丐下专丐, Vector3 下丛丏且丒丕丄丒丕) { }

	private void 丝与七丝下丅丐三丟() { }

	private void 丞丄丗丝丐与丈丄万() { }

	[Obsolete]
	internal override void 丟丟丛东丞丆丘万丅() { }

}

//Type is in global namespace

internal class ThirdPersonCamera : BaseCamera
{
	internal struct 丂丙下与丄丞丝东丌
	{
		public Vector3 丒丑下丌一丟三丈与; //Field offset: 0x0
		public Vector3 上丐丙下丞丂世丏与; //Field offset: 0xC
		public Vector3 丛七丟丒丙丂丘专一; //Field offset: 0x18
		public Vector3 丛丈七七丏一不丑丕; //Field offset: 0x24

	}

	[CompilerGenerated]
	private sealed class 丙七三且丟东丆上上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ThirdPersonCamera <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丙七三且丟东丆上上(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public static float startMouseXForShattle; //Field offset: 0x0
	private static float 丝丞丕七丙丟丘丟丟; //Field offset: 0x4
	private static float 丛万下丟下上三丄丈; //Field offset: 0x8
	private static float 丑丙丂丕丘东丅丄下; //Field offset: 0xC
	private static float 丒万业丏业丂万丈且; //Field offset: 0x10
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
	private bool 丂且丟一丄丂世丏上; //Field offset: 0xE1
	private Vector3 上丐丌丙丌丏丝丏丂; //Field offset: 0xE4
	public float desiredDistance; //Field offset: 0xF0
	public float offsetMaxDistance; //Field offset: 0xF4
	public float offsetY; //Field offset: 0xF8
	public float lastDistance; //Field offset: 0xFC
	public float deltaMouseX; //Field offset: 0x100
	private float 丐丆丙上丞丗业丄一; //Field offset: 0x104
	private float 丒一三上东不一丞丘; //Field offset: 0x108
	public float mouseYSmooth; //Field offset: 0x10C
	private float 一丒丁丙不丐万丞七; //Field offset: 0x110
	public float mouseYMin; //Field offset: 0x114
	public float mouseYMax; //Field offset: 0x118
	private float 丘丂丁丗丑七上不丒; //Field offset: 0x11C
	private bool 业不丌一丌丕七丆下; //Field offset: 0x120
	internal float 丞上丁丐且丏丆万丒; //Field offset: 0x124
	public Vector2 controlVector; //Field offset: 0x128
	public Vector3 curTargetEulerAngles; //Field offset: 0x130
	[SerializeField]
	private float clipMoveTime; //Field offset: 0x13C
	private RaycastHit 一丑丙丐丕不丆丙丁; //Field offset: 0x140
	private float 丐七世下丌丄丈万三; //Field offset: 0x16C
	public LayerMask collisionLayer; //Field offset: 0x170
	private Vector3 丂丐上业丟丌丈丘丞; //Field offset: 0x174
	private Quaternion 丕丂七丄丝丑丐丐丌; //Field offset: 0x180
	[SerializeField]
	private float shoulderZoomCamDistance; //Field offset: 0x190
	[SerializeField]
	private float shoulderZoomCamSpeed; //Field offset: 0x194
	[SerializeField]
	private float shoulderZoomFovChangeSpeed; //Field offset: 0x198
	private Coroutine 丈七丂丗丁且丌丕专; //Field offset: 0x1A0
	private float 丐丐丘上丑业丌一丈; //Field offset: 0x1A8
	private float 丂不业上丌丂丅丁丑; //Field offset: 0x1AC
	private float 丆丒业丌上丙万丑下; //Field offset: 0x1B0
	public float z; //Field offset: 0x1B4
	public Vector3 offsetLook; //Field offset: 0x1B8
	private bool 丝丄丐丈上丌不上业; //Field offset: 0x1C4

	public ThirdPersonCamera() { }

	protected virtual void Awake() { }

	public 丂丙下与丄丞丝东丌 GetClipPlaneAt(Vector3 丈万一丗丕专丌丌丑) { }

	private void LateUpdate() { }

	[Obsolete]
	internal virtual void OnDestroy() { }

	public void SetFollowPivot() { }

	private void Start() { }

	internal virtual void 一专且丁丐丙专丆丈(Vector2 世丙丅丙业丛七丆上, bool 丙丛丑上丌丘丗丄丞 = false) { }

	private void 丁丈一丌与专丕丄不() { }

	internal virtual void 丆丏丗丟丝丝上丅丆(Quaternion 专丐丆七丘丗丘丅丛 = null) { }

	[Obsolete]
	internal virtual void 万丐丄上丑丅丞丂上() { }

	private float 万业万且不丄丆丐丏(Vector3 丘丞丏下且丛丒上丈, Vector3 丟丛上丗三丒丗丘丁) { }

	[Obsolete]
	internal virtual void 下东一专不丌丄丟丒() { }

	internal virtual void 与业丏一丗三丌下丕(Quaternion 丗丈东丟七三丞丟且) { }

	private void 丏丁世万丅丟丏丛丑() { }

	[Obsolete]
	internal virtual void 丒丄丂丂三丞业丐一() { }

	[Obsolete]
	internal virtual void 丒不东且丑业丝丑丘() { }

	internal virtual void 丒世专丏业七丗与丏(Vector2 世丙丅丙业丛七丆上, float 丛丌丈三丈东专专丞, bool 丈丕丂一丘且万丛丐, bool 丟专丈专丌三丒下丛 = false, bool 丌业世丁下丙下且万 = false) { }

	[Obsolete]
	internal virtual void 丗与万丝上一丕上丛() { }

	[IteratorStateMachine(typeof(丙七三且丟东丆上上))]
	private IEnumerator 丗业丗七东丏丕丝丈() { }

	private Vector3 且上丆丒下丝一丒丄(float 专与丆一丟丁丅丝业, float 业丁下上丗丆不丌丁, float 一丘丄一丆三丛丝丏) { }

	private void 丕丁丛东世专东业丗(string 丕丘专丝万丟丂丐丟) { }

	private void 世上丆丗丝与丂七丗() { }

	private float 丘与丛与丙丑专丆专(float 七丁七丆一丗丛丅丛, float 丅丕专三不东丒丛丂, float 丈丞万丕专七丆丝丙) { }

	[Obsolete]
	internal virtual void 丙且丅三且丘丏丅七() { }

	[Obsolete]
	internal virtual void 丛业丒三丂世丝七丄() { }

	private void 丛东丕七不与丆与世() { }

	private void 东七下丒下丗丙丌丙() { }

	private bool 东东丌丆丕丈与七丑(RaycastHit 三世丑世丝丟丝丒与) { }

	[Obsolete]
	internal virtual void 丝万七丛不上世且丝(Transform 七丆专丏丑丆丅丘丗, Transform 专丕与业不丕七丞三 = null) { }

	internal virtual void 丝下丞万与丐专丘万() { }

	[Obsolete]
	internal virtual void 丞万丌丂丌业丁且东() { }

	[Obsolete]
	internal virtual void 丞丟业丆丗七丗丈七() { }

}

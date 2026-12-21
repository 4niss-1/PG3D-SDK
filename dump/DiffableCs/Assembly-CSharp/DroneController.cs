//Type is in global namespace

internal class DroneController : VTableHolder, 丂丘东丈三丏专丈专
{
	[CompilerGenerated]
	private sealed class 丟与丌丁丒与丟丛丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DroneController <>4__this; //Field offset: 0x20
		private GameObject <closestTargetObj>5__2; //Field offset: 0x28
		private float <closestTarget>5__3; //Field offset: 0x30
		private IEnumerator<Transform> <>7__wrap3; //Field offset: 0x38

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
		public 丟与丌丁丒与丟丛丛(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[HideInInspector]
	public PhotonView photonView; //Field offset: 0x30
	public GameObject droneModel; //Field offset: 0x38
	public Animation droneAnimation; //Field offset: 0x40
	public GameObject deactivationEffect; //Field offset: 0x48
	[SerializeField]
	internal Player_move_c owner; //Field offset: 0x50
	public Transform target; //Field offset: 0x58
	private 万丕三下丞丛世丄丑 业丂与丕丕丛且专一; //Field offset: 0x60
	public float maxSpeed; //Field offset: 0x68
	public float acceleration; //Field offset: 0x6C
	public float rotationSpeed; //Field offset: 0x70
	public float maxRadiusScanTarget; //Field offset: 0x74
	public float maxTimerScanTargetIdle; //Field offset: 0x78
	public float maxTimerShot; //Field offset: 0x7C
	private float 与上丝上丌丑丂丝上; //Field offset: 0x80
	private float 上东专丆丑上七丝业; //Field offset: 0x84
	public AudioClip shotClip; //Field offset: 0x88
	private bool 丛世万丏丅与上丕丐; //Field offset: 0x90
	private GameObject 丞丅丆丆丅丟丌万业; //Field offset: 0x98
	private float 丟丄丒万专丙且丄丙; //Field offset: 0xA0
	private string 丌三丝丂丅丘丗丂丙; //Field offset: 0xA8
	private bool 东一上丆丑丙丛不丕; //Field offset: 0xB0
	private AudioSource 丅且丁一丗下丟丈丏; //Field offset: 0xB8
	private float 丐丂丝与万七丞丁丂; //Field offset: 0xC0
	private Vector3 丞丟一丞丘与丒丐丙; //Field offset: 0xC4
	private bool 丛丂丄专丆上上三丑; //Field offset: 0xD0
	private Vector3 丁东丙丈业下七一业; //Field offset: 0xD4
	private Quaternion 万丘丞丘丑丕丛丆丑; //Field offset: 0xE0

	public bool 专丗丆丈丏三丆丝丏
	{
		 get { } //Length: 152
	}

	internal DroneController() { }

	private void Awake() { }

	public void Deactivate() { }

	public void Destroy() { }

	public bool get_isMine() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnPhotonSerializeView(丛不丞丟丙丗且丗下 三丟世丛世万丒下业, 丑一业丂丛丁专丛万 丏丟丈不下一丏三丘) { }

	public void SetParameters(万丕三下丞丛世丄丑 丏丟丈不下一丏三丘) { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(丟与丌丁丒与丟丛丛))]
	private IEnumerator 丁丘且丐上丟东丒丏() { }

	private void 上丕丕三丈丌与七丄(Vector3 丈丁丑丐丛丘丆一东) { }

	internal void 不七丄专丆上业上万() { }

	private bool 丏上丄丒业丑丂丕丒(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万) { }

	private void 丐上丐丘世丘丄丞丆() { }

	private void 东专丛丛下丏丅三丂() { }

}

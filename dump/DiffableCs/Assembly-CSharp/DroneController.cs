//Type is in global namespace

internal class DroneController : VTableHolder, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 专丌丞丝丙七三业且 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DroneController <>4__this; //Field offset: 0x20
		private GameObject <closestTargetObj>5__2; //Field offset: 0x28
		private float <closestTarget>5__3; //Field offset: 0x30
		private IEnumerator<Transform> <>7__wrap3; //Field offset: 0x38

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
		public 专丌丞丝丙七三业且(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[HideInInspector]
	public PhotonView photonView; //Field offset: 0x30
	public GameObject droneModel; //Field offset: 0x38
	public Animation droneAnimation; //Field offset: 0x40
	public GameObject deactivationEffect; //Field offset: 0x48
	[SerializeField]
	internal Player_move_c owner; //Field offset: 0x50
	public Transform target; //Field offset: 0x58
	private 东三专丂与与丂丅丞 丗丝丞上丄丘下丗丏; //Field offset: 0x60
	public float maxSpeed; //Field offset: 0x68
	public float acceleration; //Field offset: 0x6C
	public float rotationSpeed; //Field offset: 0x70
	public float maxRadiusScanTarget; //Field offset: 0x74
	public float maxTimerScanTargetIdle; //Field offset: 0x78
	public float maxTimerShot; //Field offset: 0x7C
	private float 丛丟专丛丐万丑业丗; //Field offset: 0x80
	private float 丌东丙丅丑丝与与一; //Field offset: 0x84
	public AudioClip shotClip; //Field offset: 0x88
	private bool 丛且丝七丗与世三丆; //Field offset: 0x90
	private GameObject 丄丈丕丐七不丒丙丐; //Field offset: 0x98
	private float 下丝七丗业丁丒三一; //Field offset: 0xA0
	private string 上丐东不丟丒丕一丁; //Field offset: 0xA8
	private bool 七丂丑丁丘七丕丏丂; //Field offset: 0xB0
	private AudioSource 丁丒一丆七与丒丗丏; //Field offset: 0xB8
	private float 丒丌丁且丐一丕丏丗; //Field offset: 0xC0
	private Vector3 丟丄丈丑丐丈东丒世; //Field offset: 0xC4
	private bool 丌丝且且丝一丒丗丑; //Field offset: 0xD0
	private Vector3 丐丌丟丑丑丈丆丕一; //Field offset: 0xD4
	private Quaternion 丏丏丟一丗丕丕七丗; //Field offset: 0xE0

	public bool 丟丟丘丘专三丘一丁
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

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnPhotonSerializeView(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞, 丆一三丑丞业专丈丒 丝丙不且一七上东丅) { }

	public void SetParameters(东三专丂与与丂丅丞 丝丙不且一七上东丅) { }

	private void Start() { }

	private void Update() { }

	[IteratorStateMachine(typeof(专丌丞丝丙七三业且))]
	private IEnumerator 丁与丌丟丅丒上丑丑() { }

	internal void 丁丙三上世丞丌专专() { }

	private void 丈丙丁上与丂丑丝与() { }

	private bool 丌丂丝丂丘上丛丘专(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑) { }

	private void 丒专丐丘丗东丂丘丈() { }

	private void 业不三丏丗丘丘丄万(Vector3 三万专丕丁丄丞丑一) { }

}

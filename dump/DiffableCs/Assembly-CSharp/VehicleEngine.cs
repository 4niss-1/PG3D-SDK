//Type is in global namespace

public class VehicleEngine : TransportEngineBase
{
	[CompilerGenerated]
	private sealed class 不专丕丆丏不丐丑七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleEngine <>4__this; //Field offset: 0x20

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
		public 不专丕丆丏不丐丑七(int <>1__state) { }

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

	private const int 丈丆丆七丛丏万丈丞; //Field offset: 0x0
	public float carGrip; //Field offset: 0x70
	public Rigidbody carRigidbody; //Field offset: 0x78
	public Transform CenterOfMass; //Field offset: 0x80
	private bool 上丘下不七丙下丂丅; //Field offset: 0x88
	internal int 丝丟三丐丞丈世与世; //Field offset: 0x8C
	public float dotProd; //Field offset: 0x90
	public float gearChangeTime; //Field offset: 0x94
	public float gearTime; //Field offset: 0x98
	public float gearTorque; //Field offset: 0x9C
	[Header("Input")]
	public float horizontal; //Field offset: 0xA0
	public bool isBrake; //Field offset: 0xA4
	private bool 上丕七丟专丈万一上; //Field offset: 0xA5
	public bool isGrounded; //Field offset: 0xA6
	public float maxSpeed; //Field offset: 0xA8
	public GameObject[] sideColliders; //Field offset: 0xB0
	public float startAssistance; //Field offset: 0xB8
	public float startAssistanceStopSpeed; //Field offset: 0xBC
	[SerializeField]
	private float prewarmAssistTimeAction; //Field offset: 0xC0
	[SerializeField]
	private float prewarmAssistTimeGetting; //Field offset: 0xC4
	internal float 业丞上东丙丏业七上; //Field offset: 0xC8
	private float 东丟丏丕丒丕丒世与; //Field offset: 0xCC
	public float torque; //Field offset: 0xD0
	public GameObject unflipCollider; //Field offset: 0xD8
	[SerializeField]
	private VehicleController vehicleController; //Field offset: 0xE0
	public float vertical; //Field offset: 0xE8
	[Header("View")]
	public VehicleView view; //Field offset: 0xF0
	private WheelHit 丑丞万丝一世丂七丛; //Field offset: 0xF8
	protected float 丄丆丏丁丁丐丗丘东; //Field offset: 0x140
	[Header("Phisics Paramas")]
	public float wheelSteerAngle; //Field offset: 0x144
	public WheelCollider[] wheels; //Field offset: 0x148
	private float 丗且丝东丗丁丘丝丁; //Field offset: 0x150
	private float 一丛丑丄丄丘且且丕; //Field offset: 0x154
	internal float 业下丝下专与丟东丒; //Field offset: 0x158
	internal float 三丕丛专且丗丛丗丝; //Field offset: 0x15C
	internal float 丁丈丐丙丛丕丌世丄; //Field offset: 0x160
	private int 三丒丘丏丆上丆丆上; //Field offset: 0x164
	private string 上丆下丝丆七一丁丒; //Field offset: 0x168
	private Coroutine 丆丌丁东且丈丆丂丅; //Field offset: 0x170

	protected bool 一不丙一丌不丝丗世
	{
		 get { } //Length: 12
	}

	 VehicleController 世丙且丕下万丑业下
	{
		 get { } //Length: 8
	}

	internal virtual float 丞丐丝丑东世丂丘丌
	{
		internal get { } //Length: 9
	}

	public VehicleEngine() { }

	protected virtual void Awake() { }

	private void Start() { }

	private void Update() { }

	private void 丄丁一丒一丅业丝丒() { }

	internal void 丅业上丘专丑丂不丙(float 丌丙丁丏专丛一丈世, float 东与丕丆专丞东且万, float 丛丅丂万丙丅一丑丑) { }

	private void 三世丟丏三丘丏丛三() { }

	protected override void 上且丘不下丝丂丗丅() { }

	private void 上丞丘丗三下业丙丛() { }

	protected override void 与丝东与东且丂丌丗() { }

	protected override void 丏万丆七业丞丕专东() { }

	internal override void 丏东丕丆丏丌丟丈不() { }

	internal void 丗下且丑丟丟丙丂丘(string 业丘上上丆专专专一, int 业丗不世丝丅丘丏丒, bool 丂丕丄丗丒一上丙丈) { }

	internal void 丕丞不丌丑丟丛且丘() { }

	[IteratorStateMachine(typeof(不专丕丆丏不丐丑七))]
	private IEnumerator 世丗丅丒与丟丏丞东() { }

	 VehicleController 丘丟丄丗业丗丏丁七() { }

	protected bool 丛下丑丞一丌丕专丑() { }

	private void 东丂丗丕业丑与与丟() { }

	protected override void 丝丏世丈丘丟丅丘丄() { }

	internal virtual float 丟丄上丑万丆专丝丂() { }

}

//Type is in global namespace

public class VehicleView : TransportViewBase
{
	[CompilerGenerated]
	private sealed class 东世丕下丙万丁丅上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleView <>4__this; //Field offset: 0x20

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
		public 东世丕下丙万丁丅上(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丞丁下不丞丗三七丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleView <>4__this; //Field offset: 0x20
		private Color <col>5__2; //Field offset: 0x28
		private float <f>5__3; //Field offset: 0x38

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
		public 丞丁下不丞丗三七丞(int <>1__state) { }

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

	private Material 万世东丄丘东且丘丂; //Field offset: 0xB0
	public GameObject[] brakeHalo; //Field offset: 0xB8
	private bool 丐丝与丞上世且丈丈; //Field offset: 0xC0
	public Material carMat; //Field offset: 0xC8
	public Renderer[] carRenderers; //Field offset: 0xD0
	public LayerMask ground; //Field offset: 0xD8
	private RaycastHit 丒丑与丅丕丒上上一; //Field offset: 0xDC
	private bool 万丏丆下丕下丄丏丘; //Field offset: 0x108
	private Vector3[] 专下业丌丐不丌一三; //Field offset: 0x110
	private bool 与丑丟丑丐丟丛丑丕; //Field offset: 0x118
	public ParticleSystem[] particles; //Field offset: 0x120
	[Header("Visual Paramas")]
	public Color[] randomColors; //Field offset: 0x128
	public float ressoreLength; //Field offset: 0x130
	public Transform[] steerWheelsVisuals; //Field offset: 0x138
	public GameObject[] trailParticles; //Field offset: 0x140
	public float wheelRadius; //Field offset: 0x148
	public Renderer[] wheelRenderers; //Field offset: 0x150
	public Transform[] wheelVisuals; //Field offset: 0x158
	[Tooltip("установить если нужно чтобы колеса анимировались вместо вращения")]
	public bool IsAnimatedWheels; //Field offset: 0x160
	[SerializeField]
	private bool isDisableStoppingAnimation; //Field offset: 0x161
	[SerializeField]
	private float minSpeedAnimation; //Field offset: 0x164
	private List<Animation> 丝丂丛七业七丝三万; //Field offset: 0x168
	public float AnimationSpeedMultipler; //Field offset: 0x170
	private Single[] 丒丈与丁七丌丌丄丈; //Field offset: 0x178
	[SerializeField]
	private List<Animation> otherAnimationToStopWhenKilled; //Field offset: 0x180
	[SerializeField]
	private GameObject[] disableForRacingObjects; //Field offset: 0x188
	private Dictionary<Transform, VehicleWheelVisualParameters> 丘丛丘丑丅不世丄一; //Field offset: 0x190
	internal int 丂三丁丑专丁下且丕; //Field offset: 0x198
	private bool 丄上下丒丄丛东丈专; //Field offset: 0x19C
	private float 丞丘专世丂且丛丞一; //Field offset: 0x1A0

	public private float 丄丑丛一专丗一丑丅
	{
		 get { } //Length: 9
		private set { } //Length: 9
	}

	internal virtual Material 世丞丝世丙丄丁一万
	{
		internal get { } //Length: 51
	}

	public VehicleView() { }

	protected virtual void Awake() { }

	public void ChangeSkin() { }

	public float get_deltaWheelPos() { }

	public void Stop() { }

	public void UpdateVisuals(bool 丏万丈丞丁专丘与三, float 万丙上丗丙丅七丄丕, float 丝丆丘且业业丐丆丁, float 丛丅丕三与业丆丞丁, bool 丞丌丒丈丑一丕丛丌, bool 不丂丒万且丅不不专 = false) { }

	internal virtual Material 一丐且丂与不丄丟丂() { }

	internal void 一丞三丒业七且丏丅() { }

	private void 丄丁一丒一丅业丝丒() { }

	private void 丅七丑下且丝丄丑丛(float 丛丅丕三与业丆丞丁, bool 丏万丈丞丁专丘与三, bool 丞丌丒丈丑一丕丛丌, bool 不丂丒万且丅不不专 = false) { }

	[IteratorStateMachine(typeof(丞丁下不丞丗三七丞))]
	private IEnumerator 丆丐且与世丆丏不丝() { }

	[IteratorStateMachine(typeof(东世丕下丙万丁丅上))]
	private IEnumerator 丆丟丞与七万丐丒丁() { }

	internal void 丈东三丈专丂丁丅丝(int 丗东万丗且与丂丙丒) { }

	internal virtual void 三不三丄一丒与丄丄(float 七且东丗丙丕万丌丐) { }

	internal virtual void 上万丑丈丏丌丙不丐() { }

	private void 下丗丗业丑丗丙丏三(bool 丏万丈丞丁专丘与三, float 万丙上丗丙丅七丄丕, float 丝丆丘且业业丐丆丁) { }

	private void 丏不三与丆丝丟一丁() { }

	private void 丏业且丞丞丕七三丈(float 丒丂丐丘丂三丅丐丕) { }

	private void 且丁丆与与丂万丘与(bool 丏万丈丞丁专丘与三, float 万丙上丗丙丅七丄丕, float 丝丆丘且业业丐丆丁) { }

	private void 丞丘丏丏三丁丁不丞() { }

}

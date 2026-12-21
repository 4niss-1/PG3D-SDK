//Type is in global namespace

internal sealed class WeaponChargeShield : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<RaycastHit> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丒业不一丞万专丆东(RaycastHit hit, RaycastHit raycastHit) { }

	}

	[CompilerGenerated]
	private sealed class 丂丕丄丝丄丂丅丌三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponChargeShield <>4__this; //Field offset: 0x20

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
		public 丂丕丄丝丄丂丅丌三(int <>1__state) { }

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

	public Collider shieldCollider; //Field offset: 0x50
	[SerializeField]
	private float protectionAngle; //Field offset: 0x58
	[SerializeField]
	internal float energyDamageMutiplier; //Field offset: 0x5C
	[SerializeField]
	private ParticleSystem protectPartile; //Field offset: 0x60
	[SerializeField]
	private float protectParticleShowTime; //Field offset: 0x68
	[SerializeField]
	private GameObject destroyParticlesObj; //Field offset: 0x70
	private GameObject 世与与丒丕丑万万世; //Field offset: 0x78
	internal WeaponSounds 三丞丂丆三业专丂丈; //Field offset: 0x80
	[CompilerGenerated]
	private bool <上丂丕丗三丆万丛丗>k__BackingField; //Field offset: 0x88
	public float speedMultiplier; //Field offset: 0x8C
	private Coroutine 丈丞上一丘丞丐丞丐; //Field offset: 0x90

	internal bool 丐丞不不丙世丐丅丌
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public WeaponChargeShield() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	internal void 丁丈业业丕世一丞丟() { }

	private bool 丁世三丄七万业丑七() { }

	internal void 丂业丗万丈东丅东下() { }

	private void 七丅七不三丘丈丆丝() { }

	[CompilerGenerated]
	internal bool 丅丙丕东丈且丛且丄() { }

	internal bool 万万丑专丁业丟丑丟(Collider 业丝上丏万丂丙丒上) { }

	private bool 万万丑专丁业丟丑丟(Vector3 丅丝丒且东一丐丟丐) { }

	[IteratorStateMachine(typeof(丂丕丄丝丄丂丅丌三))]
	private IEnumerator 下上丄丗业业丒世丏() { }

	[CompilerGenerated]
	private void 丝下丌与东七丐丟丁(bool 丒丂丐丘丂三丅丐丕) { }

	internal static bool 丞业万三与专业丆上(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, Collider 业丝上丏万丂丙丒上, Vector3 丈丁丑丐丛丘丆一东, float 丟丄丒万专丙且丄丙 = 0, string 丕丘专丝万丟丂丐丟 = "") { }

}

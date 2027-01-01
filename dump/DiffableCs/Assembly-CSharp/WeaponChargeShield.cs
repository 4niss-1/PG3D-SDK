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

		internal int 东与丕丂丄丟丏丛丈(RaycastHit hit, RaycastHit raycastHit) { }

	}

	[CompilerGenerated]
	private sealed class 世丁下东丙下丌丐三 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponChargeShield <>4__this; //Field offset: 0x20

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
		public 世丁下东丙下丌丐三(int <>1__state) { }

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
	private GameObject 丕下且丅与七丙下丞; //Field offset: 0x78
	internal WeaponSounds 丁三丞丂丞与丝丞丝; //Field offset: 0x80
	[CompilerGenerated]
	private bool <丅专丏专下丈下丙丄>k__BackingField; //Field offset: 0x88
	public float speedMultiplier; //Field offset: 0x8C
	private Coroutine 七丄丂丛丛丈丙东丈; //Field offset: 0x90

	internal bool 丌丒丂下丞丝东丂丟
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public WeaponChargeShield() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	internal void 一丑一丁丙丛丁上丏() { }

	internal void 七丅世丁丟丆丄世丛() { }

	[IteratorStateMachine(typeof(世丁下东丙下丌丐三))]
	private IEnumerator 七丙不丟丅丝丆丆丆() { }

	private void 丐丆丒万与三三丛丕() { }

	[CompilerGenerated]
	private void 东丑上专专丂万丄专(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal bool 东且万丗下上丌丑三() { }

	internal bool 丝丒万丛丅丒一丕三(Collider 业业丐丆专丁东丆三) { }

	private bool 丝丒万丛丅丒一丕三(Vector3 丞丏丐丆业万丙丌丑) { }

	private bool 丞不丐丁丕不不丘上() { }

	internal static bool 丞丙丟三与丄丞丆七(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, Collider 业业丐丆专丁东丆三, Vector3 三万专丕丁丄丞丑一, float 下丝七丗业丁丒三一 = 0, string 东与丑三丅丘业世东 = "") { }

}

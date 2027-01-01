//Type is in global namespace

internal sealed class TurretControllerScene_Minigun : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<RaycastHit> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 一与东下丅专丟世丞(RaycastHit hit, RaycastHit raycastHit) { }

	}

	[CompilerGenerated]
	private sealed class 丒丟丘业且丕下丏三 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene_Minigun <>4__this; //Field offset: 0x30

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
		public 丒丟丘业且丕下丏三(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[Header("Minigun settings")]
	public ParticleSystem gunFlash; //Field offset: 0x2A0
	public Rotator rotator; //Field offset: 0x2A8
	public AudioClip shotClip; //Field offset: 0x2B0
	public Transform shotPoint; //Field offset: 0x2B8
	public Transform shotPoint2; //Field offset: 0x2C0
	public Vector3 maxSpeedRotator; //Field offset: 0x2C8
	public Vector3 downSpeedRotator; //Field offset: 0x2D4
	public float dissipation; //Field offset: 0x2E0
	private Coroutine 专一丕不丘下丕丐上; //Field offset: 0x2E8

	public TurretControllerScene_Minigun() { }

	public override void Deactivate() { }

	protected override void 下丑专丙丝下丐丄丘() { }

	[IteratorStateMachine(typeof(丒丟丘业且丕下丏三))]
	private IEnumerable 不丌丐世东七丟东丁(float 东丄三丑丁丁丌丏丙) { }

	protected override void 业丑丒丏丞丕不专不() { }

}

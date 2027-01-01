//Type is in global namespace

internal sealed class TurretController_Minigun : TurretController_Tower
{
	[CompilerGenerated]
	private sealed class 世丒丟业丛业丟丑丁 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretController_Minigun <>4__this; //Field offset: 0x30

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
		public 世丒丟业丛业丟丑丁(int <>1__state) { }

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

	private const float 丁专丐丗专下专七丏; //Field offset: 0x0
	[Header("Minigun settings")]
	public ParticleSystem gunFlash; //Field offset: 0x1F8
	public Rotator rotator; //Field offset: 0x200
	public AudioClip shotClip; //Field offset: 0x208
	public Transform shotPoint; //Field offset: 0x210
	public Transform shotPoint2; //Field offset: 0x218
	private float 丞丁丅一丌丐且万丒; //Field offset: 0x220
	private float 与丘丆丗三且丞七丑; //Field offset: 0x224
	private float 丝专丝一丆丂专丗且; //Field offset: 0x228
	[Header("Select tracer type")]
	[SerializeField]
	private 丝七丄且丛丛业且丄 bulletTracer; //Field offset: 0x22C
	private Coroutine 专一丕不丘下丕丐上; //Field offset: 0x230

	protected override bool 业丄丙丐丄世丞丆丐
	{
		 get { } //Length: 11
	}

	public TurretController_Minigun() { }

	private void 丁不丞且丂丝丘东七() { }

	protected override bool 万丗丒丈丂业丈一丟() { }

	protected override void 下丑专丙丝下丐丄丘() { }

	[IteratorStateMachine(typeof(世丒丟业丛业丟丑丁))]
	private IEnumerable 不丌丐世东七丟东丁(float 东丄三丑丁丁丌丏丙) { }

	protected override Vector3 丐丛丆丛丂丏丞丟丐() { }

	protected override void 世丞丗丄丝丟丞三丂(Vector3 上丁丈丆与丄丒丟丟) { }

	protected override void 业丑丒丏丞丕不专不() { }

}

//Type is in global namespace

internal sealed class TurretController_Minigun : TurretController_Tower
{
	[CompilerGenerated]
	private sealed class 丛三丆丅上丞且下丗 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretController_Minigun <>4__this; //Field offset: 0x30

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
		public 丛三丆丅上丞且下丗(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const float 丌丞东丟丙丒丒丑丝; //Field offset: 0x0
	[Header("Minigun settings")]
	public ParticleSystem gunFlash; //Field offset: 0x1F8
	public Rotator rotator; //Field offset: 0x200
	public AudioClip shotClip; //Field offset: 0x208
	public Transform shotPoint; //Field offset: 0x210
	public Transform shotPoint2; //Field offset: 0x218
	private float 丏与且丝丒与丐七丘; //Field offset: 0x220
	private float 且丛丛丘丙丑不丗丆; //Field offset: 0x224
	private float 丝上丏一丑世丄丗丒; //Field offset: 0x228
	[Header("Select tracer type")]
	[SerializeField]
	private 不不丈且丙下七丞丘 bulletTracer; //Field offset: 0x22C
	private Coroutine 丐丗一丝丂三世丁丛; //Field offset: 0x230

	protected virtual bool 上一丌七丄丘丏且一
	{
		 get { } //Length: 11
	}

	public TurretController_Minigun() { }

	private void 七丛丒丄丒一一三丏() { }

	[IteratorStateMachine(typeof(丛三丆丅上丞且下丗))]
	private IEnumerable 丄丅丐东丁上丒丑丌(float 世专丏丘丌下业与丄) { }

	protected virtual void 丆丁一不专专世丅万() { }

	protected virtual bool 丆业丏东丁丁丄业专() { }

	protected virtual Vector3 不丂上丂一丆且丘丌() { }

	protected virtual void 丒三丘丆丛一东专丐() { }

	protected virtual void 丞世不不丈丂丑不专(Vector3 丝丏丙三万不世丞丄) { }

}

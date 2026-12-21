//Type is in global namespace

internal sealed class TurretControllerScene_Flamethrower : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 世与业丄上丘丈丝万 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene_Flamethrower <>4__this; //Field offset: 0x30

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
		public 世与业丄上丘丈丝万(int <>1__state) { }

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

	[Header("Flamethrower settings")]
	public ParticleSystem gunFlash; //Field offset: 0x2A0
	public AudioClip shotClip; //Field offset: 0x2A8
	public Transform shotPoint; //Field offset: 0x2B0
	public Transform shotPoint2; //Field offset: 0x2B8
	public float damageAngle; //Field offset: 0x2C0
	private Coroutine 丐丗一丝丂三世丁丛; //Field offset: 0x2C8

	public TurretControllerScene_Flamethrower() { }

	[IteratorStateMachine(typeof(世与业丄上丘丈丝万))]
	private IEnumerable 丄丅丐东丁上丒丑丌(float 世专丏丘丌下业与丄) { }

	protected virtual void 丒三丘丆丛一东专丐() { }

}

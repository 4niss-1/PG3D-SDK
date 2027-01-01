//Type is in global namespace

internal sealed class TurretControllerScene_Flamethrower : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 业丅专世一丙丑丅丝 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene_Flamethrower <>4__this; //Field offset: 0x30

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
		public 业丅专世一丙丑丅丝(int <>1__state) { }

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

	[Header("Flamethrower settings")]
	public ParticleSystem gunFlash; //Field offset: 0x2A0
	public AudioClip shotClip; //Field offset: 0x2A8
	public Transform shotPoint; //Field offset: 0x2B0
	public Transform shotPoint2; //Field offset: 0x2B8
	public float damageAngle; //Field offset: 0x2C0
	private Coroutine 专一丕不丘下丕丐上; //Field offset: 0x2C8

	public TurretControllerScene_Flamethrower() { }

	[IteratorStateMachine(typeof(业丅专世一丙丑丅丝))]
	private IEnumerable 不丌丐世东七丟东丁(float 东丄三丑丁丁丌丏丙) { }

	protected override void 业丑丒丏丞丕不专不() { }

}

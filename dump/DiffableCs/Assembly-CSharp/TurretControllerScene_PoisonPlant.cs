//Type is in global namespace

internal sealed class TurretControllerScene_PoisonPlant : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 丂丙丟丞丈丁丆与丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_PoisonPlant <>4__this; //Field offset: 0x20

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
		public 丂丙丟丞丈丁丆与丑(int <>1__state) { }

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

	[Header("PoisonPlant")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x2A0
	[SerializeField]
	private GameObject chargePrefab; //Field offset: 0x2A8
	[SerializeField]
	private float chargeSpeed; //Field offset: 0x2B0
	public Transform shotPoint; //Field offset: 0x2B8
	public float angle; //Field offset: 0x2C0

	public TurretControllerScene_PoisonPlant() { }

	[IteratorStateMachine(typeof(丂丙丟丞丈丁丆与丑))]
	private IEnumerator 丅丕世丞业丐丞不丁() { }

	protected override void 业丑丒丏丞丕不专不() { }

}

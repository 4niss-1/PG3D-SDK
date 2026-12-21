//Type is in global namespace

internal sealed class TurretControllerScene_BoomerangRocketLauncher : TurretControllerScene_Tower
{
	private enum 专丘下丙丞丄七丟丑 : int
	{
		ReadyForShot = 0,
		Shooting = 1,
		Reloading = 2,
	}

	[CompilerGenerated]
	private sealed class 世丕不世上三万丏丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_BoomerangRocketLauncher <>4__this; //Field offset: 0x20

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
		public 世丕不世上三万丏丏(int <>1__state) { }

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

	[Header("Boomerang Rocketslauncher settings")]
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x2A0
	[SerializeField]
	private GameObject rocketPrefab; //Field offset: 0x2A8
	[SerializeField]
	private float rocketSpeed; //Field offset: 0x2B0
	[SerializeField]
	private GameObject currentRocket; //Field offset: 0x2B8
	[SerializeField]
	internal float deltaY; //Field offset: 0x2C0
	private ShurikenMovementTurretRocket 丙丙三业丛丁丄丄丕; //Field offset: 0x2C8
	private ShurikenAttackTurretRocket 丏丟三丌丟七丆丐丆; //Field offset: 0x2D0
	private Vector3 丕丕丙丂丂丆丁丐丘; //Field offset: 0x2D8
	[SerializeField]
	private 专丘下丙丞丄七丟丑 currentState; //Field offset: 0x2E4
	private bool 丐丞丟丏一丏丟业丐; //Field offset: 0x2E8

	public TurretControllerScene_BoomerangRocketLauncher() { }

	protected virtual void Start() { }

	public virtual void StartDeactivate(bool 丙丛丐且与下丒丐丗) { }

	protected virtual void Update() { }

	internal void 万世丝丌丞丁业丆丁() { }

	private void 与不丏丗丙与丒不丕() { }

	protected virtual void 丐上丐丘世丘丄丞丆() { }

	private float 丒丆东世丕丏丛专丐() { }

	protected virtual void 丒三丘丆丛一东专丐() { }

	[IteratorStateMachine(typeof(世丕不世上三万丏丏))]
	private IEnumerator 且丑丘丌专丙丈七丐() { }

	private void 世万丛一丄丄丙万与() { }

	internal void 世丗丘丞三丙世丌世() { }

	protected virtual void 业丐丒三丗万丂世丆() { }

	protected virtual void 丝丁东万丌丟丄丝丄() { }

}

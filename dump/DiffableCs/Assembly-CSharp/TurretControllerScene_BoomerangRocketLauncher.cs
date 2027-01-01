//Type is in global namespace

internal sealed class TurretControllerScene_BoomerangRocketLauncher : TurretControllerScene_Tower
{
	[CompilerGenerated]
	private sealed class 一业专丟丁丕丝不丕 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_BoomerangRocketLauncher <>4__this; //Field offset: 0x20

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
		public 一业专丟丁丕丝不丕(int <>1__state) { }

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

	private enum 下世丞上丘丂丑丞丁
	{
		ReadyForShot = 0,
		Shooting = 1,
		Reloading = 2,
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
	private ShurikenMovementTurretRocket 世世丄世丅丘一且且; //Field offset: 0x2C8
	private ShurikenAttackTurretRocket 下丐万丗七丘丘丏丌; //Field offset: 0x2D0
	private Vector3 丒丏丐下丐丘丞业丁; //Field offset: 0x2D8
	[SerializeField]
	private 下世丞上丘丂丑丞丁 currentState; //Field offset: 0x2E4
	private bool 专世丌一丌丘丑丈专; //Field offset: 0x2E8

	public TurretControllerScene_BoomerangRocketLauncher() { }

	protected override void Start() { }

	public override void StartDeactivate(bool 丟丅东丏丟丗丙业七) { }

	protected override void Update() { }

	internal void 丄丒丗世丐丙丕丈与() { }

	private float 丄丙业丝七七丂下专() { }

	protected override void 丅万丂七东丅丆专丄() { }

	[IteratorStateMachine(typeof(一业专丟丁丕丝不丕))]
	private IEnumerator 丈与三丝专丙专丟不() { }

	protected override void 丈丙丁上与丂丑丝与() { }

	private void 丈业万三下上与丈业() { }

	internal void 上丞丁丐丟丏不丏丗() { }

	private void 丗丆丐且丞丈一万丗() { }

	protected override void 世世丏丌丘丕下专丂() { }

	protected override void 业丑丒丏丞丕不专不() { }

}

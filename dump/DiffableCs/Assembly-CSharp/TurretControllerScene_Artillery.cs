//Type is in global namespace

internal class TurretControllerScene_Artillery : TurretControllerScene
{
	[CompilerGenerated]
	private sealed class 丌丙世丆下丌丄丘下 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene_Artillery <>4__this; //Field offset: 0x30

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
		public 丌丙世丆下丌丄丘下(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 且业丂丝一七丞万丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_Artillery <>4__this; //Field offset: 0x20
		public Vector2[] attackAngles; //Field offset: 0x28
		public float strenght; //Field offset: 0x30
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x38
		private int <i>5__3; //Field offset: 0x40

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
		public 且业丂丝一七丞万丅(int <>1__state) { }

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

	[Header("Artillery settings")]
	[SerializeField]
	private bool useAnotherTrajektory; //Field offset: 0x200
	[SerializeField]
	protected float missileLaunchSpeed; //Field offset: 0x204
	[SerializeField]
	private int shootSeriesCount; //Field offset: 0x208
	[SerializeField]
	private float shootSeriesDelay; //Field offset: 0x20C
	[SerializeField]
	protected float minRadiusScanTarget; //Field offset: 0x210
	[SerializeField]
	protected Transform shotPoint; //Field offset: 0x218
	[SerializeField]
	private GameObject rocketPrefab; //Field offset: 0x220
	[SerializeField]
	private ParticleSystem gunFlash; //Field offset: 0x228
	[SerializeField]
	private float shootDispersion; //Field offset: 0x230
	[SerializeField]
	private AudioClip shotClip; //Field offset: 0x238
	private bool 丆一丐丗上丏丁丑不; //Field offset: 0x240
	private Coroutine 丝业与丅丞丒丏万世; //Field offset: 0x248
	protected float 丛下丁丄丝东万丐丘; //Field offset: 0x250
	protected float 丅丁丁丒丈丁丂丈上; //Field offset: 0x254
	private float 丘万丟丛丛上丙丟丝; //Field offset: 0x258
	private float 丕丘丛丐丘丁丛丈丂; //Field offset: 0x25C
	private float 丌丛丏与业丘丛丌丞; //Field offset: 0x260
	private float 与丟丏丌业丐丁下且; //Field offset: 0x264
	private Coroutine 专一丕不丘下丕丐上; //Field offset: 0x268

	protected bool 一丑丑丅丙丞七丟世
	{
		 get { } //Length: 24
	}

	private float 丛七一丁业丏丁三三
	{
		 get { } //Length: 4
	}

	public TurretControllerScene_Artillery() { }

	protected override void Awake() { }

	public override void ShotArtillery(Vector2[] 世丆丟三与丝上丒丄) { }

	public override void ShotArtillery(Vector2[] 世丆丟三与丝上丒丄, float 丝丌丟丂丑丑与丆丐) { }

	protected float 一七专丙丑丌世丛世() { }

	internal static float 丁丒丞丕下丂丄七上(Vector3 丗丗不三丙下丂丄丂, Vector3 丒丏丐下丐丘丞业丁, float 东丅丟丙业丒不不丅, bool 丁上丐一丄丌丈丘丄) { }

	internal static float 丂丁与丑一丝丅丌业(Vector3 丗丗不三丙下丂丄丂, Vector3 丒丏丐下丐丘丞业丁) { }

	protected virtual bool 不上丛与丕丌丒与丙() { }

	[IteratorStateMachine(typeof(丌丙世丆下丌丄丘下))]
	private IEnumerable 不丌丐世东七丟东丁(float 东丄三丑丁丁丌丏丙) { }

	private void 丒专丐丘丗东丂丘丈(float 丑丟丂丅万一丕丐丛, float 丌且下丂丌下世丙丈, float 丝丌下三丂三丂丈丙 = 0) { }

	private float 丗丞世东丗且丐丐下() { }

	protected bool 丕丂七与丆一万专丐() { }

	protected float 丙下丌一业七专万丆(bool 丗且万专世丙丝丆上) { }

	protected float 丙下丌一业七专万丆(Transform 世丐不世不东万丘丈) { }

	private void 丟丈丂万丐丝丌丘丘(Vector2[] 世丆丟三与丝上丒丄, float 丝丌下三丂三丂丈丙 = 0) { }

	[IteratorStateMachine(typeof(且业丂丝一七丞万丅))]
	private IEnumerator 丟丏下丞下丐丌丌丄(Vector2[] 世丆丟三与丝上丒丄, float 丝丌下三丂三丂丈丙 = 0) { }

}

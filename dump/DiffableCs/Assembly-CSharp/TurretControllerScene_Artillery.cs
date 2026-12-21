//Type is in global namespace

internal class TurretControllerScene_Artillery : TurretControllerScene
{
	[CompilerGenerated]
	private sealed class 丌丈丆丅不丛上丈下 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public TurretControllerScene_Artillery <>4__this; //Field offset: 0x30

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
		public 丌丈丆丅不丛上丈下(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丛丁上与丁三丆丐且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TurretControllerScene_Artillery <>4__this; //Field offset: 0x20
		public Vector2[] attackAngles; //Field offset: 0x28
		public float strenght; //Field offset: 0x30
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x38
		private int <i>5__3; //Field offset: 0x40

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
		public 丛丁上与丁三丆丐且(int <>1__state) { }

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
	private bool 一丂丗丄丄丁丆丒丞; //Field offset: 0x240
	private Coroutine 万丒丕丂且且丗三东; //Field offset: 0x248
	protected float 丞与丏丌且丙丄世业; //Field offset: 0x250
	protected float 丙一丙丂丛丐业丆三; //Field offset: 0x254
	private float 七丈一业丕三丐丌专; //Field offset: 0x258
	private float 一丆且与丕丛丄丝丒; //Field offset: 0x25C
	private float 丝专丘丈与与丙丈丗; //Field offset: 0x260
	private float 丌丂下东业且业与上; //Field offset: 0x264
	private Coroutine 丐丗一丝丂三世丁丛; //Field offset: 0x268

	protected bool 丅业一下丆下丐丏与
	{
		 get { } //Length: 24
	}

	private float 专丆丘丅丗丐丆万一
	{
		private get { } //Length: 4
	}

	public TurretControllerScene_Artillery() { }

	protected virtual void Awake() { }

	public virtual void ShotArtillery(Vector2[] 丗专丁丙丛丙丝丗丂) { }

	public virtual void ShotArtillery(Vector2[] 丗专丁丙丛丙丝丗丂, float 丆丒七丈丅东且丛业) { }

	private void 丂业一丑丑专丙丁七(Vector2[] 丗专丁丙丛丙丝丗丂, float 丗丝专丛丗与丙三下 = 0) { }

	[IteratorStateMachine(typeof(丌丈丆丅不丛上丈下))]
	private IEnumerable 丄丅丐东丁上丒丑丌(float 世专丏丘丌下业与丄) { }

	internal static float 上丙丒丂与丅丛丙三(Vector3 丑七丝丄三丛世丑丂, Vector3 丕丕丙丂丂丆丁丐丘) { }

	protected float 丌万丙丝丂丕丈丑丘(bool 不丝丌下业三丗丞七) { }

	protected float 丌万丙丝丂丕丈丑丘(Transform 丗丛与丝丂丟业上丗) { }

	private float 专丟世丅丏万不业下() { }

	protected bool 且丑丂丌丐专上丂丗() { }

	[IteratorStateMachine(typeof(丛丁上与丁三丆丐且))]
	private IEnumerator 世丘且丟东业丈丈万(Vector2[] 丗专丁丙丛丙丝丗丂, float 丗丝专丛丗与丙三下 = 0) { }

	protected override bool 丘丄丙东丌东丄丒东() { }

	protected float 业丑丌丁丁东丛丐一() { }

	private void 东专丛丛下丏丅三丂(float 丙与丂上丝专下三丗, float 一丂世一丟丁东丒丝, float 丗丝专丛丗与丙三下 = 0) { }

	internal static float 丟丆丞东丈业丕上丆(Vector3 丑七丝丄三丛世丑丂, Vector3 丕丕丙丂丂丆丁丐丘, float 丁丙且七丛丏世丒丝, bool 丗丑业世世世丕丂丁) { }

}

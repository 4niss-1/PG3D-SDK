//Type is in global namespace

internal class HelicopterController : TransportControllerBase, 丂丘东丈三丏专丈专
{
	[CompilerGenerated]
	private sealed class 丁丑丞丝丛丒万丒丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timeDelay; //Field offset: 0x20
		public HelicopterController <>4__this; //Field offset: 0x28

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
		public 丁丑丞丝丛丒万丒丌(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 上丞东丈丞七东三丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20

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
		public 上丞东丈丞七东三丐(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丐下丝与丅丂且丛丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20
		public string viewId; //Field offset: 0x28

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
		public 丐下丝与丅丂且丛丆(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丑东专丑下且丂丑且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20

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
		public 丑东专丑下且丂丑且(int <>1__state) { }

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

	private const float 丐丕丄东丈丆且上丛; //Field offset: 0x0
	public HelicopterEngine engine; //Field offset: 0xF0
	public HelicopterView view; //Field offset: 0xF8
	public GameObject[] colliders; //Field offset: 0x100
	public HelicopterDeadView deadView; //Field offset: 0x108
	[Header("Sound Params")]
	public AudioSource engineAudioSource; //Field offset: 0x110
	public AudioSource skidAudioSource; //Field offset: 0x118
	public AudioSource freeAudioSource; //Field offset: 0x120
	public AudioSource gravelSource; //Field offset: 0x128
	public AudioClip engineStart; //Field offset: 0x130
	public AudioClip engineOn; //Field offset: 0x138
	public AudioClip engineStop; //Field offset: 0x140
	public AudioClip bump; //Field offset: 0x148
	public AudioClip gear; //Field offset: 0x150
	public AudioClip fire; //Field offset: 0x158
	public AudioClip horn; //Field offset: 0x160
	public AudioClip[] hitSound; //Field offset: 0x168
	public int gears; //Field offset: 0x170
	public float maxSpeed; //Field offset: 0x174
	public float pitchStep; //Field offset: 0x178
	public AnimationCurve pitchCurve; //Field offset: 0x180
	private int 东丏上丄丐三万丌万; //Field offset: 0x188
	public bool isAccelerates; //Field offset: 0x18C
	private float 丞丌丙丈丌不丕丕丘; //Field offset: 0x190
	private float 世丙上一与丙丘丅上; //Field offset: 0x194
	private float 丙东丏业丙上一下丐; //Field offset: 0x198
	private Player_move_c[] 世丈三与丈丁东世丟; //Field offset: 0x1A0
	private Vector3 且丙丌丏丘万丆一丛; //Field offset: 0x1A8
	[CompilerGenerated]
	private FreeplayVehicleSpawnPoint <丞丌丕丏丌东与业世>k__BackingField; //Field offset: 0x1B8
	private bool 丒丂丐上丝丗丁丄丄; //Field offset: 0x1C0
	private float 与丈丆丈丑丏且丒丈; //Field offset: 0x1C4
	private float 丟上专丞上丆东与丕; //Field offset: 0x1C8
	private float 业七上业丗业七专丞; //Field offset: 0x1CC
	private bool 东万世与丄丑一东业; //Field offset: 0x1D0
	private 丘且丄丗三万丘丑丗 丑丅七万下业七丕丈; //Field offset: 0x1D8
	private 丘且丄丗三万丘丑丗 与不上不丂世七丞业; //Field offset: 0x1E0
	private 丘且丄丗三万丘丑丗 丁丟七与丁丗三丞丒; //Field offset: 0x1E8
	private 丘且丄丗三万丘丑丗 丄三世专丏丘丟不丑; //Field offset: 0x1F0
	private 丘且丄丗三万丘丑丗 丘一丟三丑丗丞丘丘; //Field offset: 0x1F8
	private 丘且丄丗三万丘丑丗 上丏下不专丝东东与; //Field offset: 0x200
	private 丘且丄丗三万丘丑丗 下下三与专丈丏丑七; //Field offset: 0x208
	private bool 不丞东七丂七丁丅丆; //Field offset: 0x210
	private float 丛一丁业丞且丄丅丏; //Field offset: 0x214
	[CompilerGenerated]
	private readonly float <丑七丄丙东丗丞丁七>k__BackingField; //Field offset: 0x218
	private Coroutine 专丆丙丟上与丛丕七; //Field offset: 0x220
	private bool 丏万丞丙丝丐丌上且; //Field offset: 0x228

	internal virtual 丂不丌丐丙丙一丂专 丂不丌丐丙丙一丂专
	{
		internal get { } //Length: 6
	}

	internal virtual 丙下专与专丁丒世丛 丄丟丘七丐上且上上
	{
		internal get { } //Length: 6
	}

	internal virtual GameObject[] 下世丈东丞丛丌丘丁
	{
		internal get { } //Length: 8
	}

	internal virtual Player_move_c[] 丏丞丈上与丝东业丙
	{
		internal get { } //Length: 8
	}

	internal virtual Transform 丑丈丗且丛丞一丙丅
	{
		internal get { } //Length: 30
	}

	internal FreeplayVehicleSpawnPoint 丑三丁一下丆丝业万
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal virtual 专丌一丅业上丘七七 专丌一丅业上丘七七
	{
		internal get { } //Length: 6
	}

	internal virtual string 东丅丙七丁丑世与丑
	{
		internal get { } //Length: 44
	}

	internal virtual float 丝丝丞与丄丛不三丏
	{
		[CompilerGenerated]
		internal get { } //Length: 9
	}

	internal virtual 丙下专与专丁丒世丛 丞丏丝丆丟丌丆丒世
	{
		internal get { } //Length: 6
	}

	internal virtual string 丞业丕丟三丂东丛丌
	{
		internal get { } //Length: 44
	}

	internal virtual TransportEngineBase 丟世丞一专丐丁七七
	{
		internal get { } //Length: 8
	}

	internal virtual TransportViewBase 丟丛东丆丛丅丑丝上
	{
		internal get { } //Length: 8
	}

	public HelicopterController() { }

	protected virtual void Awake() { }

	protected void LateUpdate() { }

	protected virtual void OnDestroy() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	protected virtual void Update() { }

	private void 一三丒且丞专万丐东() { }

	[CompilerGenerated]
	internal FreeplayVehicleSpawnPoint 一上丝丂丄丕丛丌专() { }

	internal virtual Transform 一与与万不丐丕丏不() { }

	internal virtual TransportEngineBase 丁世下丘上丐丂且丁() { }

	protected virtual void 丁丝丞丟七丕世三世() { }

	private void 丂不三不三丐丐丒丏() { }

	[IteratorStateMachine(typeof(上丞东丈丞七东三丐))]
	private IEnumerator 丄丏丐丝业不三一丁() { }

	[CompilerGenerated]
	private float 丈万丈下丆丈丂丄下() { }

	[CompilerGenerated]
	private float 上丅丈丘专一下丑丛() { }

	protected virtual void 上丝下丙丛丑万丌丟(int 丁丏丒业丘丈丛世丛) { }

	[IteratorStateMachine(typeof(丑东专丑下且丂丑且))]
	private IEnumerator 上丟三丑丌丘丑丝三() { }

	internal virtual 专丌一丅业上丘七七 下丛丘丕不丄万丆丆() { }

	internal virtual 丂不丌丐丙丙一丂专 丌丁丆丝丑丆丂世丏() { }

	internal virtual 丙下专与专丁丒世丛 丌丅丂一丅丂下专丈() { }

	internal virtual GameObject[] 丌三丘丂一丑丑丛下() { }

	private void 丌丗丅丂不丁丘丘丌() { }

	internal virtual TransportViewBase 丌丞丗丆一丝丕丐下() { }

	private void 不万专三丞且丛专丏() { }

	internal virtual 丙下专与专丁丒世丛 不业丙丞丟丁丟丞下() { }

	private Vector3 与丕丁丌丘丗丌丛七() { }

	[CompilerGenerated]
	private float 丏不丐万丂丘下一丞() { }

	internal void 丑丟丗三且东且丒丄() { }

	[CompilerGenerated]
	private float 专丆东不丗丑丘丟不() { }

	private int 专下丞一一丝丞上丕(float 丐丂丝与万七丞丁丂) { }

	private void 丗专专丙专丘丕一丛(不丐丕丌丑丕万东丈 丌且丁丘丈丗丅丒丅, 丘且丄丗三万丘丑丗 丑丈丈丂丄丟东丁丄) { }

	internal virtual bool 丗丕丗丐丑丌丒丂丁() { }

	[CompilerGenerated]
	internal virtual float 丗丙丆一三丈七丂且() { }

	internal virtual void 丗丞丝与一东丂七丂(丞丑不丛丈丈不不万 丗丕丘丞丙东丟丏世) { }

	[IteratorStateMachine(typeof(丁丑丞丝丛丒万丒丌))]
	protected virtual IEnumerator 丕丆丟不丑丞丐丄丟(float 丂丗丙丗丌万丟丙丗) { }

	internal virtual Player_move_c[] 丕万专丂世上世丘丒() { }

	[CompilerGenerated]
	internal void 丕丙七东丗丂丒丒丙(FreeplayVehicleSpawnPoint 丒丂丐丘丂三丅丐丕) { }

	internal virtual string 丕丛丗专丅万三下一() { }

	internal virtual void 丘丂不下且不万世丁(bool 丑丆世丄万专三下丟) { }

	[CompilerGenerated]
	private float 丘丑丝丁丘与丘丝与() { }

	[CompilerGenerated]
	private float 业丁丞丝丌丐丅业丘() { }

	[IteratorStateMachine(typeof(丐下丝与丅丂且丛丆))]
	protected virtual IEnumerator 丛丏与丅上业专丘丕(string 丏丛世一且丒东丗丏) { }

	private void 丛东下丄丒七丈专下() { }

	private Vector3 东业三丟与世丄且丙() { }

	internal virtual string 丞丝世业丑丗东与一() { }

	private void 丟上丈丏与三下业丐() { }

}

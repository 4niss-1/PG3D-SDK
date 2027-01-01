//Type is in global namespace

internal class HelicopterController : TransportControllerBase, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 丐丛一丒万丛一丒丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20
		public string viewId; //Field offset: 0x28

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
		public 丐丛一丒万丛一丒丘(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丑丑一业丝丗丁下一 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20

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
		public 丑丑一业丝丗丁下一(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 专丁下丑不专丞七丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timeDelay; //Field offset: 0x20
		public HelicopterController <>4__this; //Field offset: 0x28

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
		public 专丁下丑不专丞七丁(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丗丄七丄丘丁丈七丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HelicopterController <>4__this; //Field offset: 0x20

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
		public 丗丄七丄丘丁丈七丏(int <>1__state) { }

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

	private const float 丝东丄丝世业丈东与; //Field offset: 0x0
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
	private int 丕丄丄上丏丑世丛丛; //Field offset: 0x188
	public bool isAccelerates; //Field offset: 0x18C
	private float 丈世丘丙丑与七三丈; //Field offset: 0x190
	private float 七且丆丑一丑三专与; //Field offset: 0x194
	private float 上专业一世丘丄丄丆; //Field offset: 0x198
	private Player_move_c[] 丏丟丞丅丌下丟丛丁; //Field offset: 0x1A0
	private Vector3 三丐下丅三丛丈丞丅; //Field offset: 0x1A8
	[CompilerGenerated]
	private FreeplayVehicleSpawnPoint <丞丘丛丘与丁万丝丏>k__BackingField; //Field offset: 0x1B8
	private bool 上丐丌丄丅世且丟业; //Field offset: 0x1C0
	private float 丕丁丗丗丂丕丞丒丗; //Field offset: 0x1C4
	private float 丕上七丙丙业丛丙丗; //Field offset: 0x1C8
	private float 丙上丘与丘丘东下世; //Field offset: 0x1CC
	private bool 丛丁丅丘丁丒丐丗不; //Field offset: 0x1D0
	private 丞下与上丞丗丞丙业 丅万丏丏丅丏且丙丁; //Field offset: 0x1D8
	private 丞下与上丞丗丞丙业 一丂丁东丗且丝丈丒; //Field offset: 0x1E0
	private 丞下与上丞丗丞丙业 丞丝三丛丈丂丐丐下; //Field offset: 0x1E8
	private 丞下与上丞丗丞丙业 三东丆丂丐丟业丑丙; //Field offset: 0x1F0
	private 丞下与上丞丗丞丙业 丏丘丂东丁丈丗上丁; //Field offset: 0x1F8
	private 丞下与上丞丗丞丙业 丂丐七三丅七一丞世; //Field offset: 0x200
	private 丞下与上丞丗丞丙业 丆丌丑万丄丟丞丑丂; //Field offset: 0x208
	private bool 丆一丅丕丈丗丕与上; //Field offset: 0x210
	private float 丒丈丐丘丝丌丏七丐; //Field offset: 0x214
	[CompilerGenerated]
	private readonly float <丒下丙丅一业丞丁上>k__BackingField; //Field offset: 0x218
	private Coroutine 丗丈且下丒丒丑丘上; //Field offset: 0x220
	private bool 丂丆世丄丏丝专丛下; //Field offset: 0x228

	internal override 丝丕丆丐丅丁与丕丕 丄丒丞上丑丈丕丝上
	{
		 get { } //Length: 6
	}

	internal override 丝丕丆丐丅丁与丕丕 万丛丞上丙世丆下丒
	{
		 get { } //Length: 6
	}

	internal override 三丁丏丙丙三丄七丘 三丁丏丙丙三丄七丘
	{
		 get { } //Length: 6
	}

	internal override string 不丁丏东业丟丁丕下
	{
		 get { } //Length: 44
	}

	internal override Transform 丏丙丄丏一丛且丄丁
	{
		 get { } //Length: 30
	}

	internal override float 丐丅丟丗丘丅丘下丅
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	internal override 丒丞不丗东专丟与丌 丒丞不丗东专丟与丌
	{
		 get { } //Length: 6
	}

	internal FreeplayVehicleSpawnPoint 丗丄七丌丄七丁丂丑
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	internal override Player_move_c[] 丗丟丏一与丈丂丅丑
	{
		 get { } //Length: 8
	}

	internal override string 丕丑一专下丘专丄丁
	{
		 get { } //Length: 44
	}

	internal override TransportViewBase 丝与丐三丆丗下下专
	{
		 get { } //Length: 8
	}

	internal override TransportEngineBase 丝丑丙上丛丈专下且
	{
		 get { } //Length: 8
	}

	internal override GameObject[] 丟丏丝专丝丝丕丂世
	{
		 get { } //Length: 8
	}

	public HelicopterController() { }

	protected override void Awake() { }

	protected void LateUpdate() { }

	protected override void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	protected override void Update() { }

	internal override void 一七丁丐丅七三三三(丑丄丒世丈丗与专丁 丝且业丏专一丁丆万) { }

	protected override void 一丑丘业丆一丏下丆(int 丅专丂丒专丟丄丄业) { }

	[IteratorStateMachine(typeof(专丁下丑不专丞七丁))]
	protected override IEnumerator 丁丁丟万业且丈不丒(float 丝专业下业丁丝丑丏) { }

	internal override Transform 丂丁丆丛与且丙一一() { }

	private void 丄丟丞丗丑丝业丆万() { }

	private Vector3 丅专丒世世丌丒丒与() { }

	internal override 丒丞不丗东专丟与丌 丆万丕丕下丒专丂丅() { }

	private void 万丆丄丈专丝丑业丘(丈丆丈丂且丟丘丆三 丂丈丙丞丌专丏一丌, 丞下与上丞丗丞丙业 丟丝丛上丑不丛丒业) { }

	internal override TransportEngineBase 万万三丑东丐丏不丅() { }

	private int 万与丏与丈不丈丂丗(float 丒丌丁且丐一丕丏丗) { }

	private Vector3 万丑丙丞丛与丘丑丅() { }

	private void 万世丄上三东一一丏() { }

	[IteratorStateMachine(typeof(丐丛一丒万丛一丒丘))]
	protected override IEnumerator 三下丟丐丕丟一丆业(string 丝不丂丐丘丂丒丐业) { }

	internal override TransportViewBase 三与下丛丂下业业丕() { }

	[CompilerGenerated]
	internal void 三且丕丗下丝专丐丘(FreeplayVehicleSpawnPoint 丁丗世下七丒丑丏丒) { }

	internal override GameObject[] 下丛东丟一丄世上万() { }

	[CompilerGenerated]
	private float 下丟丐一丟世万丒丝() { }

	internal void 丌丆三七丅丁与丐丙() { }

	private void 丌上三东丌丘丞一丈() { }

	[CompilerGenerated]
	private float 丌丏与丒丒东东万丘() { }

	[CompilerGenerated]
	private float 不丂丟丏万丆万上不() { }

	[IteratorStateMachine(typeof(丗丄七丄丘丁丈七丏))]
	private IEnumerator 不下丐丝下丒丈三丕() { }

	[IteratorStateMachine(typeof(丑丑一业丝丗丁下一))]
	private IEnumerator 与丂丙丘丗丘丂丝东() { }

	internal override Player_move_c[] 丑丆上丄上世丘上专() { }

	internal override string 专丘丅与且丛丞丟一() { }

	[CompilerGenerated]
	private float 丗丅丕东丆与丟丁七() { }

	private void 丗丌丁下丕丅且丁丂() { }

	internal override 三丁丏丙丙三丄七丘 丗丑丂与丗丌丏一丝() { }

	private void 且丈丗丞三丈丅丁丒() { }

	protected override void 丕丆世下丕七丄丌丕() { }

	[CompilerGenerated]
	private float 丕丛不专丛七一丒丐() { }

	[CompilerGenerated]
	internal override float 世丗丙丏丂丕丅丅丂() { }

	internal override 丝丕丆丐丅丁与丕丕 丛一下丄且丒丁丆丏() { }

	internal override void 东下不丒丑丝丈东一(bool 东丕丛丝丌丙丏万丝) { }

	internal override 丝丕丆丐丅丁与丕丕 东丗丒且丁且丐丁一() { }

	internal override string 丝不丙丒丅丙且业三() { }

	[CompilerGenerated]
	private float 丝与丗丐不一丈丄丆() { }

	private void 丝专丕专与丑丅业万() { }

	[CompilerGenerated]
	internal FreeplayVehicleSpawnPoint 丞丐三东丗丐与东东() { }

	internal override bool 丞东万丟丏不丏三专() { }

}

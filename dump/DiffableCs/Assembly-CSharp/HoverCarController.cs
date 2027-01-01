//Type is in global namespace

internal class HoverCarController : TransportControllerBase, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class 丁丁丐上不丄丌丒丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HoverCarController <>4__this; //Field offset: 0x20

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
		public 丁丁丐上不丄丌丒丛(int <>1__state) { }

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
	private sealed class 七七一丕七不丝丙丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HoverCarController <>4__this; //Field offset: 0x20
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
		public 七七一丕七不丝丙丘(int <>1__state) { }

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
	private sealed class 丛且下丅丕万丙世丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timeDelay; //Field offset: 0x20
		public HoverCarController <>4__this; //Field offset: 0x28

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
		public 丛且下丅丕万丙世丟(int <>1__state) { }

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
	private sealed class 东专丛与业三丝丁丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HoverCarController <>4__this; //Field offset: 0x20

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
		public 东专丛与业三丝丁丈(int <>1__state) { }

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
	public HoverCarEngine engine; //Field offset: 0xF0
	public HoverCarView view; //Field offset: 0xF8
	public GameObject[] colliders; //Field offset: 0x100
	public float maxSpeedGetOutPlayer; //Field offset: 0x108
	public float maxDamageGetOutPlayer; //Field offset: 0x10C
	[Header("Sound Params")]
	public AudioSource engineAudioSource; //Field offset: 0x110
	public AudioSource freeAudioSource; //Field offset: 0x118
	public AudioSource gravelSource; //Field offset: 0x120
	public AudioClip engineStart; //Field offset: 0x128
	public AudioClip engineOn; //Field offset: 0x130
	public AudioClip engineStop; //Field offset: 0x138
	public AudioClip bump; //Field offset: 0x140
	public AudioClip gear; //Field offset: 0x148
	public AudioClip fire; //Field offset: 0x150
	public AudioClip horn; //Field offset: 0x158
	public AudioClip[] hitSound; //Field offset: 0x160
	public int gears; //Field offset: 0x168
	public float maxSpeed; //Field offset: 0x16C
	public float pitchStep; //Field offset: 0x170
	public AnimationCurve pitchCurve; //Field offset: 0x178
	private int 丕丄丄上丏丑世丛丛; //Field offset: 0x180
	public bool isAccelerates; //Field offset: 0x184
	private float 丈世丘丙丑与七三丈; //Field offset: 0x188
	private float 七且丆丑一丑三专与; //Field offset: 0x18C
	private float 上专业一世丘丄丄丆; //Field offset: 0x190
	private Player_move_c[] 丏丟丞丅丌下丟丛丁; //Field offset: 0x198
	private Vector3 三丐下丅三丛丈丞丅; //Field offset: 0x1A0
	private 丞下与上丞丗丞丙业 丅万丏丏丅丏且丙丁; //Field offset: 0x1B0
	private 丞下与上丞丗丞丙业 一丂丁东丗且丝丈丒; //Field offset: 0x1B8
	private 丞下与上丞丗丞丙业 丞丝三丛丈丂丐丐下; //Field offset: 0x1C0
	private 丞下与上丞丗丞丙业 三东丆丂丐丟业丑丙; //Field offset: 0x1C8
	private 丞下与上丞丗丞丙业 丄丛丄且丘丁丈下丗; //Field offset: 0x1D0
	private float 丒丈丐丘丝丌丏七丐; //Field offset: 0x1D8
	[CompilerGenerated]
	private float <丞丙丞丄丟丐上东业>k__BackingField; //Field offset: 0x1DC
	private Coroutine 丗丈且下丒丒丑丘上; //Field offset: 0x1E0
	private bool 丂丆世丄丏丝专丛下; //Field offset: 0x1E8

	internal override 丝丕丆丐丅丁与丕丕 丄丒丞上丑丈丕丝上
	{
		 get { } //Length: 6
	}

	internal override 丝丕丆丐丅丁与丕丕 万丛丞上丙世丆下丒
	{
		 get { } //Length: 6
	}

	internal override float 丈七丌与丌丟丛丕丄
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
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
		 get { } //Length: 7
	}

	internal override float 丐丅丟丗丘丅丘下丅
	{
		 get { } //Length: 161
	}

	internal override 丒丞不丗东专丟与丌 丒丞不丗东专丟与丌
	{
		 get { } //Length: 6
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

	public HoverCarController() { }

	protected override void Awake() { }

	protected override void OnDestroy() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	protected override void Update() { }

	internal override void 一七丁丐丅七三三三(丑丄丒世丈丗与专丁 丝且业丏专一丁丆万) { }

	protected override void 一丑丘业丆一丏下丆(int 丅专丂丒专丟丄丄业) { }

	[IteratorStateMachine(typeof(丛且下丅丕万丙世丟))]
	protected override IEnumerator 丁丁丟万业且丈不丒(float 丝专业下业丁丝丑丏) { }

	[CompilerGenerated]
	private float 丁业七丙七业世丗丑() { }

	internal override Transform 丂丁丆丛与且丙一一() { }

	private void 丄丟丞丗丑丝业丆万() { }

	protected Vector2 丅专丒世世丌丒丒与() { }

	internal override 丒丞不丗东专丟与丌 丆万丕丕下丒专丂丅() { }

	private void 万丆丄丈专丝丑业丘(丈丆丈丂且丟丘丆三 丂丈丙丞丌专丏一丌, 丞下与上丞丗丞丙业 丟丝丛上丑不丛丒业) { }

	internal override TransportEngineBase 万万三丑东丐丏不丅() { }

	private int 万与丏与丈不丈丂丗(float 丒丌丁且丐一丕丏丗) { }

	[CompilerGenerated]
	internal override float 万丑丈丆丘下丑丞且() { }

	protected Vector2 万丑丙丞丛与丘丑丅() { }

	[IteratorStateMachine(typeof(七七一丕七不丝丙丘))]
	protected override IEnumerator 三下丟丐丕丟一丆业(string 丝不丂丐丘丂丒丐业) { }

	internal override TransportViewBase 三与下丛丂下业业丕() { }

	internal override GameObject[] 下丛东丟一丄世上万() { }

	[CompilerGenerated]
	private float 丌丄万丝且丕丂丁丟() { }

	internal void 丌丆三七丅丁与丐丙() { }

	private void 丌上三东丌丘丞一丈() { }

	[CompilerGenerated]
	private float 不丅丑丛专丞丆东丝() { }

	[IteratorStateMachine(typeof(丁丁丐上不丄丌丒丛))]
	private IEnumerator 不下丐丝下丒丈三丕() { }

	[CompilerGenerated]
	internal override void 不丙丌丝丁丄丂与业(float 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(东专丛与业三丝丁丈))]
	private IEnumerator 与丂丙丘丗丘丂丝东() { }

	internal override Player_move_c[] 丑丆上丄上世丘上专() { }

	[CompilerGenerated]
	private float 丑丕丏丛丙一万丝丏() { }

	internal override string 专丘丅与且丛丞丟一() { }

	internal override 三丁丏丙丙三丄七丘 丗丑丂与丗丌丏一丝() { }

	internal override float 世丗丙丏丂丕丅丅丂() { }

	internal override 丝丕丆丐丅丁与丕丕 丛一下丄且丒丁丆丏() { }

	internal override void 东下不丒丑丝丈东一(bool 东丕丛丝丌丙丏万丝) { }

	internal override 丝丕丆丐丅丁与丕丕 东丗丒且丁且丐丁一() { }

	internal override string 丝不丙丒丅丙且业三() { }

	internal override bool 丞东万丟丏不丏三专() { }

}

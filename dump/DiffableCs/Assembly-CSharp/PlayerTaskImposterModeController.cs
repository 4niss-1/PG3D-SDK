//Type is in global namespace

internal sealed class PlayerTaskImposterModeController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ImposterModeRoomTasks> <>9__43_1; //Field offset: 0x8
		public static Action<ImposterModeRoomTasks> <>9__44_0; //Field offset: 0x10
		public static Func<PlayerTaskImposterMode, Boolean> <>9__51_0; //Field offset: 0x18
		public static Func<RaycastHit, Single> <>9__53_0; //Field offset: 0x20
		public static Func<RaycastHit, PlayerTaskImposterMode> <>9__53_1; //Field offset: 0x28
		public static Func<PlayerTaskImposterMode, Boolean> <>9__53_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 与丘丛丌丌一丐七上(PlayerTaskImposterMode hit) { }

		internal void 专上丐丛丅丄专不丛(ImposterModeRoomTasks room) { }

		internal PlayerTaskImposterMode 丗三下丕丞东丟丁丛(RaycastHit hit) { }

		internal void 世万且丈丝丆丂丏丄(ImposterModeRoomTasks room) { }

		internal bool 丘丈一与丘丙下丄丂(PlayerTaskImposterMode x) { }

		internal float 东七丏下世世下丂与(RaycastHit hit) { }

	}

	[CompilerGenerated]
	private sealed class 丆丆丘专上一下下丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterModeController <>4__this; //Field offset: 0x20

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
		public 丆丆丘专上一下下丟(int <>1__state) { }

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
	private sealed class 下丄丁万世丅丞丑七
	{
		public Random random; //Field offset: 0x10

		public 下丄丁万世丅丞丑七() { }

		internal void 丈丕业不世丗世丂丘(ImposterModeRoomTasks room) { }

	}

	[CompilerGenerated]
	private sealed class 丙丕丐万世丆丞丟一
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 丙丕丐万世丆丞丟一() { }

		internal bool 世业与丈不七万丈丌(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 丛丕丒丏丟丈丗丟专 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterModeController <>4__this; //Field offset: 0x20
		private 下丄丁万世丅丞丑七 <>8__1; //Field offset: 0x28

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
		public 丛丕丒丏丟丈丗丟专(int <>1__state) { }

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

	internal static PlayerTaskImposterModeController 下专专丆丞下东丂万; //Field offset: 0x0
	[SerializeField]
	private int taskNumberForPlayer; //Field offset: 0x50
	[SerializeField]
	private List<ImposterModeRoomTasks> allRoomTasks; //Field offset: 0x58
	[SerializeField]
	private PlayerTaskImposterMode emergencyButtonTask; //Field offset: 0x60
	public AudioClip taskFailureClip; //Field offset: 0x68
	public AudioClip taskCompleteClip; //Field offset: 0x70
	public AudioClip taskStartClip; //Field offset: 0x78
	private List<PlayerTaskImposterMode> 丞上丛业丘丐世丟丅; //Field offset: 0x80
	private List<PlayerTaskImposterMode> 丅丂丘丘丐丌丞三丏; //Field offset: 0x88
	private Dictionary<丆丝业丁丑丒丝丂丈, Int32> 丂一下丑丕业专丞丂; //Field offset: 0x90
	internal Action 专世专丈丝丙上世万; //Field offset: 0x98
	[CompilerGenerated]
	private bool <丅丑三丘丌丅七丂三>k__BackingField; //Field offset: 0xA0
	private bool 且丙下万丂丌七丈丟; //Field offset: 0xA1
	[CompilerGenerated]
	private bool <一丛下丒丐三丙丁丟>k__BackingField; //Field offset: 0xA2
	internal int 丗丌上丈丁丁且不丐; //Field offset: 0xA4
	private float 三世丙丌丈丝一丑丐; //Field offset: 0xA8
	private HideFromMonsterModeController 丝专丘丙丛丁一不业; //Field offset: 0xB0
	[CompilerGenerated]
	private int <与一丏丕丑丏丘下与>k__BackingField; //Field offset: 0xB8
	private float 与丝三丕丄丒不不丟; //Field offset: 0xBC
	private float 丂丟丑七与丞下丙丗; //Field offset: 0xC0

	internal static int 丁丞丏业下丈丒七一
	{
		internal get { } //Length: 386
	}

	public bool 丈下业万丝业丂且丘
	{
		 get { } //Length: 55
	}

	internal bool 丈丌丗丐三丄丒丞上
	{
		internal get { } //Length: 110
	}

	public bool 上丞一业下丕丄丛万
	{
		 get { } //Length: 8
	}

	internal bool 不丈丈七丝七东且且
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int 不不丄与丘丕业三业
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丐且七丅丘丕且丄丝
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal List<ImposterModeRoomTasks> 丙专丅丒丅东与丞丒
	{
		internal get { } //Length: 5
	}

	private List<PlayerTaskImposterMode> 丟丏丘且丏且丛丞丝
	{
		private get { } //Length: 347
		private set { } //Length: 357
	}

	public PlayerTaskImposterModeController() { }

	private void Awake() { }

	public void DisableAllTasks() { }

	public bool get_TaskIsOpen() { }

	public bool get_TaskWasOpen() { }

	[IteratorStateMachine(typeof(丛丕丒丏丟丈丗丟专))]
	private IEnumerator Start() { }

	private void Update() { }

	internal List<ImposterModeRoomTasks> 丁丙下丑与丂丞丘丒() { }

	private void 丄丐丒七且丘丝七世(int 丛丑七丘丒丐丝丝丘) { }

	[CompilerGenerated]
	private void 丄东丌专丄万丕上专(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丅丘业丂东丌丅丞丏() { }

	private void 丆丈丝下丄世丄与且(List<PlayerTaskImposterMode> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 万专丂丒丘不丈丙丑(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 万丗丄下丅丐丏丂丛(int 丒丂丐丘丂三丅丐丕) { }

	internal void 不且丏丂且丂世丝不() { }

	[CompilerGenerated]
	internal bool 丐丗丕丞丅一上业丕() { }

	private List<PlayerTaskImposterMode> 丑丈丙丞丆丐丄丈丈() { }

	private void 丑丌丐丅丏丕丞丅丞() { }

	private void 丑与丒三上丗专东丂(int 丛丄丘丕丗世上丙东, int 丛且三专丑丐丅东一) { }

	internal void 丑丒专东丁一丝三业() { }

	internal void 专下丒丝丏丘丂丅丛() { }

	private void 丗七下业丌丅且丒一() { }

	private void 丗丞下丌丅丆万丈不() { }

	[CompilerGenerated]
	internal int 丕丗丕下世丐世丅专() { }

	internal bool 世丙丂丘丂丂且且丌() { }

	private void 丘一丟东丟丅世东且(int 丄三东丂丘丅丅丄一) { }

	[IteratorStateMachine(typeof(丆丆丘专上一下下丟))]
	private IEnumerator 丙丐丒东专下丐三丄() { }

	internal void 丛三丂丌丗下业且且() { }

	[CompilerGenerated]
	internal bool 丛丕丗万丏世丟丙丛() { }

	internal void 丛东丅丒丑业不丂万() { }

	internal static int 丞丈且专七丌东丂丅() { }

	internal void 丟丌丕世与丗万丝不() { }

}

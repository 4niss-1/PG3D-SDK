//Type is in global namespace

internal sealed class PlayerTaskImposterModeController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ImposterModeRoomTasks> <>9__43_1; //Field offset: 0x8
		public static Action<ImposterModeRoomTasks> <>9__44_0; //Field offset: 0x10
		public static Func<PlayerTaskImposterMode, bool> <>9__51_0; //Field offset: 0x18
		public static Func<RaycastHit, float> <>9__53_0; //Field offset: 0x20
		public static Func<RaycastHit, PlayerTaskImposterMode> <>9__53_1; //Field offset: 0x28
		public static Func<PlayerTaskImposterMode, bool> <>9__53_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal float 丁丝丝东丝丘丁丒丄(RaycastHit hit) { }

		internal void 丆专丟丈丂丆丒丑世(ImposterModeRoomTasks room) { }

		internal bool 丆丕东丆一七万丒丌(PlayerTaskImposterMode x) { }

		internal PlayerTaskImposterMode 不丛且丂与三七丒万(RaycastHit hit) { }

		internal bool 丒三丐不业丑东一业(PlayerTaskImposterMode hit) { }

		internal void 东与七七丅一丗丙丕(ImposterModeRoomTasks room) { }

	}

	[CompilerGenerated]
	private sealed class 七业丈万丕丑丙丞丄
	{
		public Random random; //Field offset: 0x10

		public 七业丈万丕丑丙丞丄() { }

		internal void 丂丑丞丆丑东丆丆三(ImposterModeRoomTasks room) { }

	}

	[CompilerGenerated]
	private sealed class 丅且上丅上丈丗与丈
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 丅且上丅上丈丗与丈() { }

		internal bool 业业一业丗东丁丐东(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 丞下丛丕与上业丆丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterModeController <>4__this; //Field offset: 0x20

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
		public 丞下丛丕与上业丆丛(int <>1__state) { }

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
	private sealed class 丞丞丆三专一与丅丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerTaskImposterModeController <>4__this; //Field offset: 0x20
		private 七业丈万丕丑丙丞丄 <>8__1; //Field offset: 0x28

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
		public 丞丞丆三专一与丅丈(int <>1__state) { }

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

	internal static PlayerTaskImposterModeController 丞丙丞丈东丝丛丅专; //Field offset: 0x0
	[SerializeField]
	private int taskNumberForPlayer; //Field offset: 0x50
	[SerializeField]
	private List<ImposterModeRoomTasks> allRoomTasks; //Field offset: 0x58
	[SerializeField]
	private PlayerTaskImposterMode emergencyButtonTask; //Field offset: 0x60
	public AudioClip taskFailureClip; //Field offset: 0x68
	public AudioClip taskCompleteClip; //Field offset: 0x70
	public AudioClip taskStartClip; //Field offset: 0x78
	private List<PlayerTaskImposterMode> 世下丞不丒且丏丁一; //Field offset: 0x80
	private List<PlayerTaskImposterMode> 丞与万丄丁丝七丆东; //Field offset: 0x88
	private Dictionary<丘丟丆丌丒丏世丄丁, int> 丟业丞丗东丟不丂七; //Field offset: 0x90
	internal Action 七且丐与万丈东一丘; //Field offset: 0x98
	[CompilerGenerated]
	private bool <世丑丐不丙丕丕丘丝>k__BackingField; //Field offset: 0xA0
	private bool 一丟万上丑上不丏与; //Field offset: 0xA1
	[CompilerGenerated]
	private bool <丝丄丈丈丗业丕丄与>k__BackingField; //Field offset: 0xA2
	internal int 世丛丝七丕丁丏七丟; //Field offset: 0xA4
	private float 上丏万丆丒一丕丁丆; //Field offset: 0xA8
	private HideFromMonsterModeController 丏丅与丏丙上一丁且; //Field offset: 0xB0
	[CompilerGenerated]
	private int <世七东丐东丘丆与不>k__BackingField; //Field offset: 0xB8
	private float 丟一丂一三丟一丙三; //Field offset: 0xBC
	private float 下丐不专丆丟且不丐; //Field offset: 0xC0

	internal bool 七丌丝下不丘丅下东
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool 丏一且世且丏丁丁丝
	{
		 get { } //Length: 55
	}

	public bool 丐七丈丂东世丈上丐
	{
		 get { } //Length: 8
	}

	internal static int 丐万丄三丐丗丟上业
	{
		 get { } //Length: 386
	}

	private List<PlayerTaskImposterMode> 丐且丌丞不丝丏三专
	{
		 get { } //Length: 347
		 set { } //Length: 357
	}

	internal int 且上丕丟丌丙丞丟丂
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal List<ImposterModeRoomTasks> 丛丑丄七丗丝丝丁上
	{
		 get { } //Length: 5
	}

	internal bool 东下丄丁丘丈业丏丏
	{
		 get { } //Length: 110
	}

	internal bool 丟下丗且丁丆丌丁不
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public PlayerTaskImposterModeController() { }

	private void Awake() { }

	public void DisableAllTasks() { }

	public bool get_TaskIsOpen() { }

	public bool get_TaskWasOpen() { }

	[IteratorStateMachine(typeof(丞丞丆三专一与丅丈))]
	private IEnumerator Start() { }

	private void Update() { }

	[CompilerGenerated]
	private void 一丌丏丆丛上不丅丅(bool 丁丗世下七丒丑丏丒) { }

	internal void 一业上万与丗丒丁丟() { }

	[CompilerGenerated]
	private void 丁上专丞丞丞丂丌七(int 丁丗世下七丒丑丏丒) { }

	internal List<ImposterModeRoomTasks> 丂丑万丘七与丑万丈() { }

	[IteratorStateMachine(typeof(丞下丛丕与上业丆丛))]
	private IEnumerator 七丁丌丙丐丟七丙丛() { }

	internal void 七七丌丏丄丙丗与东() { }

	[CompilerGenerated]
	internal bool 七丘不丕丒上一与与() { }

	[CompilerGenerated]
	internal bool 丄丗丘丗丅且七专万() { }

	internal void 丆万丛丘万丟丁一世() { }

	internal static int 丆与万丟丛丝丞上丑() { }

	private void 三上与与七丑丐万丒() { }

	private void 三专丟丑专且丙万丆() { }

	[CompilerGenerated]
	private void 下业上业丞丘丁丐与(bool 丁丗世下七丒丑丏丒) { }

	internal void 丏丅下丆丟丆丁与丑() { }

	private void 丏世丙三丝丈丑世三() { }

	internal void 丑不丑丘丒丏与且丑() { }

	internal void 且一与丑上不丁丘东() { }

	[CompilerGenerated]
	internal int 且丝丆丐丐丆且且丁() { }

	internal void 世与丛专业世丂丌东() { }

	private List<PlayerTaskImposterMode> 业专丐下丐专不丁不() { }

	private void 业丕丒下业三不丆丂(List<PlayerTaskImposterMode> 丁丗世下七丒丑丏丒) { }

	private void 业丙七上世一专专下(int 丒丐丑万丝丗七丕丑) { }

	private void 东且丁一丟丅丑丌上(int 丘丘丑丅丛丟丅上丒, int 东丑且丁丒丏万丕三) { }

	internal bool 丞丄丕丌丆七丏丗下() { }

	private void 丟专丈世业丌丒不丘(int 三万丏丞业丗七万丒) { }

}

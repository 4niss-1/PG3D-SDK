//Type is in global namespace

internal sealed class SabotageImposterModeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlayerTaskImposterMode, bool> <>9__45_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丆丐丑丈丘丞丝三丐(PlayerTaskImposterMode x) { }

	}

	internal class SabotageTask
	{
		public 世世丏丁不东丒专业 sabotageType; //Field offset: 0x10
		public int secondsForComplete; //Field offset: 0x14
		public string localizationKey; //Field offset: 0x18
		public string localizationText; //Field offset: 0x20
		public List<PlayerTaskImposterMode> tasks; //Field offset: 0x28
		public bool isDeadly; //Field offset: 0x30
		internal bool sabotageIsActive; //Field offset: 0x31
		internal int roomIndex; //Field offset: 0x34
		public List<OpenCloseDoorTriggerByPlayers> roomDoors; //Field offset: 0x38

		public SabotageTask() { }

	}

	[CompilerGenerated]
	private sealed class 丅不丄丅丌丈丞丌东
	{
		public int roomInitIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 丅不丄丅丌丈丞丌东() { }

		internal void 不丞专丐万专丆丏丙() { }

	}

	[CompilerGenerated]
	private sealed class 三丏丑世丂丅业与专
	{
		public int roomIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 三丏丑世丂丅业与专() { }

		internal bool 丙丁丈丛业丒三丕三(SabotageTask x) { }

		internal bool 丞丙丆与下与专丙且(SabotageTask x) { }

		internal void 丟业丑世丟且丈丗七() { }

	}

	[CompilerGenerated]
	private sealed class 下丄下与一一业专丕 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SabotageImposterModeController <>4__this; //Field offset: 0x20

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
		public 下丄下与一一业专丕(int <>1__state) { }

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
	private sealed class 丌丏丟专丁丅丏丒丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float time; //Field offset: 0x20
		public EventDelegate endTimeDelegate; //Field offset: 0x28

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
		public 丌丏丟专丁丅丏丒丁(int <>1__state) { }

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
	private sealed class 丕丗丐丈专丂三东丘
	{
		public int roomIndex; //Field offset: 0x10

		public 丕丗丐丈专丂三东丘() { }

		internal bool 丂七上丆万业丅万一(SabotageTask x) { }

	}

	internal enum 世世丏丁不东丒专业
	{
		None = 0,
		Reactor = 1,
		Oxygen = 2,
		DoorClose = 3,
	}

	[CompilerGenerated]
	private sealed class 业丐丌丘下丝丟不丝
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 业丐丌丘下丝丟不丝() { }

		internal bool 业丁下丞万丐丌七丑(PlayerTaskImposterMode x) { }

	}

	private const string 丁业丞且丈丂丄丙丅; //Field offset: 0x0
	private const string 丈世万世世丛丌与丈; //Field offset: 0x0
	internal static SabotageImposterModeController 丞丙丞丈东丝丛丅专; //Field offset: 0x0
	private List<Coroutine> 七上下且专丑一丐业; //Field offset: 0x20
	[SerializeField]
	private float _startSabotageLockTime; //Field offset: 0x28
	[SerializeField]
	private float _afterVoteLockTime; //Field offset: 0x2C
	[SerializeField]
	private float _doorSabotageReloadingTime; //Field offset: 0x30
	[SerializeField]
	private float _sabotageLockTimeAfterDoorSabotage; //Field offset: 0x34
	[SerializeField]
	private float _timeLockAfterDeactivateSabotage; //Field offset: 0x38
	private int 丅丕丈丑万丁万丈且; //Field offset: 0x3C
	private double 丝且丈丗东专上不丄; //Field offset: 0x40
	[SerializeField]
	private List<SabotageTask> sabotageTasks; //Field offset: 0x48
	private int 丅丞丌丈丏上丗丄丟; //Field offset: 0x50
	private int 丆丗丒东不丆丄丂丞; //Field offset: 0x54
	internal Action 丂丈七丈且下丐下丗; //Field offset: 0x58
	private ImposterModeController 丝世丐下丝丕丝丒世; //Field offset: 0x60

	private int 丄世不丐丂丂且与丞
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal bool 丄丘丑丈丙丏业万东
	{
		 get { } //Length: 8
	}

	internal bool 世上丘丞东丂丅丒丝
	{
		 get { } //Length: 9
	}

	public SabotageImposterModeController() { }

	private void Awake() { }

	[IteratorStateMachine(typeof(丌丏丟专丁丅丏丒丁))]
	public IEnumerator SabotageTimeCoroutine(float 丐业丁丞不丕且与七, EventDelegate 丅三上专丅不丟七上) { }

	private void Start() { }

	private void Update() { }

	private void 一丏丂丈专丌丆丂丈(int 丄专丁且丂一丆七丈) { }

	internal bool 丁丄下丟丗丐丆专丈() { }

	private int 丁丟下业万与丆丅丐() { }

	private void 丁丟丒丗丙丛丑三丁(int 丒丐丑万丝丗七丕丑) { }

	internal void 七万丒丈与丗丅不上() { }

	internal bool 七丑丙世丞专丝丐丅() { }

	[CompilerGenerated]
	private void 丄丝不丟丛丘东丐丌() { }

	internal void 丆丌丐丂丅上丏丗丗() { }

	private void 万丑不且丞丂丞且丁(int 丐上丟丑丞丛丗万下) { }

	internal List<PlayerTaskImposterMode> 万业丌下丕丆与不丕() { }

	private bool 三一与且丅一丐万丑() { }

	private void 三上与与七丑丐万丒() { }

	private void 三丏三丕丙且业丏丘(世世丏丁不东丒专业 丒丘丂丙丗丁专丐业, int 丐上丟丑丞丛丗万下, bool 与丈丆丂丒丒丑上一) { }

	private void 上丙丟丒上下一丌下() { }

	internal void 下与且丌下且丙丏丗(世世丏丁不东丒专业 丒丘丂丙丗丁专丐业) { }

	[IteratorStateMachine(typeof(下丄下与一一业专丕))]
	private IEnumerator 下丛一东东丝七且与() { }

	private void 不丙丗丄丛与丏世万(int 丄专丁且丂一丆七丈) { }

	private void 不业丐丅上专七不世(int 丒丐丑万丝丗七丕丑, int 丐上丟丑丞丛丗万下 = 0) { }

	private void 与三不上东丝七不上() { }

	internal bool 与丌丕七丐下丙一丈() { }

	private void 与与丕丟七与丕丈丟(int 丁丗世下七丒丑丏丒) { }

	private void 丒丄不丗下丆丆丞与(int 丒丐丑万丝丗七丕丑) { }

	internal void 丒丅业丛丛丏三丆东(bool 不上不三七丙丒丌不) { }

	internal void 丒业世丆丛丑业三丒() { }

	private void 专丗三三丑丈丈一丄() { }

	private void 丗上丙上丅业丝丕丂(float 不不丗丅下丗丛业丕) { }

	internal void 且上下丗世丑下万丆(int 丄专丁且丂一丆七丈, double 丄丘七丑丙丟丒业不) { }

	private int 且专丈东东丈七丑丟(世世丏丁不东丒专业 丒丘丂丙丗丁专丐业) { }

	private void 丕丅丄三丛专丐丕业() { }

	internal void 丕丝东东东万丞世世(PlayerTaskImposterMode 丒业万丁丒丆与丙上) { }

	private void 业丙七上世一专专下() { }

	private void 丝东七丁丝下丘万与() { }

	internal void 丞丅丄丟不丘丞不上() { }

	[CompilerGenerated]
	private void 丟丌丙丌东丈专不世() { }

}

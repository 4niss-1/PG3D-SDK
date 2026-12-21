//Type is in global namespace

internal sealed class SabotageImposterModeController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlayerTaskImposterMode, Boolean> <>9__45_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 业万七与丐丐丞与丏(PlayerTaskImposterMode x) { }

	}

	public class SabotageTask
	{
		public 且丄丈丐且丝专一丐 sabotageType; //Field offset: 0x10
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
	private sealed class 七丝东且不上丌不丏
	{
		public PlayerTaskImposterMode taskObject; //Field offset: 0x10

		public 七丝东且不上丌不丏() { }

		internal bool 丈丂上丄丒丛丏与丝(PlayerTaskImposterMode x) { }

	}

	[CompilerGenerated]
	private sealed class 丌丛三丈丐丟丕七丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float time; //Field offset: 0x20
		public EventDelegate endTimeDelegate; //Field offset: 0x28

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
		public 丌丛三丈丐丟丕七丄(int <>1__state) { }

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
	private sealed class 与丈下丛丐丈下丆专
	{
		public int roomIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 与丈下丛丐丈下丆专() { }

		internal void 万上丆丕业丁丄专且() { }

		internal bool 不与与业业与与业下(SabotageTask x) { }

		internal bool 东七不丅且三一丗丌(SabotageTask x) { }

	}

	[CompilerGenerated]
	private sealed class 丏丘世一东丄且丌丟
	{
		public int roomInitIndex; //Field offset: 0x10
		public SabotageImposterModeController <>4__this; //Field offset: 0x18

		public 丏丘世一东丄且丌丟() { }

		internal void 丏上一丒与七丂丁丟() { }

	}

	public enum 且丄丈丐且丝专一丐 : int
	{
		None = 0,
		Reactor = 1,
		Oxygen = 2,
		DoorClose = 3,
	}

	[CompilerGenerated]
	private sealed class 丘丂丑七丗丘丞丁丄
	{
		public int roomIndex; //Field offset: 0x10

		public 丘丂丑七丗丘丞丁丄() { }

		internal bool 七丝丙丅丅丏丐丒东(SabotageTask x) { }

	}

	[CompilerGenerated]
	private sealed class 丞世丛业七丑丁丁且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SabotageImposterModeController <>4__this; //Field offset: 0x20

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
		public 丞世丛业七丑丁丁且(int <>1__state) { }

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

	private const string 万丗七万丗丐丘丕丌; //Field offset: 0x0
	private const string 万丙丏丕丆丐丁七万; //Field offset: 0x0
	internal static SabotageImposterModeController 下专专丆丞下东丂万; //Field offset: 0x0
	private List<Coroutine> 业丘丕丑丁丈丄丟世; //Field offset: 0x20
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
	private int 丟丁专下丑世丛丒丑; //Field offset: 0x3C
	private double 丗专丛丛丒丙东业丌; //Field offset: 0x40
	[SerializeField]
	private List<SabotageTask> sabotageTasks; //Field offset: 0x48
	private int 丛丘丁与丕世下万丕; //Field offset: 0x50
	private int 丁上业东业上上丑丅; //Field offset: 0x54
	internal Action 且丂丑下三业业专三; //Field offset: 0x58
	private ImposterModeController 下丏丁丂丒且丆丝三; //Field offset: 0x60

	internal bool 丆丘丈万专丕丁丝且
	{
		internal get { } //Length: 9
	}

	private int 三且下丄丘丞丗上丙
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	internal bool 丝丝世一七上一上丗
	{
		internal get { } //Length: 8
	}

	public SabotageImposterModeController() { }

	private void Awake() { }

	[IteratorStateMachine(typeof(丌丛三丈丐丟丕七丄))]
	public IEnumerator SabotageTimeCoroutine(float 丄且丙丐上丞丅且丅, EventDelegate 且七丏丅世万丒丄且) { }

	private void Start() { }

	private void Update() { }

	private void 一且丈一七丞丘丄丏() { }

	private int 丁丛丐七丄一丄与东() { }

	internal void 丄丁一丒一丅业丝丒() { }

	[CompilerGenerated]
	private void 丅丈丝丙丈丏丑专丂() { }

	internal void 丈下专丅万丕丅上丛() { }

	internal bool 丈丒万丄上世东丕下() { }

	private void 三丁丗丗丛东上与丏(int 丄三东丂丘丅丅丄一) { }

	internal void 下一上世丗丒一丁上() { }

	private void 下万专丁丏丌丌三丏(int 丄三东丂丘丅丅丄一) { }

	private void 丌一与丆三丄丗丐世() { }

	[IteratorStateMachine(typeof(丞世丛业七丑丁丁且))]
	private IEnumerator 丏七不世丕东东丒丕() { }

	internal void 丏下上业且丁丁丑丝(PlayerTaskImposterMode 专且专一三丁丆业专) { }

	private void 丏世丘丝万丞丈丅东(int 丄三东丂丘丅丅丄一, int 专丅东专一丅不丈上 = 0) { }

	[CompilerGenerated]
	private void 丑万上丏丛丞丏一丛() { }

	internal void 丑丒丛丑丟万不丝专(bool 丏一丝丙丄丒丟下不) { }

	private void 丒一丐丟丕丟丄丈且(int 与丘丑丟丒丐丘丏三) { }

	private void 丒上丑下丄业丐丙业(int 专丅东专一丅不丈上) { }

	private void 丗七下业丌丅且丒一() { }

	private void 且丁丛丟丅不丅世且(float 东丅丑丝丞世丅丛且) { }

	internal List<PlayerTaskImposterMode> 丕丏丟丄丞万丞下丄() { }

	private void 丘一丟东丟丅世东且() { }

	private void 丘丌世丒丟丘丌专丘() { }

	internal void 丙一丑东丙丘丄万丝() { }

	internal void 丙下不丐丁下业三专(int 与丘丑丟丒丐丘丏三, double 下丗丗丆万上万丑丕) { }

	private void 丙与丒与丈三万与丒() { }

	private void 丙丕业东丑丈丐丌东() { }

	internal bool 丙丝且丄下不三专与() { }

	internal bool 丛丁丄丁丟业丅丒丒() { }

	private int 东且万丟丟七丕丈万(且丄丈丐且丝专一丐 丗丗七丟东丁丘上丆) { }

	private void 丝一三丝专上丐丌万(int 丒丂丐丘丂三丅丐丕) { }

	internal void 丝丌丙不丏七丛丏与(且丄丈丐且丝专一丐 丗丗七丟东丁丘上丆) { }

	private void 丞一丝丌丟丝万专世(且丄丈丐且丝专一丐 丗丗七丟东丁丘上丆, int 专丅东专一丅不丈上, bool 丙丆与丄丒丆丒一丕) { }

	private void 丞丄丙丂丌丝丂东丑(int 与丘丑丟丒丐丘丏三) { }

	private bool 丟丟一丒业丏丘三七() { }

}

namespace PGCompany;

public class FreePlayTasksViewWindow : MonoBehaviour, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<万丏不世丌三三丐且, Int32> <>9__37_0; //Field offset: 0x8
		public static Func<万丏不世丌三三丐且, String> <>9__37_1; //Field offset: 0x10
		public static Func<万丏不世丌三三丐且, Boolean> <>9__38_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string 与不丛上东丝丐丗丌(万丏不世丌三三丐且 x) { }

		internal bool 丝一上丅丅丟丝丘与(万丏不世丌三三丐且 x) { }

		internal int 丞丈一丝丂东世丈丘(万丏不世丌三三丐且 x) { }

	}

	public class VisualGameTask
	{
		[SerializeField]
		internal FreePlayTaskInstanceView taskView; //Field offset: 0x10
		internal 万丏不世丌三三丐且 gameTask; //Field offset: 0x18

		public VisualGameTask() { }

	}

	[CompilerGenerated]
	private sealed class 丅业且丅且七丒丝丗
	{
		public 万丏不世丌三三丐且 x; //Field offset: 0x10

		public 丅业且丅且七丒丝丗() { }

		internal bool 与三丐丈三三业丝且(万丏不世丌三三丐且 y) { }

	}

	[CompilerGenerated]
	private sealed class 丗不业万丏专三丟丞
	{
		public List<String> gameTaskByUiOrder; //Field offset: 0x10
		public List<万丏不世丌三三丐且> newOrder; //Field offset: 0x18

		public 丗不业万丏专三丟丞() { }

		internal bool 东丙三丙丟与丛丛丆(万丏不世丌三三丐且 x) { }

	}

	[CompilerGenerated]
	private sealed class 丘下东丘七七世丗丈
	{
		public int i; //Field offset: 0x10
		public 丗不业万丏专三丟丞 CS$<>8__locals1; //Field offset: 0x18

		public 丘下东丘七七世丗丈() { }

		internal bool 一世丈丟丐世专丅下(万丏不世丌三三丐且 x) { }

		internal bool 三丝下上一一丌丛上(万丏不世丌三三丐且 x) { }

	}

	[CompilerGenerated]
	private sealed class 丛下且七一业丐丆丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool newTasksIsActive; //Field offset: 0x20
		public FreePlayTasksViewWindow <>4__this; //Field offset: 0x28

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
		public 丛下且七一业丐丆丗(int <>1__state) { }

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
	private sealed class 丟丞丏丟丘一丙三丐
	{
		public 万丏不世丌三三丐且 completedTask; //Field offset: 0x10

		public 丟丞丏丟丘一丙三丐() { }

		internal bool 丘且万丅东丂丌丌东(VisualGameTask x) { }

	}

	public GameObject buttonDisabledChangeTasks; //Field offset: 0x20
	public GameObject taskWindowButton; //Field offset: 0x28
	public GameObject taskWindow; //Field offset: 0x30
	public GameObject alert; //Field offset: 0x38
	public string swapCountKey; //Field offset: 0x40
	public string swapDelayKey; //Field offset: 0x48
	public GameObject _disabledStateRefreshButton; //Field offset: 0x50
	public UILabel _refreshTimer; //Field offset: 0x58
	public UILabel _refreshCount; //Field offset: 0x60
	[SerializeField]
	internal List<VisualGameTask> taskViews; //Field offset: 0x68
	[SerializeField]
	private int _alertProgrssStepDrive; //Field offset: 0x70
	[SerializeField]
	private int _alertProgrssStepWalk; //Field offset: 0x74
	[SerializeField]
	private int _alertProgrssStepKill; //Field offset: 0x78
	[SerializeField]
	internal float delayBtwShowNext; //Field offset: 0x7C
	[SerializeField]
	internal float delayBeforeRerollShow; //Field offset: 0x80
	[SerializeField]
	internal float delayAfterDone; //Field offset: 0x84
	[SerializeField]
	private List<TapOnThisWidgetCheckUI> tapWidgetChecks; //Field offset: 0x88
	[SerializeField]
	private DialogWindowController _refreshDialog; //Field offset: 0x90
	[SerializeField]
	private SimpleTweenePlayer _refreshTasksTweenPlayer; //Field offset: 0x98
	internal bool 丕丄业丏丛上与三上; //Field offset: 0xA0
	private bool 丕丗且下三一丁丈七; //Field offset: 0xA1
	private List<String> 七丅丌与专一上丐丈; //Field offset: 0xA8
	private bool 丗丐三丟业丞丝下丂; //Field offset: 0xB0
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0xB8

	public bool 丗丒丅丟丒三丙与丗
	{
		 get { } //Length: 8
	}

	public bool 且不上不且不丙专丏
	{
		 get { } //Length: 125
	}

	public FreePlayTasksViewWindow() { }

	public bool CheckTapOnWidgets(Vector3 丌丄丐丆丑丟丟丆不) { }

	public override void Dispose() { }

	public bool get_TasksIsActive() { }

	public bool get_WindowEnabled() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ClickSwapTasks() { }

	public void U_ToggleVisibleWindow() { }

	private void Update() { }

	private void 丂下上丆丒丏丗丘丗(万丏不世丌三三丐且 世丕丒丏丌丅丝丙业) { }

	private void 七丂下丈上丂专丗下() { }

	[CompilerGenerated]
	private void 丆丌丄丟业丆七下一() { }

	private void 丆丒丆丁丛且丄不万(万丏不世丌三三丐且 丅丆丏丄七丂丑世七) { }

	[IteratorStateMachine(typeof(丛下且七一业丐丆丗))]
	private IEnumerator 万一下丝下七丘丏丝(bool 七丟丕丒丅丏丆万三) { }

	private bool 丈上一丕丏东世上丆(万丏不世丌三三丐且 三丁一丟一上丘一专) { }

	private bool 丈上一丕丏东世上丆(万丏不世丌三三丐且 三丁一丟一上丘一专, int 三丄丟丞且丈丗丈下) { }

	private void 三下丗且丛东丐丒业() { }

	internal void 丐丑专丌丙丐丛且一() { }

	private List<万丏不世丌三三丐且> 丒七丑上下专下业丌(List<万丏不世丌三三丐且> 下世万业业丒丛丞上, List<String> 丈专丛专丞丙七丑业) { }

	private bool 丕丙丐丈丛与丛上与() { }

	internal void 丕丟丑丆丂丆丗一丟(万丏不世丌三三丐且 世丕专丐丙丟且丘不, FreePlayTaskInstanceView 七丐上七丘不专上丑) { }

	private void 世丛下丙丆不万东专(万丏不世丌三三丐且 丗三丞丑丐业与丄丐) { }

	private void 丙丞世丄丗丌世丌丑() { }

}

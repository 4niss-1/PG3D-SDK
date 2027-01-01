namespace PGCompany;

public class FreePlayTasksViewWindow : MonoBehaviour, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丝丟与丝丝且丂世丕, int> <>9__37_0; //Field offset: 0x8
		public static Func<丝丟与丝丝且丂世丕, string> <>9__37_1; //Field offset: 0x10
		public static Func<丝丟与丝丝且丂世丕, bool> <>9__38_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string 丁丌丈与丆三七丙丕(丝丟与丝丝且丂世丕 x) { }

		internal int 丄丙不丈东丒世三丘(丝丟与丝丝且丂世丕 x) { }

		internal bool 不丐不丁专七一丕一(丝丟与丝丝且丂世丕 x) { }

	}

	internal class VisualGameTask
	{
		[SerializeField]
		internal FreePlayTaskInstanceView taskView; //Field offset: 0x10
		internal 丝丟与丝丝且丂世丕 gameTask; //Field offset: 0x18

		public VisualGameTask() { }

	}

	[CompilerGenerated]
	private sealed class 丅丕丏东丅与一不万
	{
		public List<string> gameTaskByUiOrder; //Field offset: 0x10
		public List<丝丟与丝丝且丂世丕> newOrder; //Field offset: 0x18

		public 丅丕丏东丅与一不万() { }

		internal bool 业丒丕专丏丝万一丁(丝丟与丝丝且丂世丕 x) { }

	}

	[CompilerGenerated]
	private sealed class 丆丄丂万丘丄专丄世
	{
		public 丝丟与丝丝且丂世丕 x; //Field offset: 0x10

		public 丆丄丂万丘丄专丄世() { }

		internal bool 不一丙丕丞丘丒上丒(丝丟与丝丝且丂世丕 y) { }

	}

	[CompilerGenerated]
	private sealed class 与东且与丄丙业丌丌
	{
		public 丝丟与丝丝且丂世丕 completedTask; //Field offset: 0x10

		public 与东且与丄丙业丌丌() { }

		internal bool 七丞丅丙丑丂丝一不(VisualGameTask x) { }

	}

	[CompilerGenerated]
	private sealed class 专丂丄业丘东丑世上
	{
		public int i; //Field offset: 0x10
		public 丅丕丏东丅与一不万 CS$<>8__locals1; //Field offset: 0x18

		public 专丂丄业丘东丑世上() { }

		internal bool 丌三丒丄东丝丛丁东(丝丟与丝丝且丂世丕 x) { }

		internal bool 丝丌专丌东丅与且丅(丝丟与丝丝且丂世丕 x) { }

	}

	[CompilerGenerated]
	private sealed class 丘世丁业丏三丒业专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool newTasksIsActive; //Field offset: 0x20
		public FreePlayTasksViewWindow <>4__this; //Field offset: 0x28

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
		public 丘世丁业丏三丒业专(int <>1__state) { }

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
	internal bool 丏丞下东七丞东丞丙; //Field offset: 0xA0
	private bool 丑丆丟丆与东三不万; //Field offset: 0xA1
	private List<string> 丘万丘三丙丘丅丑丑; //Field offset: 0xA8
	private bool 丕丕丁丙丒三业丟上; //Field offset: 0xB0
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0xB8

	public bool 上专丏丏上一丞三业
	{
		 get { } //Length: 8
	}

	public bool 且丞七业七且上丗丈
	{
		 get { } //Length: 125
	}

	public FreePlayTasksViewWindow() { }

	public bool CheckTapOnWidgets(Vector3 且丕丈丐丐丒世业丐) { }

	public void Dispose() { }

	public bool get_TasksIsActive() { }

	public bool get_WindowEnabled() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_ClickSwapTasks() { }

	public void U_ToggleVisibleWindow() { }

	private void Update() { }

	internal void 七丞不丈丐一专丈丛() { }

	internal void 丅世丆且上与世丙丌(丝丟与丝丝且丂世丕 业专丐丈丟一丄丅下, FreePlayTaskInstanceView 丐上丕丅万丅万丂丂) { }

	private void 万丄万与且丝万丐上(丝丟与丝丝且丂世丕 万丏三丘丙丝且不万) { }

	private void 万东丅丆丑丑丟丄万() { }

	private void 下丈丏丗丝丏丟下东(丝丟与丝丝且丂世丕 丛且丈丕丅上下世不) { }

	[CompilerGenerated]
	private void 且丅三与丟丅丅丙丏() { }

	private void 丘丗下与一七丒丄上() { }

	[IteratorStateMachine(typeof(丘世丁业丏三丒业专))]
	private IEnumerator 丘丕专丄上丞世丛丆(bool 丈丝丐丞丒丐且丗与) { }

	private void 丘丝丁丁丟丄丞一丁(丝丟与丝丝且丂世丕 世丝丐丌丄三不丌丁) { }

	private bool 丙丅丁与不丝丏丈丝() { }

	private List<丝丟与丝丝且丂世丕> 丛丈丌下丙丌丒一业(List<丝丟与丝丝且丂世丕> 丟丞丘与不下上丁丘, List<string> 丌三丏丑丌丏丑丅且) { }

	private bool 丞七丗七丞丈丟丁丈(丝丟与丝丝且丂世丕 东且丘东且七专丛七) { }

	private bool 丞七丗七丞丈丟丁丈(丝丟与丝丝且丂世丕 东且丘东且七专丛七, int 丌业东丗丌不丝丑丏) { }

	private void 丞世丅丝与万丗且丙() { }

}

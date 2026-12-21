namespace PGCompany;

internal class GameModeLowDeviceWarningBanner : BannerWindow
{
	[CompilerGenerated]
	private sealed class 万七万七丁丄三一丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Task continuePromise; //Field offset: 0x20
		public Action action; //Field offset: 0x28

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
		public 万七万七丁丄三一丑(int <>1__state) { }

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

	public enum 与丆三丗丑三七下丙 : int
	{
		None = 0,
		Warning = 1,
		Block = 2,
	}

	internal static HashSet<String> 下下专丄丕丘丈一丞; //Field offset: 0x0
	internal static HashSet<String> 业一且丘丒丌丕丛丆; //Field offset: 0x8
	internal static bool 丐丝丘丅丗丂丑丁丌; //Field offset: 0x10
	internal static bool 丂三三东丛丙上丏三; //Field offset: 0x11
	[SerializeField]
	private UILabel _messageLabel; //Field offset: 0x1A0
	[SerializeField]
	private UILabel _bottomLabel; //Field offset: 0x1A8
	[SerializeField]
	private UIToggle _notShowAgainToggle; //Field offset: 0x1B0
	[SerializeField]
	private GameObject _notShowAgainToggleGo; //Field offset: 0x1B8
	[SerializeField]
	private GameObject _buttonOkWarningType; //Field offset: 0x1C0
	[SerializeField]
	private GameObject _buttonOkBlockType; //Field offset: 0x1C8
	[SerializeField]
	private GameObject _buttonContinueWarningType; //Field offset: 0x1D0
	private IDisposable 丙七丄丄丈丑丐丕万; //Field offset: 0x1D8
	private TaskCompletionSource<Boolean> 丕业上丞丛丏丗专上; //Field offset: 0x1E0

	internal Task 丆丝东不丁丕东丁丐
	{
		internal get { } //Length: 64
	}

	public GameModeLowDeviceWarningBanner() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_ContinueClose() { }

	public void U_JustClose() { }

	private static void 丁丏七七丄丌丌不且() { }

	private static int 丄丕丕丁丝与丑下丈() { }

	private void 丅丅一丁与丘丛与丕() { }

	private static bool 丅且丑丏丕丗丗东三(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, SceneInfo 世丆丙丘丁丐东丅上) { }

	private void 丆与丏世丈丈东丘丕() { }

	internal Task 上丅丌丕丅一七丙三() { }

	private static void 丏业七丞丄丗不丙丛() { }

	internal static ValueTuple<Boolean, 与丆三丗丑三七下丙> 丝丑与丐且三三丕丒(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, SceneInfo 世丆丙丘丁丐东丅上, bool 丆丕丙丌万丕丈万丄) { }

	private static bool 丞丄丝丒丐丑上不丄(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, SceneInfo 世丆丙丘丁丐东丅上, bool 丆丕丙丌万丕丈万丄) { }

	internal static bool 丞专丗丑丐丒丏丁三(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, SceneInfo 世丆丙丘丁丐东丅上, bool 丆丕丙丌万丕丈万丄, Action 丅丌万专丝丑丟丙丌) { }

	[IteratorStateMachine(typeof(万七万七丁丄三一丑))]
	internal static IEnumerator 丟不东丅丝业丞丄丛(Task 丁丑一且丕丗不丝七, Action 丌且丁丘丈丗丅丒丅) { }

}

//Type is in global namespace

internal sealed class VeteranChestBanner : GameEventOpenChestBase
{
	internal class StateSpec
	{
		[SerializeField]
		internal 丛丒且丛丛一上丑丙 State; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> EnabledObjects; //Field offset: 0x18

		public StateSpec() { }

	}

	[CompilerGenerated]
	private sealed class 丅丈上丒丕丞丐丕且
	{
		public 丛丒且丛丛一上丑丙 newState; //Field offset: 0x10

		public 丅丈上丒丕丞丐丕且() { }

		internal bool 丕东七丝丕万丗业丁(StateSpec s) { }

	}

	[CompilerGenerated]
	private sealed class 丒丏丄丕丞丒丅丘丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VeteranChestBanner <>4__this; //Field offset: 0x20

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
		public 丒丏丄丕丞丒丅丘丆(int <>1__state) { }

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

	internal enum 丛丒且丛丛一上丑丙
	{
		Unknown = 0,
		Main = 1,
		MainChestUnavailable = 2,
		Info = 3,
		NoChestsEvent = 4,
		Spin = 5,
	}

	[CompilerGenerated]
	private static bool <上丈丟丅丟丐丑万万>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private List<StateSpec> _stateSpecs; //Field offset: 0x208
	[SerializeField]
	private GameObject _chestOpenTweener; //Field offset: 0x210
	[SerializeField]
	private float _startSpinDelay; //Field offset: 0x218
	[SerializeField]
	private GameObject _progressBarObject; //Field offset: 0x220
	[SerializeField]
	private AudioClip _mainStateActiveClip; //Field offset: 0x228
	[SerializeField]
	private AudioClip _infoStateActiveClip; //Field offset: 0x230
	private 丛丒且丛丛一上丑丙 丄且丕且丛丌丈与丌; //Field offset: 0x238
	private Coroutine 丕丌一专一丘丐丑丟; //Field offset: 0x240

	internal static bool 丕东丝丂且与丄丌丆
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public VeteranChestBanner() { }

	public override void Back() { }

	public override void Hide() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Show() { }

	public void U_Back() { }

	public void U_Spin() { }

	public void U_ToInfoState() { }

	public void U_ToMainState() { }

	private void 一三丞下丘丄世丙丂() { }

	protected override void 七万丒丈与丗丅不上() { }

	protected override void 丆丕丏丟丁与一世丟(bool 丞丗丏专丕与专丂丞) { }

	private void 万专专丆丛与丂丄三() { }

	private void 丌丕一丄丂丛七万丝(GameEventItem 丂一丈七丈丂且丂丑) { }

	[IteratorStateMachine(typeof(丒丏丄丕丞丒丅丘丆))]
	private IEnumerator 丑丏与一不丄丁丐丙() { }

	[CompilerGenerated]
	private static void 丒丕丅上世丘丒丏万(bool 丁丗世下七丒丑丏丒) { }

	protected override void 专与一丙丁丟与丏丑() { }

	internal static void 丗丘丄与丒专三丌丑(BankBannersHolder 丐业业丝丈不丛丘丏 = null, Action<BannerWindow> 丌东丑丑万且业七丘 = null, Action 丅与丄丛丆一三丟丟 = null) { }

	[CompilerGenerated]
	internal static bool 世东丈丁万丐丒丟丗() { }

	protected override void 丙丕丛丒丙丐下丆丝() { }

	private void 东东一上业丏与丌丕(丛丒且丛丛一上丑丙 丂丑世丂世丟丐丁丂) { }

}

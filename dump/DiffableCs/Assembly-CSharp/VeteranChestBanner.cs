//Type is in global namespace

internal sealed class VeteranChestBanner : GameEventOpenChestBase
{
	public class StateSpec
	{
		[SerializeField]
		internal 丟丐丄下丛且丅丈下 State; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> EnabledObjects; //Field offset: 0x18

		public StateSpec() { }

	}

	[CompilerGenerated]
	private sealed class 丒丐世东专丆业丘丛
	{
		public 丟丐丄下丛且丅丈下 newState; //Field offset: 0x10

		public 丒丐世东专丆业丘丛() { }

		internal bool 世三丅不世万业丛七(StateSpec s) { }

	}

	[CompilerGenerated]
	private sealed class 丝丈东丟世丄万丕丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VeteranChestBanner <>4__this; //Field offset: 0x20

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
		public 丝丈东丟世丄万丕丆(int <>1__state) { }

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

	public enum 丟丐丄下丛且丅丈下 : int
	{
		Unknown = 0,
		Main = 1,
		MainChestUnavailable = 2,
		Info = 3,
		NoChestsEvent = 4,
		Spin = 5,
	}

	[CompilerGenerated]
	private static bool <下丆丐丕丞三与丄丒>k__BackingField; //Field offset: 0x0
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
	private 丟丐丄下丛且丅丈下 世不丕丁丟丑且且丅; //Field offset: 0x238
	private Coroutine 丂一丆丆丐丒万下丅; //Field offset: 0x240

	internal static bool 丈丗一丑一丏业专丒
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public VeteranChestBanner() { }

	public virtual void Back() { }

	public virtual void Hide() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_Back() { }

	public void U_Spin() { }

	public void U_ToInfoState() { }

	public void U_ToMainState() { }

	private void 七丘不丕丛丞丂丈业() { }

	[CompilerGenerated]
	internal static bool 七丙业丅丝丟世丙一() { }

	protected virtual void 丄丁一丒一丅业丝丒() { }

	[CompilerGenerated]
	private static void 丅丐下下与丕丏丙丅(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丈七丞丘丕丕东丞丄(丟丐丄下丛且丅丈下 丏丁上丙丘东丌丌丕) { }

	[IteratorStateMachine(typeof(丝丈东丟世丄万丕丆))]
	private IEnumerator 不丏七丒七丅丞三且() { }

	protected virtual void 丏与丞三丗丄丗东丐() { }

	protected virtual void 丐下与丑丛丘万丄与() { }

	internal static void 专七丐丐与丘丝丁万(BankBannersHolder 丘与与丌丕一丙丂且 = null, Action<BannerWindow> 丐丕丏万下丒专丘与 = null, Action 七与一一业丒丄丕一 = null) { }

	protected virtual void 业世丐丝三丐与丙世(bool 上丗丕丗丞丛丒且世) { }

	private void 丝一世七丆与丝丂东() { }

	private void 丞丂丝丞下万不丈丞(GameEventItem 丂丛且丒且丈上不东) { }

}

//Type is in global namespace

internal sealed class ClanWarV2TributeView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丅万丟丂丆丙且一丂, bool> <>9__23_0; //Field offset: 0x8
		public static Func<丅万丟丂丆丙且一丂, bool> <>9__23_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 下丄与与业丒业丛一(丅万丟丂丆丙且一丂 it) { }

		internal bool 丟专丌七不丕丛且三(丅万丟丂丆丙且一丂 it) { }

	}

	[CompilerGenerated]
	private sealed class 丅丑世丗且丆丄丟丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanWarV2TributeView <>4__this; //Field offset: 0x20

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
		public 丅丑世丗且丆丄丟丟(int <>1__state) { }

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

	internal static bool 东丄专丝丑丒丞东七; //Field offset: 0x0
	[SerializeField]
	private BoxCollider _tributeContBoxCollider; //Field offset: 0x50
	[SerializeField]
	private GameObject tributeTimerState; //Field offset: 0x58
	[SerializeField]
	private GameObject underSiegeState; //Field offset: 0x60
	[SerializeField]
	private GameObject collectTributeState; //Field offset: 0x68
	[SerializeField]
	private GameObject noTributeState; //Field offset: 0x70
	[SerializeField]
	private GameObject goblinUnderSiegeState; //Field offset: 0x78
	[SerializeField]
	private GameObject goblinNoUnderSiegeState; //Field offset: 0x80
	[SerializeField]
	private GameObject goblinNoIncomeState; //Field offset: 0x88
	[SerializeField]
	private TimerUI _goblinTimerUnderSiege; //Field offset: 0x90
	[SerializeField]
	private TimerUI _goblinTimerNoUnderSiege; //Field offset: 0x98
	[SerializeField]
	private TimerUI _goblinTimerNoIncome; //Field offset: 0xA0
	[SerializeField]
	private TimerUI clanTributeTimer; //Field offset: 0xA8
	[SerializeField]
	private UILabel silverTributeReward; //Field offset: 0xB0
	[SerializeField]
	private UILabel silverTributeRewardBuff; //Field offset: 0xB8
	[SerializeField]
	private GameObject silverTributeRewardBuffHolder; //Field offset: 0xC0
	[SerializeField]
	private UILabel shildsTributeReward; //Field offset: 0xC8
	[SerializeField]
	private ClanWarV2TributeAnimation _tributeAnimation; //Field offset: 0xD0
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0xD8
	private Coroutine 丄丆丅丑专丛丅世丆; //Field offset: 0xE0
	private IDisposable 丁丌丗业丕丄东万丟; //Field offset: 0xE8

	public ClanWarV2TributeView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CollectTribureButton() { }

	[IteratorStateMachine(typeof(丅丑世丗且丆丄丟丟))]
	private IEnumerator 丄丄丄丏业上专丏不() { }

	private void 丅丗丐丑丑丙丒丟丘() { }

	internal void 丆一专丝丒丗丄世一() { }

	private void 丞丆与丒丝丄丄丟丁(List<丐与下丘丁丒丁三丙> 丗丄与丛丙丏丂不丆) { }

}

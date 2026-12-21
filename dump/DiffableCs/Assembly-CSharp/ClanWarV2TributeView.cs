//Type is in global namespace

internal sealed class ClanWarV2TributeView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<七丗丛丁丗与三不万, Boolean> <>9__23_0; //Field offset: 0x8
		public static Func<七丗丛丁丗与三不万, Boolean> <>9__23_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丄且丝丘不丒丈丑丒(七丗丛丁丗与三不万 it) { }

		internal bool 且丂丟东丄上上丝世(七丗丛丁丗与三不万 it) { }

	}

	[CompilerGenerated]
	private sealed class 丅业丆业三七丏一七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClanWarV2TributeView <>4__this; //Field offset: 0x20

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
		public 丅业丆业三七丏一七(int <>1__state) { }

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

	internal static bool 丏丒世丙丆丕专丏三; //Field offset: 0x0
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
	private Coroutine 上丑七丐丗世丂丛世; //Field offset: 0xE0
	private IDisposable 业丝专丟不丙丑上七; //Field offset: 0xE8

	public ClanWarV2TributeView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_CollectTribureButton() { }

	private void 万丅业世世丐丈下丘(List<且丄丂下丝丙丘业丒> 世丟丞丝三丝丗丁丆) { }

	private void 与丑丁下丒丈丒业丁() { }

	internal void 丒丝专下专丐丛丛专() { }

	[IteratorStateMachine(typeof(丅业丆业三七丏一七))]
	private IEnumerator 丙丗与万丁丘丙不且() { }

}

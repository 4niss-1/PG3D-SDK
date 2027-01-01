namespace Rilisoft;

internal sealed class LotteryPityCountersView : LotteryPityViewBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<int> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 上丂丝世上丟丁丗一(int opens) { }

	}

	internal sealed class ChestCounter
	{
		public GameObject root; //Field offset: 0x10
		public UILabel counterLabel; //Field offset: 0x18
		public UIWidget fill; //Field offset: 0x20
		public GameObject stateDefault; //Field offset: 0x28
		public GameObject stateOneLeft; //Field offset: 0x30
		public GameObject stateFull; //Field offset: 0x38
		public GameObject stateCollected; //Field offset: 0x40
		public GameObject gainLabel; //Field offset: 0x48
		public GameObject guaranteedTag; //Field offset: 0x50
		public GameObject nextGunTooltip; //Field offset: 0x58

		public ChestCounter() { }

	}

	[CompilerGenerated]
	private sealed class 下与丐与万丛丅丅丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丁不一丒丂丗丆东丂 gameEvent; //Field offset: 0x20
		public 世丏七东下丘东丐业 show; //Field offset: 0x28
		public LotteryPityCountersView <>4__this; //Field offset: 0x30
		private 丑七丙不丈丑丈丂丑 <chest>5__2; //Field offset: 0x38
		private ChestCounter <counter>5__3; //Field offset: 0x40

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
		public 下与丐与万丛丅丅丏(int <>1__state) { }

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

	[SerializeField]
	private List<ChestCounter> _counters; //Field offset: 0x38
	[SerializeField]
	private UILabel _ruleLabel; //Field offset: 0x40
	[SerializeField]
	private List<GameObject> _grantFlowObjects; //Field offset: 0x48
	[SerializeField]
	private GameObject _superGainLabel; //Field offset: 0x50

	public LotteryPityCountersView() { }

	private void Awake() { }

	protected override void 与丟上丒丕丝世不丞(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 与丆与万下丗丝丌丒 下上丞丐专三丁三丕) { }

	private static void 丗一丘丘业丛东丑三(UIWidget 上丗丏丂一专丆东丙, float 丝业丙丁丗丄丕丄丏) { }

	private static void 丗丟不一丈丅丂丐丟(ChestCounter 万丘丘七丅丛丞三丂, int 不丆东丘丝丐丐丒专, int 丛丏专丞上丙丙专下, bool 不丐上丏丂专丕万不) { }

	[IteratorStateMachine(typeof(下与丐与万丛丅丅丏))]
	protected override IEnumerator 丟丗丑丄上丗丞专世(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 世丏七东下丘东丐业 丐丏下下万世与丕世) { }

}

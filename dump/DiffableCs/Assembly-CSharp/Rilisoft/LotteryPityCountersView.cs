namespace Rilisoft;

internal sealed class LotteryPityCountersView : LotteryPityViewBase
{
	public sealed class ChestCounter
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
	private sealed class 万丘丄丂丂丗专万丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 业丕丆三丁丏丒且丒 gameEvent; //Field offset: 0x20
		public 丌丁丞世一丛东业丏 show; //Field offset: 0x28
		public LotteryPityCountersView <>4__this; //Field offset: 0x30
		private 丑一丞丏丁万丁一丟 <chest>5__2; //Field offset: 0x38
		private ChestCounter <counter>5__3; //Field offset: 0x40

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
		public 万丘丄丂丂丗专万丘(int <>1__state) { }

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

	[IteratorStateMachine(typeof(万丘丄丂丂丗专万丘))]
	protected virtual IEnumerator 七丅丗万专七世丘丝(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 丌丁丞世一丛东业丏 丟丕丝丏丏丞一世七) { }

	private static void 万丄下专不丁丐丛三(ChestCounter 丛丛丈丂且丗东且世, int 丏专上且丗不丂下丁, int 丆丅东丈丑丅丗丕上, bool 七东丄上丂丛丞七丑) { }

	private static void 丈丕下一且且丈万世(UIWidget 上万业丂上世三丆万, float 丟丁丆丗丆丂丆与丐) { }

	protected virtual void 与东世三与丞丒三东(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 万丙丁丈三丟丟不一 且专丆丑与丂丟不与) { }

}

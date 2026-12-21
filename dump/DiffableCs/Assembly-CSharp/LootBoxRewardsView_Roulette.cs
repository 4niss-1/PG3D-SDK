//Type is in global namespace

internal sealed class LootBoxRewardsView_Roulette : LootBoxRewardsView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__66_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 不丆三上且与业且且(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 丅丑丟丄丝下三丐上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LootBoxRewardsView_Roulette <>4__this; //Field offset: 0x20
		private float <currentPreDropTime>5__2; //Field offset: 0x28
		private bool <finalPreDropShown>5__3; //Field offset: 0x2C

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
		public 丅丑丟丄丝下三丐上(int <>1__state) { }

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
	private sealed class 丌业丏丅丗丐丁丄三
	{
		public 丙业上丌下丐丌下三 reward; //Field offset: 0x10

		public 丌业丏丅丗丐丁丄三() { }

		internal bool 丅一业三丗丆丄且一(LootBoxRewardView x) { }

		internal bool 且三丄不丘一丙丈专(LootBoxRewardView x) { }

	}

	[CompilerGenerated]
	private Action 丞东一丈丘丂丌与丗; //Field offset: 0x118
	[CompilerGenerated]
	private Action 丙丅丆丅专丑丟丑丟; //Field offset: 0x120
	[CompilerGenerated]
	private Action<丙业上丌下丐丌下三> 丕丌丑丂丞下丏丝丑; //Field offset: 0x128
	[SerializeField]
	private AudioClip onSelectItemClip; //Field offset: 0x130
	[SerializeField]
	private AudioClip onPreDropItemClip; //Field offset: 0x138
	[SerializeField]
	private AudioClip onDropItemClip; //Field offset: 0x140
	[Header("Animation Settings")]
	public float startDelay; //Field offset: 0x148
	public float timeStep; //Field offset: 0x14C
	public float finishDelay; //Field offset: 0x150
	public float droppedRewardShowTime; //Field offset: 0x154
	public float preDropTime; //Field offset: 0x158
	public float finalPreDropDistance; //Field offset: 0x15C
	[Header("Looped Scroll Settings")]
	[SerializeField]
	private LootBoxRewardView droppedRewardView; //Field offset: 0x160
	[SerializeField]
	private LoopedScrollItemSelector itemSelector; //Field offset: 0x168
	[SerializeField]
	public UIPanel scrollPanel; //Field offset: 0x170
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x178
	[SerializeField]
	private Transform scrollContent; //Field offset: 0x180
	[SerializeField]
	private UIWrapContent wrapContent; //Field offset: 0x188
	[SerializeField]
	private List<UIRect> anchoredToScrollPanel; //Field offset: 0x190
	[Header("Scroll Settings")]
	[SerializeField]
	private float maxScrollWidht; //Field offset: 0x198
	[SerializeField]
	private float screenWidhtOffset; //Field offset: 0x19C
	public float finalLapsCount; //Field offset: 0x1A0
	public float randomOffset; //Field offset: 0x1A4
	public float distanceDelta; //Field offset: 0x1A8
	public float scrollSpeed; //Field offset: 0x1AC
	public float scrollAcceleration; //Field offset: 0x1B0
	public int countForMiltipyer; //Field offset: 0x1B4
	public float deltaMiltipyer; //Field offset: 0x1B8
	public float maxFinalStepTime; //Field offset: 0x1BC
	private List<KeyValuePair`2<LootBoxRewardView, 丙业上丌下丐丌下三>> 丝七丅丝丞专丈专丁; //Field offset: 0x1C0
	private float 七丈丈丅世丞不业丐; //Field offset: 0x1C8
	private float 丄世丞不丕丄丄丌丑; //Field offset: 0x1CC
	private KeyValuePair<LootBoxRewardView, 丙业上丌下丐丌下三> 丗丛与丝丂丟业上丗; //Field offset: 0x1D0
	private Nullable<Vector3> 丁下丗丑丏上世丏丆; //Field offset: 0x1E0
	private Nullable<Vector3> 七丟丙东上丑世丑丛; //Field offset: 0x1F0
	private float 丏丘丗业业一丈业不; //Field offset: 0x200

	internal event Action<丙业上丌下丐丌下三> 丕丌丑丂丞下丏丝丑
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal event Action 丙丅丆丅专丑丟丑丟
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丞东一丈丘丂丌与丗
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal 七丗丛丁丗与三不万 七丏丏丈丞丑且丗丐
	{
		internal get { } //Length: 210
	}

	internal float 上丛且专东丕丂丙丗
	{
		internal get { } //Length: 112
	}

	internal float 不与丞丛丏丛下世专
	{
		internal get { } //Length: 112
	}

	public LootBoxRewardsView_Roulette() { }

	public void ForceFinishAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetFinalTargetPosition() { }

	private float 一下世丘丂不三丌丕() { }

	internal float 一丝不丒丂世丛且万() { }

	[CompilerGenerated]
	internal void 七专丄三丘丅与下且(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丈丆丗与不丑丈丘与() { }

	[CompilerGenerated]
	internal void 丈丙丑丘一丞丄丕丞(Action 丒丂丐丘丂三丅丐丕) { }

	internal float 上七丝丏丌丛丄上世() { }

	[IteratorStateMachine(typeof(丅丑丟丄丝下三丐上))]
	protected virtual IEnumerator 下丏七丙丟下丘丏世() { }

	internal virtual void 丌不丁丏丂丟不丌下() { }

	private void 丌世且丆世丁专丛丐(Nullable<KeyValuePair`2<LootBoxRewardView, 丙业上丌下丐丌下三>> 不丌丝东业丐不丞丅) { }

	private void 丌东上丙东丟丟不一() { }

	private void 不世丅专业业丗丆万() { }

	internal 七丗丛丁丗与三不万 与丅东丛丆丁不丁丘() { }

	private void 丐上丞不业丏下丗丆() { }

	protected virtual void 丐丝丙丆丁业丅三丆() { }

	private void 丑丂丗万丒丕东丐丐() { }

	[CompilerGenerated]
	internal void 丒丑丏丙丆业不东丂(Action<丙业上丌下丐丌下三> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丒丛上丑丆万丒丞世(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丗丈世万专丗丏丌三() { }

	[CompilerGenerated]
	internal void 丗丞与丅丅丆丈丁丏(Action<丙业上丌下丐丌下三> 丒丂丐丘丂三丅丐丕) { }

	private void 丕一丌三上上专丏丆() { }

	[CompilerGenerated]
	private void 世东丐丁与丆东丑丐() { }

	internal virtual void 丘丅业丅不丑丟丗丟(丌七三丘丁上丞丅丄 业丄丞丙丐业丕下世) { }

	private float 丙丈七三丝丈七世上(LootBoxRewardView 丗丛与丝丂丟业上丗) { }

	protected virtual void 丛丗丐上丒七世丒丆() { }

	[CompilerGenerated]
	internal void 丟七丕专专丝且丑丆(Action 丒丂丐丘丂三丅丐丕) { }

}

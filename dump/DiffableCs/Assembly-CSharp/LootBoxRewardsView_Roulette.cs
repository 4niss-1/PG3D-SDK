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

		internal void 三丂世丂下一业万丒(UIRect x) { }

	}

	[CompilerGenerated]
	private sealed class 不丝三万业丞丁丁丄
	{
		public 丈丞丝丐丙一丂丂丙 reward; //Field offset: 0x10

		public 不丝三万业丞丁丁丄() { }

		internal bool 三三一与丒丅丟丘丙(LootBoxRewardView x) { }

		internal bool 且下上丑上丞丒一丐(LootBoxRewardView x) { }

	}

	[CompilerGenerated]
	private sealed class 丛三一业丟不下万不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LootBoxRewardsView_Roulette <>4__this; //Field offset: 0x20
		private float <currentPreDropTime>5__2; //Field offset: 0x28
		private bool <finalPreDropShown>5__3; //Field offset: 0x2C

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
		public 丛三一业丟不下万不(int <>1__state) { }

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

	[CompilerGenerated]
	private Action 丌丞与丈丛上丒且一; //Field offset: 0x118
	[CompilerGenerated]
	private Action 丞丂专丂三万丆且丈; //Field offset: 0x120
	[CompilerGenerated]
	private Action<丈丞丝丐丙一丂丂丙> 丒专丘且丒丘上东与; //Field offset: 0x128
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
	private List<KeyValuePair<LootBoxRewardView, 丈丞丝丐丙一丂丂丙>> 世三丒丁世上三丂丁; //Field offset: 0x1C0
	private float 下世东东丆业东丑丘; //Field offset: 0x1C8
	private float 丞丝下世丄业丞丆丟; //Field offset: 0x1CC
	private KeyValuePair<LootBoxRewardView, 丈丞丝丐丙一丂丂丙> 世丐不世不东万丘丈; //Field offset: 0x1D0
	private Nullable<Vector3> 三丞丏丘不丛万丛丗; //Field offset: 0x1E0
	private Nullable<Vector3> 丌七业专丏丆世丛丁; //Field offset: 0x1F0
	private float 丟万万下丅丙上丛丞; //Field offset: 0x200

	internal event Action 丌丞与丈丛上丒且一
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action<丈丞丝丐丙一丂丂丙> 丒专丘且丒丘上东与
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event Action 丞丂专丂三万丆且丈
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal float 丅不上丙丁万七与丈
	{
		 get { } //Length: 112
	}

	internal float 丗丆丛七丞上丁专且
	{
		 get { } //Length: 112
	}

	internal 丅万丟丂丆丙且一丂 丕丅万不丕丘丂专丕
	{
		 get { } //Length: 210
	}

	public LootBoxRewardsView_Roulette() { }

	public void ForceFinishAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetFinalTargetPosition() { }

	private void 一上丟世七丌丒丙丟() { }

	private void 丂一一丄丟丌丆业丌() { }

	[CompilerGenerated]
	private void 七丄七丆丁丒丟丙丄() { }

	[IteratorStateMachine(typeof(丛三一业丟不下万不))]
	protected override IEnumerator 七丅三丈万丝丑丏且() { }

	internal override void 丅丞与业世七丂万丂(丗丘专业丞丗丅丕与 丌丑丈丁丁一丕七下) { }

	[CompilerGenerated]
	internal void 丆三丄七丏不且丅丏(Action 丁丗世下七丒丑丏丒) { }

	internal override void 丆业丆丛且丄东丛丑() { }

	private float 三丄丞上丐丏一丟丈() { }

	internal float 上丝下且丒丁世丌世() { }

	internal float 下丝丞不专东世丘丐() { }

	private void 与丆丝东且东与上丑() { }

	private void 丏业七下下东丝世专() { }

	private float 丑丅丂丐下丌丛丐下(LootBoxRewardView 世丐不世不东万丘丈) { }

	protected override void 丒丝丞丒上上丕丞一() { }

	private void 专丅上与不且专丞丈(Nullable<KeyValuePair<LootBoxRewardView, 丈丞丝丐丙一丂丂丙>> 丂上丟三东七世丕与) { }

	private void 专专丗丑七丒世一不() { }

	private void 丘丐东丏丛丌丅丂丕() { }

	[CompilerGenerated]
	internal void 丘丕不业业丐世三丁(Action<丈丞丝丐丙一丂丂丙> 丁丗世下七丒丑丏丒) { }

	internal 丅万丟丂丆丙且一丂 业七丘丄专丒丑世丄() { }

	private void 丛下且一丝丝丐丂丗() { }

	[CompilerGenerated]
	internal void 丛不上专业丌丈丗丏(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丛与丈世丆七丐一不(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丛丛丗丄三丒下万且(Action<丈丞丝丐丙一丂丂丙> 丁丗世下七丒丑丏丒) { }

	protected override void 丞上丗丟丑丄不丅不() { }

	[CompilerGenerated]
	internal void 丞丌三丐丅丂且丁丞(Action 丁丗世下七丒丑丏丒) { }

}

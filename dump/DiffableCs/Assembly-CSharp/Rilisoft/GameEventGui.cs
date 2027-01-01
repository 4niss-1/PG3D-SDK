namespace Rilisoft;

internal sealed class GameEventGui : AbstractGameEventGui
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, bool> <>9__50_0; //Field offset: 0x8
		public static Func<DroppedItemData, GameEventItemData> <>9__68_2; //Field offset: 0x10
		public static Func<DroppedItemData, bool> <>9__68_0; //Field offset: 0x18
		public static Func<DroppedItemData, GameEventItem> <>9__68_1; //Field offset: 0x20
		public static Func<DroppedItemData, bool> <>9__82_0; //Field offset: 0x28
		public static Func<DroppedItemData, bool> <>9__82_1; //Field offset: 0x30
		public static Func<DroppedItemData, GameEventItemData> <>9__82_2; //Field offset: 0x38
		public static Func<LotteryPityViewBase, bool> <>9__87_0; //Field offset: 0x40
		public static Func<DroppedItemData, bool> <>9__88_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal GameEventItemData 丁丆丕丟七万丄东三(DroppedItemData i) { }

		internal bool 丆上东丂上丅丏丅丐(DroppedItemData item) { }

		internal bool 下丛东丑七丝丕丄丗(DroppedItemData i) { }

		internal bool 不丝丛丁丞与丅专丏(DroppedItemData item) { }

		internal bool 丏上不丗丂丄丐丗不(LotteryPityViewBase view) { }

		internal bool 丗丆丐丂丗丙与七丄(GameObject desc) { }

		internal GameEventItem 世东丁丗丌业丑丈丁(DroppedItemData i) { }

		internal GameEventItemData 丘丒业丏丑不丏丌丝(DroppedItemData d) { }

		internal bool 东丗丌丛三东且丈丌(DroppedItemData item) { }

	}

	[CompilerGenerated]
	private sealed class 上丛东一丐丄上与不
	{
		public GameEventGui <>4__this; //Field offset: 0x10
		public 丕万丑丗丏丟万东丟 spinPrice; //Field offset: 0x18
		public 丁不一丒丂丗丆东丂 gameEvent; //Field offset: 0x20
		public int spinsCount; //Field offset: 0x28
		public bool isFreeSpin; //Field offset: 0x2C
		public 丑七丙不丈丑丈丂丑 selectedChest; //Field offset: 0x30
		public Nullable<GameEventType> type; //Field offset: 0x38

		public 上丛东一丐丄上与不() { }

		internal void 丌七丐业丂丛三丈下() { }

		internal void 丟丝丙丞丘业专丂丞() { }

	}

	[CompilerGenerated]
	private sealed class 丌七万丙丌东丑不丄
	{
		public bool closed; //Field offset: 0x10

		public 丌七万丙丌东丑不丄() { }

		internal void 东丌三丘三丐丛三与() { }

	}

	[CompilerGenerated]
	private sealed class 丌丏丆丑丘丂丆世七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		private DroppedItemData <reward>5__2; //Field offset: 0x28
		private GameEventItem <eventItem>5__3; //Field offset: 0x30
		private List<GameEventItemData> <dropDatas>5__4; //Field offset: 0x38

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
		public 丌丏丆丑丘丂丆世七(int <>1__state) { }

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
	private sealed class 丌专不三丑丂丕一丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		public List<丗丈东丘东丞丟业丐> pending; //Field offset: 0x28
		private 丌七万丙丌东丑不丄 <>8__1; //Field offset: 0x30
		public LotteryPityViewBase pityView; //Field offset: 0x38
		private Enumerator<丗丈东丘东丞丟业丐> <>7__wrap1; //Field offset: 0x40
		private 丗丈东丘东丞丟业丐 <guarantee>5__3; //Field offset: 0x58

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
		public 丌专不三丑丂丕一丈(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[CompilerGenerated]
	private sealed class 丌业丕丞丑与丌三丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		private float <timeLeft>5__2; //Field offset: 0x28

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
		public 丌业丕丞丑与丌三丏(int <>1__state) { }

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
	private sealed class 丐丂世一丂丑万丘东
	{
		public int chestId; //Field offset: 0x10

		public 丐丂世一丂丑万丘东() { }

		internal bool 丘丐丅丘丛一世丏不(丑七丙不丈丑丈丂丑 c) { }

	}

	[CompilerGenerated]
	private sealed class 世一丌东与专丙且东 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		public LotteryPityViewBase pityView; //Field offset: 0x28
		public 世丏七东下丘东丐业 show; //Field offset: 0x30
		public Action onFinish; //Field offset: 0x38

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
		public 世一丌东与专丙且东(int <>1__state) { }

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
	private sealed class 丘丏万丞丘丌丒丝丛
	{
		public List<DroppedItemData> readyForDropItems; //Field offset: 0x10
		public Nullable<GameEventType> type; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20

		public 丘丏万丞丘丌丒丝丛() { }

		internal void 丅世丒丝丂丄七七丂() { }

	}

	[CompilerGenerated]
	private sealed class 东万且丅丁七下丌丙
	{
		public Action endlessScrollEndAction; //Field offset: 0x10
		public 丕万丑丗丏丟万东丟 analyticsPrice; //Field offset: 0x18
		public 与丆与万下丗丝丌丒 pityBefore; //Field offset: 0x20
		public int superBefore; //Field offset: 0x28
		public 上丛东一丐丄上与不 CS$<>8__locals1; //Field offset: 0x30

		public 东万且丅丁七下丌丙() { }

		internal void 丌丁与下三不丛丈丕(丞丆丞三丕七丁丁与 result) { }

	}

	[CompilerGenerated]
	private sealed class 丞丛世丂丗丐丞丘一
	{
		public int chestId; //Field offset: 0x10

		public 丞丛世丂丗丐丞丘一() { }

		internal bool 丏丛丂丒丙万丏丏丌(丑七丙不丈丑丈丂丑 c) { }

	}

	[SerializeField]
	private AbstractGameEventView _mainView; //Field offset: 0x90
	[SerializeField]
	private GameEventInfoView _infoView; //Field offset: 0x98
	[SerializeField]
	private GameEventItemsView _rewardsView; //Field offset: 0xA0
	[SerializeField]
	private GameEventItemsView _rewardsHistoryView; //Field offset: 0xA8
	[SerializeField]
	private GameObject _progressObject; //Field offset: 0xB0
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0xB8
	[SerializeField]
	private GameObject _bankHolder; //Field offset: 0xC0
	[SerializeField]
	private GameObject _buttonGoToEventHub; //Field offset: 0xC8
	[SerializeField]
	private GameObject _buttonNotificationOffers; //Field offset: 0xD0
	[SerializeField]
	private BonusPromotionsView bonusPromotionsView; //Field offset: 0xD8
	[SerializeField]
	private GameObject CameraContainer; //Field offset: 0xE0
	[HideInInspector]
	public GameEventExtendedEventInfoView ExtendedInfoEventView; //Field offset: 0xE8
	[HideInInspector]
	public GameEventRewardView RewardView; //Field offset: 0xF0
	[CompilerGenerated]
	private Action 专丌丛丞业世世世丛; //Field offset: 0xF8
	[CompilerGenerated]
	private Action 丗专一丒万丂丘丟丕; //Field offset: 0x100
	private PetRenameWindov 丞丑丏专七三丅七丟; //Field offset: 0x108
	private LotteryPityViewBase 丝丒丏丏与丙专丄丄; //Field offset: 0x110
	private 世丏七东下丘东丐业 业专丏丞丈三世丅不; //Field offset: 0x118
	private 世丏七东下丘东丐业 丘下丅丒七七丝丘且; //Field offset: 0x120
	private LotteryPityScaleView 丄上且丙东丗丟上丞; //Field offset: 0x128
	private bool 丅世丟丞丈不丈东东; //Field offset: 0x130
	private bool 专丘丄一丞与丈丐丕; //Field offset: 0x131
	private Dictionary<string, object> 业丝专七丄且丏丏上; //Field offset: 0x138
	private readonly List<DroppedItemData> 丌三上上丂东一世七; //Field offset: 0x140
	[CompilerGenerated]
	private 不专丗丞丅丒丝丆丈 <上不与丘不丘业一丗>k__BackingField; //Field offset: 0x148
	private Coroutine 丌丅丗万丆上业世丏; //Field offset: 0x150
	private bool 上丏丗不万丅丄丗丁; //Field offset: 0x158
	private Coroutine 丂且丝丟三丝丟业丅; //Field offset: 0x160
	private bool 七丝业不丆一上下丝; //Field offset: 0x168

	public event Action 专丌丛丞业世世世丛
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action 丗专一丒万丂丘丟丕
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal bool 丂丛七丌七下上三丑
	{
		 get { } //Length: 114
	}

	private static string 七世丑一与丟丌七丘
	{
		 get { } //Length: 83
	}

	private LotteryPityViewBase 丄下丏丂丂业业丙业
	{
		 get { } //Length: 408
	}

	private static string 丆丗世丄七丟丅与丞
	{
		 get { } //Length: 83
	}

	internal 不专丗丞丅丒丝丆丈 不世丈丘一三一丌丏
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal bool 与丐丈下三丝丞东上
	{
		 get { } //Length: 860
	}

	private static string 专丟不丆专丛一丙业
	{
		 get { } //Length: 83
	}

	internal bool 丞丁丝丗业与业丑丐
	{
		 get { } //Length: 32
	}

	public GameEventGui() { }

	[CompilerGenerated]
	public void add_OnTouchBlockerDisabled(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnTouchBlockerEnabled(Action 丁丗世下七丒丑丏丒) { }

	protected override void Awake() { }

	internal override void BackRequest() { }

	public void HandleCoinsShop() { }

	public void Hide() { }

	public override void HideWindow() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerDisabled(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerEnabled(Action 丁丗世下七丒丑丏丒) { }

	public override void SetContext(丁不一丒丂丗丆东丂 丒专丐不丌丄丙丆丂) { }

	public override void ShowBuyCurrencyGui(string 丟七且丞丛东丗三丘) { }

	public void ShowChildEventInfo() { }

	public void ShowCurrentEventInfo() { }

	public void ShowCurrentEventInfo(int 丕且丑丂丟丆丒丞七) { }

	public void ShowInfo() { }

	public void ShowRewardsHistory() { }

	public override void ShowWindow(丁不一丒丂丗丆东丂 丒专丐不丌丄丙丆丂 = null) { }

	public override void Spin(int 丑丏丟丞且丐丙丒专) { }

	public void Spin() { }

	protected override void Start() { }

	public void U_GoToEventHub() { }

	protected override void Update() { }

	[IteratorStateMachine(typeof(丌业丕丞丑与丌三丏))]
	private IEnumerator 一丁丗东丙与一丗上() { }

	private void 一丑丟丝丅丁一丂丄() { }

	[CompilerGenerated]
	internal 不专丗丞丅丒丝丆丈 一丗上与丟丙一下丌() { }

	private void 丁专与丞丁丏丄丛丒(bool 丕丏东丈丘丏东丏一) { }

	private void 丂上万业丙丑丘丂丘() { }

	private LotteryPityViewBase 丂不业丑丟一不与丞() { }

	internal void 七丙三且一丑丈丅一(bool 业专丅专丂丙丘丁丐) { }

	private void 丄丁丕丈与丑东丄七() { }

	internal bool 丄丈丞七丙丄七上下() { }

	internal override void 丄世丛与下专上万丗(object 丕丟业丆与下东丞与) { }

	private void 丅且丑业东一丝三上() { }

	private void 丅业一世不下丅下东() { }

	private void 丆万丟世丙世丑丒丗() { }

	private void 万三丑丅丁丕丘丟丗(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁) { }

	internal void 万丕丒万丟丘丐一万(int 丕且丑丂丟丆丒丞七) { }

	internal static void 丈丑且专丗一且上丏(GameEventExtendedEventInfoView 东丕丞万一丛下丗上) { }

	private void 上丐上丒丐专丐与与() { }

	internal bool 下丘万丄一丆丑世三() { }

	private void 丌丏丑上丘丅丈丛东(丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁) { }

	[IteratorStateMachine(typeof(丌专不三丑丂丕一丈))]
	private IEnumerator 丌且丈丈丗丑丈丄丙(LotteryPityViewBase 专万东丆东丌丆丕丙, List<丗丈东丘东丞丟业丐> 丐丈丞丛丞丂丌丄丟) { }

	[IteratorStateMachine(typeof(丌丏丆丑丘丂丆世七))]
	private IEnumerator 与且万上丂万丌丂与() { }

	private bool 丏下丂丅东丒万丕丑() { }

	[CompilerGenerated]
	internal void 丐东丌丅丗上上下业(不专丗丞丅丒丝丆丈 丁丗世下七丒丑丏丒) { }

	private void 丑丕与业丛上且丒丟(bool 三丆丟世东丞专不丕) { }

	private bool 专丙专世丕丈丕业丄(LotteryPityViewBase 专万东丆东丌丆丕丙, 世丏七东下丘东丐业 丐丏下下万世与丕世) { }

	internal void 专丝不丄且丛丘业丆(bool 业专丅专丂丙丘丁丐) { }

	private void 且丕丗丁且且万丄丒() { }

	private static string 且世丌上三丞七丄丞() { }

	private void 丕与且万丌丁丂七丄() { }

	private void 丕且丕丆丟且丙业丄() { }

	[IteratorStateMachine(typeof(世一丌东与专丙且东))]
	private IEnumerator 丕丞万世丘丄丕丅专(LotteryPityViewBase 专万东丆东丌丆丕丙, 世丏七东下丘东丐业 丐丏下下万世与丕世, Action 丐丒丑七丙丟丁世丗) { }

	private static string 世业丄丙丌丂丞丞丅() { }

	internal bool 丘业三世不丐东东东() { }

	private void 业丈业下上丑丆业丐(DroppedItemData 丂上丟三东七世丕与) { }

	internal void 丛不丒丑丅丈业丒丛() { }

	private static string 东丄丆专丟丝丌丏丐() { }

	private void 丝不丛丙丁丆丞丟三() { }

	private void 丞丈世丗不丕丟丗丒() { }

	private static 世丏七东下丘东丐业 丞丑与下丕丆丙丑丙(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, int 丑丏丟丞且丐丙丒专, bool 专丞与丕丕丑丞丆万, List<DroppedItemData> 专丂丑丅丄丑丕七丁) { }

	internal void 丞且上丆丛丒丒丞丞(bool 丂丘丕丏一丂丌丙下 = true, bool 丐与东丒业丈丆丂七 = false) { }

	private void 丟丘丆丌丞丅不丒丒() { }

}

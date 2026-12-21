namespace Rilisoft;

internal sealed class GameEventGui : AbstractGameEventGui
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__42_0; //Field offset: 0x8
		public static Func<DroppedItemData, GameEventItemData> <>9__58_2; //Field offset: 0x10
		public static Func<DroppedItemData, Boolean> <>9__58_0; //Field offset: 0x18
		public static Func<DroppedItemData, GameEventItem> <>9__58_1; //Field offset: 0x20
		public static Func<DroppedItemData, Boolean> <>9__72_0; //Field offset: 0x28
		public static Func<DroppedItemData, Boolean> <>9__72_1; //Field offset: 0x30
		public static Func<DroppedItemData, GameEventItemData> <>9__72_2; //Field offset: 0x38
		public static Func<LotteryPityViewBase, Boolean> <>9__77_0; //Field offset: 0x40
		public static Func<DroppedItemData, Boolean> <>9__78_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal bool 丂下下世丕不丙丅三(DroppedItemData item) { }

		internal GameEventItemData 丈丛三丌不丂一丈丒(DroppedItemData i) { }

		internal bool 上丑与丐丄专七丆丞(DroppedItemData i) { }

		internal GameEventItemData 丏丝丒不丈丏且上且(DroppedItemData d) { }

		internal bool 丒丟上丞三丒与丂万(GameObject desc) { }

		internal bool 丘丑业专丐丙下丞丐(LotteryPityViewBase view) { }

		internal bool 丙丂专专上上东丗丂(DroppedItemData item) { }

		internal bool 丞丗丘丂东三与丘丈(DroppedItemData item) { }

		internal GameEventItem 丟丅丄丁万丞丆丁上(DroppedItemData i) { }

	}

	[CompilerGenerated]
	private sealed class 丂丁丘一下丙丁丒丗
	{
		public bool closed; //Field offset: 0x10

		public 丂丁丘一下丙丁丒丗() { }

		internal void 与丅三业丛丄业丅丘() { }

	}

	[CompilerGenerated]
	private sealed class 七丞业东与丆世丗三
	{
		public int chestId; //Field offset: 0x10

		public 七丞业东与丆世丗三() { }

		internal bool 上三丕丆世七业丞丑(丑一丞丏丁万丁一丟 c) { }

	}

	[CompilerGenerated]
	private sealed class 丆世丟丆丌丐万丕丑
	{
		public List<DroppedItemData> readyForDropItems; //Field offset: 0x10
		public Nullable<GameEventType> type; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20

		public 丆世丟丆丌丐万丕丑() { }

		internal void 丈专丙且丟丌丆专丄() { }

	}

	[CompilerGenerated]
	private sealed class 万丑丁丒丛丆下不丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		private float <timeLeft>5__2; //Field offset: 0x28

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
		public 万丑丁丒丛丆下不丘(int <>1__state) { }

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
	private sealed class 丑三丁丘丟丒丝丒丂
	{
		public Action endlessScrollEndAction; //Field offset: 0x10
		public 丘东丏不丟七丌一一 analyticsPrice; //Field offset: 0x18
		public 万丙丁丈三丟丟不一 pityBefore; //Field offset: 0x20
		public int superBefore; //Field offset: 0x28
		public 丛丄下丟丄丛丗丙丘 CS$<>8__locals1; //Field offset: 0x30

		public 丑三丁丘丟丒丝丒丂() { }

		internal void 丌七世丆丌丛七丞三(丑丗丘专丏丕世丛丝 result) { }

	}

	[CompilerGenerated]
	private sealed class 丗七丆丗七下丆七业
	{
		public int chestId; //Field offset: 0x10

		public 丗七丆丗七下丆七业() { }

		internal bool 丝丅丗丂上丛与三丒(丑一丞丏丁万丁一丟 c) { }

	}

	[CompilerGenerated]
	private sealed class 丘一丂丂七丅丏丒丐 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		public LotteryPityViewBase pityView; //Field offset: 0x28
		public 丌丁丞世一丛东业丏 show; //Field offset: 0x30
		public Action onFinish; //Field offset: 0x38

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
		public 丘一丂丂七丅丏丒丐(int <>1__state) { }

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
	private sealed class 丛丄下丟丄丛丗丙丘
	{
		public GameEventGui <>4__this; //Field offset: 0x10
		public 丘东丏不丟七丌一一 spinPrice; //Field offset: 0x18
		public 业丕丆三丁丏丒且丒 gameEvent; //Field offset: 0x20
		public int spinsCount; //Field offset: 0x28
		public bool isFreeSpin; //Field offset: 0x2C
		public 丑一丞丏丁万丁一丟 selectedChest; //Field offset: 0x30
		public Nullable<GameEventType> type; //Field offset: 0x38

		public 丛丄下丟丄丛丗丙丘() { }

		internal void 丕与东东丁丒丌不下() { }

		internal void 丘丙丛东丆丅七下丟() { }

	}

	[CompilerGenerated]
	private sealed class 东丐丏七丝丟世丏不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventGui <>4__this; //Field offset: 0x20
		private DroppedItemData <reward>5__2; //Field offset: 0x28
		private GameEventItem <eventItem>5__3; //Field offset: 0x30
		private List<GameEventItemData> <dropDatas>5__4; //Field offset: 0x38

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
		public 东丐丏七丝丟世丏不(int <>1__state) { }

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
	private sealed class 丟且且业丑上丛丂东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<不丌丐丁世万丑丕丈> pending; //Field offset: 0x20
		public GameEventGui <>4__this; //Field offset: 0x28
		private 丂丁丘一下丙丁丒丗 <>8__1; //Field offset: 0x30
		public LotteryPityViewBase pityView; //Field offset: 0x38
		private Enumerator<不丌丐丁世万丑丕丈> <>7__wrap1; //Field offset: 0x40
		private 不丌丐丁世万丑丕丈 <guarantee>5__3; //Field offset: 0x58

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
		public 丟且且业丑上丛丂东(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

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
	private Action 与七下丁丒东丈丝丄; //Field offset: 0xF8
	[CompilerGenerated]
	private Action 丅世三丄不丁丛东不; //Field offset: 0x100
	private PetRenameWindov 丄万丌丑丁丆丄丄与; //Field offset: 0x108
	private LotteryPityViewBase 丑丒下丝丅丛丗丈三; //Field offset: 0x110
	private 丌丁丞世一丛东业丏 专业七丁丛丝丈上东; //Field offset: 0x118
	private bool 丞丄世丘万丛丕七丐; //Field offset: 0x120
	private readonly List<DroppedItemData> 丗丛丗丞丕丈丅丄丘; //Field offset: 0x128
	private Coroutine 不丈丞七东丛业丟丐; //Field offset: 0x130
	private bool 丕丑世东不丝不一丝; //Field offset: 0x138
	private Coroutine 丌专丑上三丅丗丌丈; //Field offset: 0x140
	private bool 丒丅丟丗丐丅丘丘丙; //Field offset: 0x148

	public event Action 丅世三丄不丁丛东不
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action 与七下丁丒东丈丝丄
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private static string 丒丌丗丛丕丒丙与丛
	{
		private get { } //Length: 83
	}

	internal bool 专与丗与下丄不不与
	{
		internal get { } //Length: 32
	}

	internal bool 且且东丟一七不下丄
	{
		internal get { } //Length: 647
	}

	private LotteryPityViewBase 丙专与东一专丆丛丗
	{
		private get { } //Length: 408
	}

	private static string 业丙丘丙与丗丁丛专
	{
		private get { } //Length: 83
	}

	private static string 东丟上丆丕业世丞不
	{
		private get { } //Length: 83
	}

	internal bool 丞业专一丆丗丌丟丈
	{
		internal get { } //Length: 114
	}

	public GameEventGui() { }

	[CompilerGenerated]
	public void add_OnTouchBlockerDisabled(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OnTouchBlockerEnabled(Action 丒丂丐丘丂三丅丐丕) { }

	protected virtual void Awake() { }

	internal virtual void BackRequest() { }

	public void HandleCoinsShop() { }

	public void Hide() { }

	public virtual void HideWindow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerDisabled(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OnTouchBlockerEnabled(Action 丒丂丐丘丂三丅丐丕) { }

	public virtual void SetContext(业丕丆三丁丏丒且丒 丅且下丛一丏世丗不) { }

	public virtual void ShowBuyCurrencyGui(string 丘万丗丙丆丟丒丂万) { }

	public void ShowChildEventInfo() { }

	public void ShowCurrentEventInfo(int 万上业丂丘下业丝专) { }

	public void ShowCurrentEventInfo() { }

	public void ShowInfo() { }

	public void ShowRewardsHistory() { }

	public virtual void ShowWindow(业丕丆三丁丏丒且丒 丅且下丛一丏世丗不 = null) { }

	public void Spin() { }

	public virtual void Spin(int 一七丟且丈七世丟丈) { }

	protected virtual void Start() { }

	public void U_GoToEventHub() { }

	protected virtual void Update() { }

	private static 丌丁丞世一丛东业丏 一专丑下世丑东丌丐(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, int 一七丟且丈七世丟丈, bool 丏七七与专三丕丞业, List<DroppedItemData> 上丗丕丕丈丛丂丏丘) { }

	private void 丂丘一东专七丆丝丑() { }

	private void 七下丆丐丂专丕下专(bool 三且丘丆七东一丞一) { }

	[IteratorStateMachine(typeof(东丐丏七丝丟世丏不))]
	private IEnumerator 七下丘七三丞世丄东() { }

	internal static void 七丐丗与三丟与三丅(GameEventExtendedEventInfoView 丞丟丐丝丕丞丟丛丛) { }

	[IteratorStateMachine(typeof(丘一丂丂七丅丏丒丐))]
	private IEnumerator 丄丌上万三丕丁丅丅(LotteryPityViewBase 东丅世丁丕万丗七丛, 丌丁丞世一丛东业丏 丟丕丝丏丏丞一世七, Action 七与丅万丂丝丒丟丟) { }

	private void 丆丗丑丐丝丗丗与丞() { }

	private void 丈万不三丗且七丘下() { }

	[IteratorStateMachine(typeof(万丑丁丒丛丆下不丘))]
	private IEnumerator 丈上七丕丑业丙丞丁() { }

	private void 三丗专丆丟丐上丝丌() { }

	[IteratorStateMachine(typeof(丟且且业丑上丛丂东))]
	private IEnumerator 三世东丂丟与丁三丏(LotteryPityViewBase 东丅世丁丕万丗七丛, List<不丌丐丁世万丑丕丈> 丙世丏丌丂丏丄丑七) { }

	private LotteryPityViewBase 上丁丁丌上丄世下一() { }

	private void 上丞丁不七一丈丗丏() { }

	private void 下七丙东丗丗且与丐(DroppedItemData 不丌丝东业丐不丞丅) { }

	private void 下业丝丙一丅丕万丘() { }

	internal void 丌上不丛万一丞丕与(bool 丟丁丈世丒丌上世丄) { }

	private void 不丗丆丟丅上七一丅() { }

	internal void 与丏丏丘丌七丘上丌(bool 不上一丈丘东丘一一 = true, bool 丏丕丗丌丒丌丕丕丞 = false) { }

	private void 丏丐不一世丛丛丑丆(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万) { }

	private void 丐且一与丄且丅丒丛() { }

	private void 丑丄丑丟丞丟丝七下(bool 七丟丄一三丆与丏不) { }

	private void 丑专丄丆丏丙丄世与(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万) { }

	internal void 丑丗下三丗业专七丕(int 万上业丂丘下业丝专) { }

	internal bool 丗且丆丐与丑万丏丙() { }

	private static string 丗业丑业丞东丘丐丘() { }

	internal void 丙七一丅与三万万与(bool 丟丁丈世丒丌上世丄) { }

	private void 业丂七丑世世东东世() { }

	private static string 业丂丘丞丌丙丌丂丅() { }

	internal virtual void 业上上世专丄丄东丂(object 上世丕业下与丝万七) { }

	private static string 业丗丁丂丛丄专丐丟() { }

	internal bool 丛丆与一一丕一丆丑() { }

	internal bool 丛丐一丕丄丄一下万() { }

	private bool 丛世丗丒丙业丙丙丌() { }

	private void 东丝丞丛丂业丆丒不() { }

	private void 丝丈七业丞且与丘丝() { }

}

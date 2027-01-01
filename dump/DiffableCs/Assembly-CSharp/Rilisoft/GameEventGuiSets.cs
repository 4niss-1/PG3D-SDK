namespace Rilisoft;

internal sealed class GameEventGuiSets : AbstractGameEventGui
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__30_3; //Field offset: 0x8
		public static Action <>9__30_1; //Field offset: 0x10
		public static Action<GameEventSetsViewBase> <>9__36_0; //Field offset: 0x18
		public static Func<丁不一丒丂丗丆东丂, bool> <>9__40_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void 一三丆丁下世且丄丙() { }

		internal void 下丒丕丒丝丂丗丈丅() { }

		internal bool 丏三专丟丏丐不丂丒(丁不一丒丂丗丆东丂 e) { }

		internal void 东丅丑且七丙丁丙一(GameEventSetsViewBase view) { }

	}

	[CompilerGenerated]
	private sealed class 丈丗东专丟不丐一丝
	{
		public GameEventType eventType; //Field offset: 0x10

		public 丈丗东专丟不丐一丝() { }

		internal bool 专上万丂丝业专丈丐(丁不一丒丂丗丆东丂 e) { }

	}

	[CompilerGenerated]
	private sealed class 三丄上丄丈世丟丟丝
	{
		public string itemId; //Field offset: 0x10

		public 三丄上丄丈世丟丟丝() { }

		internal bool 丅业丒丑世丕世丟不(七业丄上世丞丁世丙 st) { }

	}

	[CompilerGenerated]
	private sealed class 三丘丞丁丅业丁与丂
	{
		public GameEventGuiSets <>4__this; //Field offset: 0x10
		public int spinsCount; //Field offset: 0x18
		public 丕万丑丗丏丟万东丟 openPrice; //Field offset: 0x20
		public Nullable<GameEventType> type; //Field offset: 0x28
		public int paidCurrencyValue; //Field offset: 0x30

		public 三丘丞丁丅业丁与丂() { }

		internal void 丌七丐业丂丛三丈下() { }

	}

	[CompilerGenerated]
	private sealed class 下专丝丞丝丗万丑七
	{
		public 丑七丙不丈丑丈丂丑 selectedChest; //Field offset: 0x10
		public 三丘丞丁丅业丁与丂 CS$<>8__locals1; //Field offset: 0x18

		public 下专丝丞丝丗万丑七() { }

		internal void 丟丝丙丞丘业专丂丞(丞丆丞三丕七丁丁与 result) { }

	}

	[CompilerGenerated]
	private sealed class 丑丑丟丌丈且丕业一
	{
		public GameEventItem item; //Field offset: 0x10
		public GameEventGuiSets <>4__this; //Field offset: 0x18
		public Nullable<GameEventType> type; //Field offset: 0x20
		public int openPrice; //Field offset: 0x28

		public 丑丑丟丌丈且丕业一() { }

		internal bool 三业丁丘三丄丄丆且(丑七丙不丈丑丈丂丑 c) { }

		internal bool 丐丛丏一丏丝丟丈丕(GameEventItemContainer c) { }

		internal void 丒丑丘丐丝不东丂万() { }

	}

	[CompilerGenerated]
	private sealed class 丕三丞丛丘丑世丒下
	{
		public int chestId; //Field offset: 0x10

		public 丕三丞丛丘丑世丒下() { }

		internal bool 丐丆丂丞七丏丙一上(丑七丙不丈丑丈丂丑 c) { }

	}

	[CompilerGenerated]
	private sealed class 丙丄丗丈丕上丂丏丛
	{
		public string viewType; //Field offset: 0x10

		public 丙丄丗丈丕上丂丏丛() { }

		internal bool 丞丟丈丑丟专万世不(GameEventSetsViewBase v) { }

	}

	[CompilerGenerated]
	private sealed class 丛专丙丞丕丘丕世丄
	{
		public 不三万三一丑丁丏丆 accumulatedChest; //Field offset: 0x10
		public List<DroppedItemData> forDropItems; //Field offset: 0x18
		public 下专丝丞丝丗万丑七 CS$<>8__locals2; //Field offset: 0x20

		public 丛专丙丞丕丘丕世丄() { }

		internal void 万丒一丙丅丕丂东丄() { }

	}

	[CompilerGenerated]
	private sealed class 东三丏与万专上丑七
	{
		public string itemId; //Field offset: 0x10

		public 东三丏与万专上丑七() { }

		internal bool 丅业丒丑世丕世丟不(七业丄上世丞丁世丙 st) { }

	}

	[CompilerGenerated]
	private sealed class 东东上丟丗丁丙丟丐
	{
		public 不三万三一丑丁丏丆 accumulatedChest; //Field offset: 0x10
		public List<DroppedItemData> forDropItems; //Field offset: 0x18
		public 丑丑丟丌丈且丕业一 CS$<>8__locals1; //Field offset: 0x20

		public 东东上丟丗丁丙丟丐() { }

		internal void 万丄丅丑万丗一丗东() { }

		internal void 丐丟丐七丒且业丘丛() { }

	}

	[CompilerGenerated]
	private static bool <与不丐丗丏丈东丂丏>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private GameEventSetsViewBase _mainView; //Field offset: 0x90
	[SerializeField]
	private Transform _buyDetailsPlacePoint; //Field offset: 0x98
	[SerializeField]
	private Transform _viewsContainer; //Field offset: 0xA0
	[SerializeField]
	private GameObject _buttonGoToEventHub; //Field offset: 0xA8
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private List<GameEventSetsViewBase> _contentViews; //Field offset: 0xB0
	[CompilerGenerated]
	private GameEventSetsViewBase <一丈东丛丟丈丌一世>k__BackingField; //Field offset: 0xB8
	private Color 丑丛下丂丄丐专丅丟; //Field offset: 0xC0

	public GameEventSetsViewBase 丌万专七丛丛丈与丐
	{
		 get { } //Length: 8
	}

	internal static bool 东丛丞且丙丂丆丆下
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 59
	}

	public List<GameEventSetsViewBase> 丝业丘七丐下丄万丞
	{
		 get { } //Length: 8
	}

	private GameEventSetsViewBase 丟丒丌与丈丝且与丟
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public GameEventGuiSets() { }

	internal override void BackRequest() { }

	public void DropNextItem() { }

	public List<GameEventSetsViewBase> get_ContentViews() { }

	public GameEventSetsViewBase get_MainView() { }

	public void HandleHidePropertiesPopupButton() { }

	public void HandlePropertiesPopupButton() { }

	public override void HideWindow() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void SetContext(丁不一丒丂丗丆东丂 丒专丐不丌丄丙丆丂 = null) { }

	public void ShowSelectedChestBindedItemInShop(bool 丞丄七丅万七与丐丅 = true) { }

	public void ShowSelectedChestContext() { }

	public override void ShowWindow(丁不一丒丂丗丆东丂 丒专丐不丌丄丙丆丂 = null) { }

	public override void Spin(int 丑丏丟丞且丐丙丒专) { }

	public void U_GoToEventHub() { }

	public void U_ShowPartsShop() { }

	public void U_ShowSelectedChestBindedItemInShop() { }

	public void U_ShowSelectedChestContext() { }

	public void U_Spin() { }

	private void 七万且丅丑业丏丁丕(万丙丁丙丐不丗三与 下上丞丐专三丁三丕) { }

	internal override void 丄世丛与下专上万丗(object 丕丟业丆与下东丞与) { }

	private void 丆不丂丑与丘丞丁丂(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	private void 丆不丂丑与丘丞丁丂(string 丘专丙丟丌下丝丈丂) { }

	[CompilerGenerated]
	private static void 万万七丛丄丂丗不一(bool 丁丗世下七丒丑丏丒) { }

	internal void 三东专丈丞丒一业丂(GameEventItem 丂一丈七丈丂且丂丑) { }

	private GameEventSetsViewBase 上丄丑丏丘丘丐一丕(string 三丗一专丑丂丙不丑) { }

	private void 专七上丄一三一丑丒() { }

	internal void 专业丝丙万三丛丌业() { }

	[CompilerGenerated]
	private void 专东丁丅丗三丏丅丈(GameEventSetsViewBase 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static bool 丕丑丏丆丑丒丝不七() { }

	private void 业丟丅专丁丗世丌丗(List<DroppedItemData> 专丂丑丅丄丑丕七丁) { }

	[CompilerGenerated]
	private GameEventSetsViewBase 丛万世与东与上世专() { }

	private void 东专丗不一丆丑万专(万丙丁丙丐不丗三与 下上丞丐专三丁三丕) { }

	internal static void 丟世丑七上专丕丞丏(GameEventType 丛专丗丐丁丅丕丑丌, 世丈丄丅丅上丗下丂 丛丌丏与万丏丞不与, CategoryNames 万下专三丟丗与丒丗, FilterMaps 丛丝万丟东丁丑丆一, bool 丄七丙丄丐东丂万丛 = true) { }

}

//Type is in global namespace

internal sealed class AccumulativeProgressCellView : BaseProgressCellView
{
	[CompilerGenerated]
	private sealed class 不丂一世专三万丟七
	{
		public bool showCounter; //Field offset: 0x10

		public 不丂一世专三万丟七() { }

		internal void 三丙丆七丟丌且丈业(UILabel label) { }

	}

	[CompilerGenerated]
	private static Action<AccumulativeProgressCellView> 丗丛丆世丏丄丑丆万; //Field offset: 0x0
	private const string 丑丞丗丌丟世万丐丞; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AccumulativeProgressCellView> 丐东丙丕丐丞东业丕; //Field offset: 0x8
	[SerializeField]
	protected List<InventoryItemView> itemViews; //Field offset: 0x88
	[SerializeField]
	private List<UILabel> cellId; //Field offset: 0x90
	[SerializeField]
	private SimpleProgressBarWithAnimation progressBar; //Field offset: 0x98
	[SerializeField]
	internal BarFillPoint barFillPoint; //Field offset: 0xA0
	[SerializeField]
	private List<InventoryItemView> needExp; //Field offset: 0xA8
	[SerializeField]
	private InventoryItemView currentExp; //Field offset: 0xB0
	[SerializeField]
	private InventoryItemView expItemView; //Field offset: 0xB8
	[SerializeField]
	private List<UILabel> currentAndMaxExpOfCell; //Field offset: 0xC0
	[SerializeField]
	private bool clampCurrentExpByMax; //Field offset: 0xC8
	[SerializeField]
	private UILabel rarity; //Field offset: 0xD0
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xD8
	[SerializeField]
	private int barSizeNormal; //Field offset: 0xE0
	[SerializeField]
	private int barSizeShort; //Field offset: 0xE4
	[SerializeField]
	private int barSizeZero; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> enableIfCanGiveReward; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> enableIfRewarded; //Field offset: 0xF8
	[SerializeField]
	private List<GameObject> enableIfLockedOnlyByExp; //Field offset: 0x100
	[SerializeField]
	private List<GameObject> enableIfLockedOnlyByPremium; //Field offset: 0x108
	[SerializeField]
	private List<GameObject> enableIfLockedByPremiumAndExp; //Field offset: 0x110
	[SerializeField]
	private List<GameObject> enableIfLockedByProgress; //Field offset: 0x118
	[SerializeField]
	private List<GameObject> enableIfDefault; //Field offset: 0x120
	[SerializeField]
	private List<GameObject> enableIfCool; //Field offset: 0x128
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0x130
	[SerializeField]
	private List<GameObject> enableIfFirst; //Field offset: 0x138
	[SerializeField]
	private List<GameObject> enableIfLast; //Field offset: 0x140
	[SerializeField]
	private List<GameObject> disableIfFirst; //Field offset: 0x148
	[SerializeField]
	private List<GameObject> disableIfLast; //Field offset: 0x150
	[SerializeField]
	private List<GameObject> enableIfAllCollected; //Field offset: 0x158
	[SerializeField]
	private List<GameObject> disableIfAllCollected; //Field offset: 0x160
	[SerializeField]
	private List<GameObject> enableIfCompleted; //Field offset: 0x168
	[SerializeField]
	private List<GameObject> disableIfCompleted; //Field offset: 0x170
	[SerializeField]
	private List<UILabel> expAmount; //Field offset: 0x178
	[SerializeField]
	private UILabel premiumExpAmount; //Field offset: 0x180
	[SerializeField]
	private SimpleBunner getBanner; //Field offset: 0x188
	[SerializeField]
	private SimpleBunner getBannerPremium; //Field offset: 0x190
	[SerializeField]
	private List<UILabel> tailNumberLabels; //Field offset: 0x198
	[SerializeField]
	private List<GameObject> enableIfTailRepeat; //Field offset: 0x1A0
	private UILabel[] 丒丏七丂且丂丄丌丟; //Field offset: 0x1A8
	private string 万丄丂丂万一且丛丒; //Field offset: 0x1B0
	internal float 丙丅业不丞丗且丝不; //Field offset: 0x1B8
	private int 丒丒万丘专东丂业丑; //Field offset: 0x1BC
	private int 丄丂丗一东丐丆一三; //Field offset: 0x1C0
	private 七丗丛丁丗与三不万 上丌丒不下丛世与丄; //Field offset: 0x1C8
	private int 丘业丒与丛丙丂下丐; //Field offset: 0x208
	private AccumulativeProgressView 丁丌丞一丗丞丁东不; //Field offset: 0x210
	private 三七丕丏丛丄丄丒丕 丄上丗万不丈丘丂且; //Field offset: 0x218

	internal static event Action<AccumulativeProgressCellView> 丐东丙丕丐丞东业丕
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<AccumulativeProgressCellView> 丗丛丆世丏丄丑丆万
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal 三七丕丏丛丄丄丒丕 丈丟丘丞上丘丂丘世
	{
		internal get { } //Length: 8
	}

	internal AccumulativeProgressView 下丞三专万上丟世丝
	{
		internal get { } //Length: 8
	}

	private bool 与丂丞丘且丅东丝丁
	{
		private get { } //Length: 82
	}

	private bool 东万丝丄七上丏丅东
	{
		private get { } //Length: 213
	}

	private bool 丞且丘丒丐丙丗丄下
	{
		private get { } //Length: 131
	}

	public AccumulativeProgressCellView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_ButtonPressed() { }

	public virtual void U_Collect() { }

	public void U_ShowItemInfo() { }

	private void Update() { }

	internal AccumulativeProgressView 一丒东丁七丒丑丕丞() { }

	[CompilerGenerated]
	internal static void 一丟专丏丝丑下丂万(Action<AccumulativeProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	private bool 丁丙丛上丕东一丅一() { }

	internal bool 丂不丂七丐丐丝丞不() { }

	[CompilerGenerated]
	internal static void 丂专丕世丏且丘丄丗(Action<AccumulativeProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	private void 七七丞一丆丞丐不丐(万丒万丁丙七丅上丐 世上丑丅丛七丏七丂, 三丈丝不丅三丁丏一 上丘东丕丒丟丄上丁) { }

	[CompilerGenerated]
	internal static void 丆丘丌丞上丑不三丅(Action<AccumulativeProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	internal bool 万丄丂丅丗专与丅丄() { }

	private void 万不丟丏丙上丈三一() { }

	private bool 丈与丄丑且不丒丆丑() { }

	private int 三丏专一七且上丘丗() { }

	private bool 三丞丁业丈丒丙万业() { }

	internal 三七丕丏丛丄丄丒丕 上三丂丒丏丝世丁丕() { }

	internal int 丐三七不丅上万万不() { }

	[CompilerGenerated]
	internal static void 丑丈下丌丙丙丌丂七(Action<AccumulativeProgressCellView> 丒丂丐丘丂三丅丐丕) { }

	private void 丒丂世丟三万丝丂东() { }

	internal virtual void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	private void 专万不丞丝丌三丒专(InventoryItemView 且三业与丅一丐丒丝) { }

	private bool 专丐不丕三丟丟丙七() { }

	internal void 丗下丝丞丛世丂丟丂(int 七丏丞下且上丄七丏, int 丅丁七丞世一丘丟丈, bool 与世丛丝丕丅丄七丑) { }

	private bool 丕不东世丒丘世丕丏() { }

	internal virtual void 丘丅业丅不丑丟丗丟(万丒万丁丙七丅上丐 世上丑丅丛七丏七丂, BaseProgressView 七丒丗丆丞一丑丆丆) { }

	private bool 丘与一丙上三丏丑丏() { }

	private bool 丟业丛且丄七万专丑() { }

}

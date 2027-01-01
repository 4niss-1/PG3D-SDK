//Type is in global namespace

internal sealed class AccumulativeProgressCellView : BaseProgressCellView
{
	[CompilerGenerated]
	private sealed class 丁下东上三上专丟丗
	{
		public bool showCounter; //Field offset: 0x10

		public 丁下东上三上专丟丗() { }

		internal void 三丙丗与丄丞丐丒下(UILabel label) { }

	}

	[CompilerGenerated]
	private static Action<AccumulativeProgressCellView> 丏丏丌丄七东丒与丕; //Field offset: 0x0
	private const string 丏丏丞且丝丁七丅丐; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AccumulativeProgressCellView> 丐丅且丏不丙丐一世; //Field offset: 0x8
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
	[SerializeField]
	private List<GameObject> showIfTailOpen; //Field offset: 0x1A8
	[SerializeField]
	private WidgetLayout tailCounterLayout; //Field offset: 0x1B0
	private UILabel[] 丟业且一丐东与七丙; //Field offset: 0x1B8
	private string 一业丘丌且丁丆丏丞; //Field offset: 0x1C0
	private string 丛丂下不下一七七丐; //Field offset: 0x1C8
	internal float 丝丞上丒丅丏丕上丕; //Field offset: 0x1D0
	private int 丕丒丘丑丁丐丗上丗; //Field offset: 0x1D4
	private int 丒丑丂丁专丟且丙丌; //Field offset: 0x1D8
	private 丅万丟丂丆丙且一丂 丟丈丄且万丙丛下东; //Field offset: 0x1E0
	private int 与世丁东世丝丈丛三; //Field offset: 0x220
	private AccumulativeProgressView 且世丌丐万丂业丛七; //Field offset: 0x228
	private 丂业与丞丒丁丝丕丘 业丐丘丒业且丌七上; //Field offset: 0x230

	internal static event Action<AccumulativeProgressCellView> 丏丏丌丄七东丒与丕
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	internal static event Action<AccumulativeProgressCellView> 丐丅且丏不丙丐一世
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	private bool 丂七丘丞丝丝丙丆丘
	{
		 get { } //Length: 213
	}

	internal 丂业与丞丒丁丝丕丘 三万丂丏业丑业丐与
	{
		 get { } //Length: 8
	}

	private bool 丒丄丛一丞丄丂万东
	{
		 get { } //Length: 82
	}

	private bool 丕丒丟丘上丄七丄下
	{
		 get { } //Length: 131
	}

	internal AccumulativeProgressView 丟丄且不业丘且三丆
	{
		 get { } //Length: 8
	}

	public AccumulativeProgressCellView() { }

	private void Awake() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_ButtonPressed() { }

	public override void U_Collect() { }

	public void U_ShowItemInfo() { }

	private void Update() { }

	[CompilerGenerated]
	private void 一丐丁上不下下丒丗(InventoryItemView 丈丘专丁丒万丄丒丝) { }

	private bool 一丑世丌丗三一丛下() { }

	private bool 一丞万丕丒东一丂丟() { }

	[CompilerGenerated]
	internal static void 丂七丄丞丕七丙业丆(Action<AccumulativeProgressCellView> 丁丗世下七丒丑丏丒) { }

	private void 七丞且不丐一上一万(丘丟丏业丝丁且丂万 世丘丂且丄丗一七世, 丟专丏丞丙丙东丒三 与东丆丄不七丈丙丝) { }

	internal override void 丅丞与业世七丂万丂(丘丟丏业丝丁且丂万 世丘丂且丄丗一七世, BaseProgressView 不七业世丞且丆丅丝) { }

	internal override void 丆一专丝丒丗丄世一() { }

	private bool 万丞下世世丄丕且丈() { }

	private bool 三万丐丟下丝三上与() { }

	internal void 上上丆丏三且丏且丄() { }

	internal int 上业丈不与丆丐丐丘() { }

	internal bool 上东丛丒丕丄丕丁丝() { }

	internal bool 丌七丝丞丗下丑下丘() { }

	internal 丂业与丞丒丁丝丕丘 丌丑三且丙上丙丒丟() { }

	internal AccumulativeProgressView 与一东丕七丈万上东() { }

	[CompilerGenerated]
	internal static void 与不丆丏东丁与三丂(Action<AccumulativeProgressCellView> 丁丗世下七丒丑丏丒) { }

	private int 丏丟丄丄且且丂丛世() { }

	private bool 丐世世丈丁业丈丈丒() { }

	private void 丒丛丄丙万丁丕丗丌() { }

	private bool 专丐一与丌丌丂丗专() { }

	private bool 世专一丌丒丑东七丁() { }

	[CompilerGenerated]
	internal static void 世丕丗丁三丏丆丗丆(Action<AccumulativeProgressCellView> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丙丙丌不丞丗丆丌丒(Action<AccumulativeProgressCellView> 丁丗世下七丒丑丏丒) { }

	internal void 东丛丞丗丌丒丆丌丑(int 丆且丐丙丙丒上丄丁, int 专三丗世上丂丕业一, bool 丛丛丌东专丒不且丅) { }

	private List<UILabel> 丝丟三丑丐丈七丆丗() { }

	private void 丞丛丄丁一下丄七丝() { }

}

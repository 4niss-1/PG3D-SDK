//Type is in global namespace

internal sealed class ProgressRoadPointView : EndlessScrollCellDynamic
{
	[CompilerGenerated]
	private static Action<ProgressRoadPointView> 丆且丞上丞七七丙丁; //Field offset: 0x0
	[SerializeField]
	internal GameObject holder; //Field offset: 0x48
	[SerializeField]
	private GameObject mainUI_Holder; //Field offset: 0x50
	[SerializeField]
	private GameObject brogressBarUI_Holder; //Field offset: 0x58
	[SerializeField]
	private int normalWidth; //Field offset: 0x60
	[SerializeField]
	private int noBarAdditionalWidth; //Field offset: 0x64
	[SerializeField]
	private int normalEdgePos; //Field offset: 0x68
	[SerializeField]
	private int veteranEdgePos; //Field offset: 0x6C
	[SerializeField]
	private ProgressRoadPointLevelView levelView; //Field offset: 0x70
	[SerializeField]
	private GameObject newLevelView; //Field offset: 0x78
	[SerializeField]
	private ProgressRoadPointNewContentView contentView; //Field offset: 0x80
	[SerializeField]
	private ProgressRoadPointNewItemsView itemsView; //Field offset: 0x88
	[SerializeField]
	private ProgressRoadPointRewardsView rewardsView; //Field offset: 0x90
	[SerializeField]
	private GameObject veteranChestPoint; //Field offset: 0x98
	[SerializeField]
	private InventoryItemView veteranLootBoxView; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> enableIfContainNewItems; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> enableIfContainRewards; //Field offset: 0xB0
	[SerializeField]
	private WidgetLayout contentViewsLayout; //Field offset: 0xB8
	[SerializeField]
	private ProgressRoadView roadView; //Field offset: 0xC0
	[SerializeField]
	private UILabel summXpLabel; //Field offset: 0xC8
	[SerializeField]
	private SimpleProgressBarWithAnimation brogressBar; //Field offset: 0xD0
	[SerializeField]
	private BarFillPoint barFillPoint; //Field offset: 0xD8
	[SerializeField]
	private UILabel addedProgressLabel; //Field offset: 0xE0
	[SerializeField]
	private SimpleTweenePlayer chekmarkAnimation; //Field offset: 0xE8
	[SerializeField]
	private SimpleTweenePlayer reachedAnimation; //Field offset: 0xF0
	[SerializeField]
	internal Transform edgePoint; //Field offset: 0xF8
	[SerializeField]
	internal Transform centerPoint; //Field offset: 0x100
	[SerializeField]
	private PGPlaySound reachedSound; //Field offset: 0x108
	[SerializeField]
	private PGPlaySound reachedLevelSound; //Field offset: 0x110
	public Transform progressBarPointer; //Field offset: 0x118
	public List<GameObject> enableOnAnimation; //Field offset: 0x120
	private bool 丕丈丄丆丗丆丐不万; //Field offset: 0x128
	private 丅丑丞与丁下丑丝丞 丝丗丙丄三丒丈万三; //Field offset: 0x130

	internal static event Action<ProgressRoadPointView> 丆且丞上丞七七丙丁
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	public int 丂丈一上丘七丑丕丕
	{
		 get { } //Length: 166
	}

	public 丅丑丞与丁下丑丝丞 丄丏上且上与丛丛上
	{
		 get { } //Length: 8
	}

	public bool 丈丝不丟丈丆丘三丝
	{
		 get { } //Length: 8
	}

	public ProgressRoadPointView() { }

	public void AnimateProgressTo(int 一业丝丐丗专丕专世, float 三丏丕丆丆丏专万丕) { }

	public int get_AnimatedProgress() { }

	public bool get_BarAnimationInProgress() { }

	public 丅丑丞与丁下丑丝丞 get_PointData() { }

	public float GetDistanceToEndge() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnReachPoint() { }

	public virtual void OnSelectStateUpdate() { }

	public void PlayReachedAnimation() { }

	public void U_ShowPointInfo() { }

	public void U_ShowVeteranHintPanel() { }

	private void 下七一七万丛丄下万() { }

	internal void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	internal static void 世一万丈丝万丙丈三(Action<ProgressRoadPointView> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 世丏丘丁丒七丝丟专(Action<ProgressRoadPointView> 丒丂丐丘丂三丅丐丕) { }

	internal void 丘丅业丅不丑丟丗丟(丅丑丞与丁下丑丝丞 上丅丞世丁丒丕丆丒) { }

}

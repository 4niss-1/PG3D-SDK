//Type is in global namespace

internal sealed class GMHTournamentTrophyRoadPointView : EndlessScrollCellDynamic
{
	[CompilerGenerated]
	private static Action<GMHTournamentTrophyRoadPointView> 丆且丞上丞七七丙丁; //Field offset: 0x0
	[SerializeField]
	internal GameObject holder; //Field offset: 0x48
	[SerializeField]
	private GameObject brogressBarUI_Holder; //Field offset: 0x50
	[SerializeField]
	private Transform itemViewerParent; //Field offset: 0x58
	[SerializeField]
	private int minWidth; //Field offset: 0x60
	[SerializeField]
	private int noBarWidth; //Field offset: 0x64
	[SerializeField]
	private float onePointWidth; //Field offset: 0x68
	[SerializeField]
	private int noBarEdgePos; //Field offset: 0x6C
	[SerializeField]
	private int normalEdgePos; //Field offset: 0x70
	[SerializeField]
	private GMHTournamentTrophyRoadView roadView; //Field offset: 0x78
	[SerializeField]
	private SimpleProgressBarWithAnimation progressBar; //Field offset: 0x80
	[SerializeField]
	private BarFillPoint barFillPoint; //Field offset: 0x88
	[SerializeField]
	private UILabel addedProgressLabel; //Field offset: 0x90
	[SerializeField]
	private List<UILabel> progressLabels; //Field offset: 0x98
	[SerializeField]
	private List<ItemListUI> reawrdLists; //Field offset: 0xA0
	[SerializeField]
	private List<GameObject> enableIfRewarded; //Field offset: 0xA8
	[SerializeField]
	private List<UILabel> levelLabels; //Field offset: 0xB0
	[SerializeField]
	private List<UISprite> levelSprites; //Field offset: 0xB8
	[SerializeField]
	private List<SimpleTweenePlayer> chekmarkAnimations; //Field offset: 0xC0
	[SerializeField]
	private List<SimpleTweenePlayer> reachedAnimations; //Field offset: 0xC8
	[SerializeField]
	private GameObject leagueReachedAnimation; //Field offset: 0xD0
	[SerializeField]
	private float leagueReachedAnimationTime; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> type_NoCell; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> type_BigCell; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> type_SmallCell; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> enableIfLastCell; //Field offset: 0xF8
	[SerializeField]
	private List<GameObject> disableIfLastCell; //Field offset: 0x100
	[SerializeField]
	private GMHTournamentTrophyRoadBonusRewardView bonusRewardView; //Field offset: 0x108
	[SerializeField]
	internal Transform edgePoint; //Field offset: 0x110
	[SerializeField]
	internal Transform centerPoint; //Field offset: 0x118
	[SerializeField]
	private PGPlaySound reachedSound; //Field offset: 0x120
	private 丅业丐丘业专丒丞丝 丂丟万丘丛丅丛上业; //Field offset: 0x128
	public Transform progressBarPointer; //Field offset: 0x130
	public List<GameObject> enableOnAnimation; //Field offset: 0x138
	private bool 丕丈丄丆丗丆丐不万; //Field offset: 0x140
	private 丘丌丞丗丒丞丕丄丄 丝丗丙丄三丒丈万三; //Field offset: 0x148

	internal static event Action<GMHTournamentTrophyRoadPointView> 丆且丞上丞七七丙丁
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

	public 丘丌丞丗丒丞丕丄丄 丄丏上且上与丛丛上
	{
		 get { } //Length: 8
	}

	public bool 丈丝不丟丈丆丘三丝
	{
		 get { } //Length: 8
	}

	public GMHTournamentTrophyRoadPointView() { }

	public void AnimateProgressTo(int 一业丝丐丗专丕专世, float 三丏丕丆丆丏专万丕) { }

	public int get_AnimatedProgress() { }

	public bool get_BarAnimationInProgress() { }

	public 丘丌丞丗丒丞丕丄丄 get_PointData() { }

	public float GetDistanceToEndge() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnReachPoint(float 丒丂丐丘丂三丅丐丕) { }

	public virtual void OnSelectStateUpdate() { }

	public void PlayReachedAnimation() { }

	public void U_ShowPointInfo() { }

	[CompilerGenerated]
	private void 一下丏丏丈七丈丌与() { }

	private void 下七一七万丛丄下万() { }

	internal void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	internal static void 世一万丈丝万丙丈三(Action<GMHTournamentTrophyRoadPointView> 丒丂丐丘丂三丅丐丕) { }

	private void 世丆专丄丈丞不丐丁() { }

	[CompilerGenerated]
	internal static void 世丏丘丁丒七丝丟专(Action<GMHTournamentTrophyRoadPointView> 丒丂丐丘丂三丅丐丕) { }

	internal void 丘丅业丅不丑丟丗丟(丘丌丞丗丒丞丕丄丄 上丅丞世丁丒丕丆丒) { }

}

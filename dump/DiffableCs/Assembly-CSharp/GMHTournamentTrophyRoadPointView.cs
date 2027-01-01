//Type is in global namespace

internal sealed class GMHTournamentTrophyRoadPointView : EndlessScrollCellDynamic
{
	[CompilerGenerated]
	private static Action<GMHTournamentTrophyRoadPointView> 丗丞三一东丏一丄丆; //Field offset: 0x0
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
	private 丞丆丞丏丑一丒三丗 专丐丝丌丁专丝丈一; //Field offset: 0x128
	public Transform progressBarPointer; //Field offset: 0x130
	public List<GameObject> enableOnAnimation; //Field offset: 0x138
	private bool 业丅丅丑万与与七丈; //Field offset: 0x140
	private 丐丛丅三丙不丌且丌 专且丘丛与不丏丁丂; //Field offset: 0x148

	internal static event Action<GMHTournamentTrophyRoadPointView> 丗丞三一东丏一丄丆
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	public int 丒丄三且丌丂丞且三
	{
		 get { } //Length: 166
	}

	public bool 丕与丆与丟丛丗丁丐
	{
		 get { } //Length: 8
	}

	public 丐丛丅三丙不丌且丌 丘上且万不世丗三且
	{
		 get { } //Length: 8
	}

	public GMHTournamentTrophyRoadPointView() { }

	public void AnimateProgressTo(int 丛一丛丆丞且丑丏丐, float 丒东丞万丄丄一丟万) { }

	public int get_AnimatedProgress() { }

	public bool get_BarAnimationInProgress() { }

	public 丐丛丅三丙不丌且丌 get_PointData() { }

	public float GetDistanceToEndge() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnReachPoint(float 丁丗世下七丒丑丏丒) { }

	public override void OnSelectStateUpdate() { }

	public void PlayReachedAnimation() { }

	public void U_ShowPointInfo() { }

	[CompilerGenerated]
	internal static void 丄专丘丝世业丟且丗(Action<GMHTournamentTrophyRoadPointView> 丁丗世下七丒丑丏丒) { }

	internal void 丅丞与业世七丂万丂(丐丛丅三丙不丌且丌 丟业与丈丂万七且丌) { }

	internal void 丆一专丝丒丗丄世一() { }

	private void 丆丞不丈丆丅丝丐不() { }

	[CompilerGenerated]
	internal static void 丒丌丆丟丞下丙专不(Action<GMHTournamentTrophyRoadPointView> 丁丗世下七丒丑丏丒) { }

	private void 丗丐不丕丅东丈三东() { }

	[CompilerGenerated]
	private void 丙丐丆丅丝一丂上丞() { }

}

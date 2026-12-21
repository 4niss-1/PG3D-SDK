//Type is in global namespace

internal sealed class BlackMarketPromotionView : StorePromotionView
{
	internal enum 且下七世业丒丛丂丆 : int
	{
		None = 0,
		Purchased = 1,
		NotPurchased = 2,
		LockedByLevel = 3,
		LockedByRank = 4,
		LockedByLinks = 5,
		InEventLoop = 6,
	}

	[CompilerGenerated]
	private static Action<BlackMarketPromotionView> 丝丙业丙万丐丒丗丙; //Field offset: 0x0
	[CompilerGenerated]
	private 万且上三世丆丆下丐 <业东三一丝丕丗丒丝>k__BackingField; //Field offset: 0x110
	[Header("Black Market View Settings")]
	[SerializeField]
	private BlackMarketPromorionLinkView link_BottomForward; //Field offset: 0x118
	[SerializeField]
	private BlackMarketPromorionLinkView link_Forward; //Field offset: 0x120
	[SerializeField]
	private BlackMarketPromorionLinkView link_Down; //Field offset: 0x128
	[SerializeField]
	private List<UILabel> levelRequired; //Field offset: 0x130
	[SerializeField]
	private GameObject refreshGlow; //Field offset: 0x138
	[SerializeField]
	private ItemCountView countView; //Field offset: 0x140
	[Header("State_Purchased")]
	[SerializeField]
	private GameObject state_Purchased; //Field offset: 0x148
	[Header("State_NotPurchased")]
	[SerializeField]
	private GameObject state_NotPurchased; //Field offset: 0x150
	[SerializeField]
	private UILabel blackMarketPoints; //Field offset: 0x158
	[SerializeField]
	private GameObject blackMarketPointsHolder; //Field offset: 0x160
	[SerializeField]
	private GameObject inEventStore; //Field offset: 0x168
	[Header("State_LockedByLevel")]
	[SerializeField]
	private GameObject state_LockedByLevel; //Field offset: 0x170
	[SerializeField]
	private UILabel bmLevelLabel; //Field offset: 0x178
	[Header("State_LockedByRank")]
	[SerializeField]
	private GameObject state_LockedByRank; //Field offset: 0x180
	[SerializeField]
	private UISprite rankIcon; //Field offset: 0x188
	[SerializeField]
	private UILabel clanRankLabel; //Field offset: 0x190
	[Header("State_LockedByLinks")]
	[SerializeField]
	private GameObject state_LockedByLinks; //Field offset: 0x198
	[SerializeField]
	private UILabel lokedByLinksLabel; //Field offset: 0x1A0
	private 且下七世业丒丛丂丆 与业丁东与丙丂丕丆; //Field offset: 0x1A8
	private 且下七世业丒丛丂丆 七丄丄专与业丙丑丙; //Field offset: 0x1AC

	internal static event Action<BlackMarketPromotionView> 丝丙业丙万丐丒丗丙
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal 万且上三世丆丆下丐 丏七丙丕与世世丄下
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BlackMarketPromotionView() { }

	public 且下七世业丒丛丂丆 GetCurrentUiState() { }

	public virtual void Setup(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	public void StupLinksView() { }

	public void ToggleRefreshGlow(bool 丟丁丈世丒丌上世丄) { }

	public void U_ShowLockedByRank() { }

	private void 丂丑且万东丅丙丏丈(InventoryItemView 丅丆丏丄七丂丑世七) { }

	private void 丂丗丙专七丒丈丑丌() { }

	[CompilerGenerated]
	internal static void 丅丁丒世丆丆下丗丑(Action<BlackMarketPromotionView> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal 万且上三世丆丆下丐 丆丅丘与丆丏丝上丁() { }

	private void 丆三丙丅与七丐丁丒() { }

	private void 与上丈一业丂丌丅丅() { }

	internal virtual bool 丒丝专下专丐丛丛专() { }

	private void 且丆丝七丌丙丕丛丛() { }

	private void 且丏丗丏且丄一丑上() { }

	[CompilerGenerated]
	private void 丕一且丘与丁三丙七(万且上三世丆丆下丐 丒丂丐丘丂三丅丐丕) { }

	private void 世丑丗丛万丐丒丑万() { }

	[CompilerGenerated]
	internal static void 丘丗丗丕丞下专专业(Action<BlackMarketPromotionView> 丒丂丐丘丂三丅丐丕) { }

	private void 业与下下丁东与万专() { }

}

//Type is in global namespace

internal sealed class BlackMarketPromotionView : StorePromotionView
{
	public enum 丟东业业丐丁且丗与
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
	private static Action<BlackMarketPromotionView> 上世丗七业万丏丐一; //Field offset: 0x0
	[CompilerGenerated]
	private 丐丏丕丑丛不丗丄万 <丗丌丆丆不上专专业>k__BackingField; //Field offset: 0x110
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
	private 丟东业业丐丁且丗与 东丄丅世丁且丕且与; //Field offset: 0x1A8
	private 丟东业业丐丁且丗与 丘丟东丁丐丙万万丂; //Field offset: 0x1AC

	internal static event Action<BlackMarketPromotionView> 上世丗七业万丏丐一
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	internal 丐丏丕丑丛不丗丄万 专业丐丏丛万丌与丛
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public BlackMarketPromotionView() { }

	public 丟东业业丐丁且丗与 GetCurrentUiState() { }

	public override void Setup(丅丌与丙丏一丞丙专 丄上一万三与三世七) { }

	public void StupLinksView() { }

	public void ToggleRefreshGlow(bool 业专丅专丂丙丘丁丐) { }

	public void U_ShowLockedByRank() { }

	private void 丁丑下上下万丒一丘() { }

	private void 丂丏丘丐丈丘丙不丈(InventoryItemView 丛且丈丕丅上下世不) { }

	internal override bool 丆一专丝丒丗丄世一() { }

	[CompilerGenerated]
	private void 三丒与丝不不丁丑丈(丐丏丕丑丛不丗丄万 丁丗世下七丒丑丏丒) { }

	private void 与丂丏世丗丂丗丏丄() { }

	private void 丐丕东丑专丁丕业与() { }

	[CompilerGenerated]
	internal 丐丏丕丑丛不丗丄万 丑丅丟丆丗丄丝三丟() { }

	private void 丙丞丏丘上丗世丅丌() { }

	[CompilerGenerated]
	internal static void 业与且世丅东丑万万(Action<BlackMarketPromotionView> 丁丗世下七丒丑丏丒) { }

	private void 丛三三一丙万丑上上() { }

	private void 丛丝丘丅丒丐一世丛() { }

	private void 东丒丄丁丑丄三丏丁() { }

	[CompilerGenerated]
	internal static void 丞丒丗丅丐丐丝丈业(Action<BlackMarketPromotionView> 丁丗世下七丒丑丏丒) { }

}

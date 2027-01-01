namespace PGCompany;

internal sealed class ConfrontationEventUpdateBanner : BannerWindowWithBack
{
	[Header("Presentation")]
	[SerializeField]
	private GameObject _state_Presentation; //Field offset: 0x1A8
	[SerializeField]
	private TimerUI presentationTimer; //Field offset: 0x1B0
	[Header("Start")]
	[SerializeField]
	private GameObject _state_Start; //Field offset: 0x1B8
	[SerializeField]
	private TimerUI startTimer; //Field offset: 0x1C0
	[Header("About To End")]
	[SerializeField]
	private GameObject _state_AboutEnd; //Field offset: 0x1C8
	[SerializeField]
	private TimerUI aboutToEndTimer; //Field offset: 0x1D0
	[SerializeField]
	private InventoryItemView aboutToEndItemView; //Field offset: 0x1D8
	[Header("End")]
	[SerializeField]
	private GameObject _state_End; //Field offset: 0x1E0
	[SerializeField]
	private InventoryItemView endItemView; //Field offset: 0x1E8
	[Header("End")]
	[SerializeField]
	private GameObject _state_Reward; //Field offset: 0x1F0
	[SerializeField]
	private UILabel _labelLeaderboardPoints; //Field offset: 0x1F8
	[Header("End All Rewards Collected")]
	[SerializeField]
	private GameObject _state_EndAllRewardCollected; //Field offset: 0x200
	[Header("Last Chance")]
	[SerializeField]
	private GameObject _state_LastChanceGiveRewards; //Field offset: 0x208
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x210
	[SerializeField]
	private ItemListUI itemListUi; //Field offset: 0x218
	protected IDisposable 丆丂丐丈丏与丄下与; //Field offset: 0x220

	public ConfrontationEventUpdateBanner() { }

	public override void Back() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Show() { }

	public void U_GiveRewards() { }

	public void U_GoToEvent() { }

	public void U_ShowReward() { }

	private void 丅丆丁不丝丘丏丆丆() { }

	private void 丆丈丗三丁丐下业丝() { }

	private void 万丅丐丛上丁三世丙() { }

	private void 与丅上东上丏丝上丐() { }

	private void 且丐丘且丒丅丂丙世() { }

	private void 丟丐丑丌丛丄丑不万() { }

}

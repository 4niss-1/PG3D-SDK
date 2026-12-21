//Type is in global namespace

public class MapEventWindowUI : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MapEventRewardItem, Boolean> <>9__78_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丞丕上丆丛万世丞丄(MapEventRewardItem x) { }

	}

	public static bool EnableState; //Field offset: 0x0
	[Header("Parametrs")]
	[SerializeField]
	internal bool IsRatingWindow; //Field offset: 0x50
	[SerializeField]
	internal ButtonHandler ButtonHandlerExitWindow; //Field offset: 0x58
	[SerializeField]
	internal ButtonHandler ButtonHandlerExitWindowAlt; //Field offset: 0x60
	[SerializeField]
	internal UIButton UIButtonToBattle; //Field offset: 0x68
	[SerializeField]
	private UIButton UIButtonSearch; //Field offset: 0x70
	[Header("Maybe null")]
	[SerializeField]
	internal UILabel TrophiesMultiper; //Field offset: 0x78
	public UILabel[] eventNameLabel; //Field offset: 0x80
	public UILabel eventEndLabel; //Field offset: 0x88
	public UILabel eventDescriptionLabel; //Field offset: 0x90
	public UILabel[] modeNameLabel; //Field offset: 0x98
	[SerializeField]
	internal GameObject GetRewardLabel; //Field offset: 0xA0
	public UITable rewardTable; //Field offset: 0xA8
	public UIGrid modifiersGrid; //Field offset: 0xB0
	public MapEventModifItem[] modifItems; //Field offset: 0xB8
	public MapEventRewardItem[] rewardItems; //Field offset: 0xC0
	public GameObject rewardItemsHolder; //Field offset: 0xC8
	public GameObject rewardBGTriple; //Field offset: 0xD0
	public GameObject rewardBGDouble; //Field offset: 0xD8
	public UITexture eventPicture; //Field offset: 0xE0
	public UILabel[] mapNameLabels; //Field offset: 0xE8
	public GameObject specialReward; //Field offset: 0xF0
	public UILabel attemptsLeftLabel; //Field offset: 0xF8
	public UILabel specalRewardDescription; //Field offset: 0x100
	public UILabel specalRewardTimer; //Field offset: 0x108
	public UIBasicSprite specialRewardIcon; //Field offset: 0x110
	public GameObject specialRewardBoosterHolder; //Field offset: 0x118
	public UILabel specialRewardBoosterLabel; //Field offset: 0x120
	public GameObject noPenalty; //Field offset: 0x128
	public UILabel specialRewardCount; //Field offset: 0x130
	public GameObject specialRewardCountContainer; //Field offset: 0x138
	public GameObject specialRewardGem; //Field offset: 0x140
	public GameObject specialRewardTemplateEventCurrency; //Field offset: 0x148
	public UITable specialRewardTable; //Field offset: 0x150
	public UISprite specialRewardGear; //Field offset: 0x158
	public GameObject specialRewardCheckmark; //Field offset: 0x160
	public UISprite specialProgress; //Field offset: 0x168
	public ButtonHandler specialItemBtn; //Field offset: 0x170
	public GameObject rateButton; //Field offset: 0x178
	public MapEventSettingPanel settingPanel; //Field offset: 0x180
	public GameObject modifiersContainer; //Field offset: 0x188
	public MapEventWindowRate rateWindow; //Field offset: 0x190
	public ButtonHandler rateCloseBtn; //Field offset: 0x198
	public GameObject noRateIcon; //Field offset: 0x1A0
	public GameObject dislikeRateIcon; //Field offset: 0x1A8
	public GameObject likeRateIcon; //Field offset: 0x1B0
	public GameObject progressSeparator; //Field offset: 0x1B8
	public GameObject progressSeparatorContainer; //Field offset: 0x1C0
	private List<GameObject> 丛丘上丁专东丆丕七; //Field offset: 0x1C8
	private 一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞; //Field offset: 0x1D0
	private OfferItem 丝丑丝不丙丄业七东; //Field offset: 0x1D8
	private bool 丆东上丏丏不丆下且; //Field offset: 0x1E0
	private bool 丐丗丟一丑丂专丛丞; //Field offset: 0x1E1
	[SerializeField]
	private GameObject _brawlSettings; //Field offset: 0x1E8
	[SerializeField]
	private UISprite _brawlIcon; //Field offset: 0x1F0
	[SerializeField]
	private UILabel _brawlLable; //Field offset: 0x1F8
	[SerializeField]
	private GameObject iconTeamDuel; //Field offset: 0x200
	[SerializeField]
	private GameObject iconDuel; //Field offset: 0x208
	[SerializeField]
	private GameObject iconTeamFight; //Field offset: 0x210
	[SerializeField]
	private GameObject iconDeathmatch; //Field offset: 0x218
	[SerializeField]
	private GameObject iconFlagCapture; //Field offset: 0x220
	[SerializeField]
	private GameObject iconCapturePoints; //Field offset: 0x228
	private GameEventExtendedEventInfoView 丕丅丁不丛丘与与丗; //Field offset: 0x230
	[SerializeField]
	private UILabel SizeMapLabel; //Field offset: 0x238
	[SerializeField]
	private UILabel NeedReequipLabel; //Field offset: 0x240
	[SerializeField]
	private UILabel EquipmentLabel; //Field offset: 0x248
	[SerializeField]
	private GameObject TouchToCloseLabel; //Field offset: 0x250
	[SerializeField]
	private UILabel NoSpecialConditions; //Field offset: 0x258
	private List<丘专丌丈丁专东丝一> 丏丝丒上丄业一世丏; //Field offset: 0x260
	private bool 丄丛不与丙三丝丙万; //Field offset: 0x268
	private bool 丗丙丘丝丅不丌丆丝; //Field offset: 0x269
	private IDisposable 丕三一不丘丝万丈丝; //Field offset: 0x270
	private IDisposable 丑丆专丄业丘且上业; //Field offset: 0x278

	private GameEventExtendedEventInfoView 与丑丆七丏业丄丁丁
	{
		private get { } //Length: 375
	}

	public MapEventWindowUI() { }

	private void Awake() { }

	public void GoBattleBtnPressed() { }

	public void HandleRateButtonClick() { }

	public void HideModificatorsInfo() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	public void OpenModificatorsInfo() { }

	private void Update() { }

	public void UpdateEquipLabelStatus() { }

	private void 丁专丅丑丒丞丈丞丆(int 丄三东丂丘丅丅丄一, 丘专丌丈丁专东丝一 丅丐丏丛丁丛不丗且, KeyValuePair<CategoryNames, Single> 世专丞专专世专丆业) { }

	private void 七丌业丂丏丕东丆丗() { }

	private void 丆一专万世丏丟丐丕() { }

	private GameEventExtendedEventInfoView 丆不且丂丑上且丌与() { }

	private void 丆业且且三世丏丒丝() { }

	internal void 万七不且七三上丗丅() { }

	private void 丈万不三丗且七丘下() { }

	[CompilerGenerated]
	private void 丈丞专三丌下丈丟上(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 上专不专丄丑丙专丌() { }

	private void 丏丐不一世丛丛丑丆(丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万) { }

	private void 丐一丗上丝丞丕三丛(丏七丞丛下丘丏东丙 丙七丛七丞一业万丄) { }

	internal void 丐三丆丅上世丆丑丛(一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞, bool 业万丆与丒不丅丟丑) { }

	private void 丑丏丞丗世丗丑丆丟(int 丄三东丂丘丅丅丄一, 丘专丌丈丁专东丝一 丅丐丏丛丁丛不丗且) { }

	private void 丑丕专世丐丈丑丗丄() { }

	private void 丗一万丗丝业业丆万() { }

	private void 丗丞丝丄丟丒东东与() { }

	private void 丕丅三丝东丗丈丗丁(bool 且丁三不丈专丒专丏) { }

	private void 丕下不丕七下丝且不() { }

	internal void 丙丌丟与一业下七东(Nullable<丌丟丏丏丑丈丙丞专> 不丟丕丁七且丂丆丒) { }

	private void 业业专世与丘东丟丛(int 丄三东丂丘丅丅丄一, 丏七丞丛下丘丏东丙 不丌丝东业丐不丞丅) { }

	[CompilerGenerated]
	private void 东东丙世下不丞丑一(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丞丅丄丈丛下不丅丏() { }

}

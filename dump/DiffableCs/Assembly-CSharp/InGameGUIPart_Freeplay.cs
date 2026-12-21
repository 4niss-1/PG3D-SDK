//Type is in global namespace

public class InGameGUIPart_Freeplay : InGameGUIPartContainer
{
	private const string 丅业丕东东与丗丐丗; //Field offset: 0x0
	private const string 丁丄七七且且丙丙丞; //Field offset: 0x0
	private const string 丙丐丈专丈丞上丙丅; //Field offset: 0x0
	private const string 与三与丂一丁丝丁上; //Field offset: 0x0
	private const string 一专三丗一上三东丆; //Field offset: 0x0
	private const string 上丌丝丂丄不东世丘; //Field offset: 0x0
	private const string 丐万三丞下且丗丌丕; //Field offset: 0x0
	private const string 丈业下丏丅丆丟世下; //Field offset: 0x0
	private const string 万且丘丘不丂东万丛; //Field offset: 0x0
	private const string 丝丙丞丁丂丆世东丟; //Field offset: 0x0
	private const string 七丝丗一且世丒万东; //Field offset: 0x0
	private const string 丞丄丏且三丞丙丒丙; //Field offset: 0x0
	private const string 丒一丑丆丙一丁丕丁; //Field offset: 0x0
	public MiniMapController miniMap; //Field offset: 0x28
	[SerializeField]
	internal SquadNotifications SquadNotifications; //Field offset: 0x30
	public UILabel secretsCountLabel; //Field offset: 0x38
	public UILabel playerCountLabel; //Field offset: 0x40
	[Header("Награды")]
	public PlayGadgetSFX rewardsContainerSFX; //Field offset: 0x48
	public GameObject rewards; //Field offset: 0x50
	public WidgetLayout rewardsLayout; //Field offset: 0x58
	public UILabel placeReward; //Field offset: 0x60
	public UILabel goldReward; //Field offset: 0x68
	public UILabel expReward; //Field offset: 0x70
	public GameObject expRewardObject; //Field offset: 0x78
	public GameObject nonPrivateContainerObject; //Field offset: 0x80
	public UILabel keysReward; //Field offset: 0x88
	public UILabel messageReward; //Field offset: 0x90
	public UILabel doubledRewardMessage; //Field offset: 0x98
	public UILabel bestPlayerNameLabel; //Field offset: 0xA0
	public UILabel headerLabel; //Field offset: 0xA8
	public UITexture leftStarTexture; //Field offset: 0xB0
	public UITexture rightStarTexture; //Field offset: 0xB8
	public UISprite placeBaseColor; //Field offset: 0xC0
	public UISprite placeGradiColor; //Field offset: 0xC8
	[Header("Map legend")]
	[SerializeField]
	private GameObject mapLegend; //Field offset: 0xD0
	public UIGrid mapLegendLeftGrid; //Field offset: 0xD8
	public GameObject mapLegendSecrets; //Field offset: 0xE0
	[SerializeField]
	private UIGrid mapLegendRightGrid; //Field offset: 0xE8
	[SerializeField]
	private GameObject mapLegendMe; //Field offset: 0xF0
	[SerializeField]
	private GameObject mapLegendSquadMate; //Field offset: 0xF8
	[SerializeField]
	private GameObject mapLegendMyCar; //Field offset: 0x100
	[SerializeField]
	private GameObject mapLegendSquadCar; //Field offset: 0x108
	[SerializeField]
	private GameObject mapLegendPlayer; //Field offset: 0x110
	public AudioClip bestPlayerSound; //Field offset: 0x118
	public AudioClip rewardSound; //Field offset: 0x120
	public AudioClip noRewardSound; //Field offset: 0x128
	public FreePlayTasksViewWindow tasksViewWindow; //Field offset: 0x130
	public SquadUi squadUi; //Field offset: 0x138
	public GameObject taskAlertUpdate; //Field offset: 0x140
	[SerializeField]
	private GameObject vehicleTipHolder; //Field offset: 0x148
	[SerializeField]
	private UILabel vehicleTipHolderLabel; //Field offset: 0x150
	[SerializeField]
	private GameObject allSecretsHolder; //Field offset: 0x158
	[SerializeField]
	private GameObject allSecretsHolderGems; //Field offset: 0x160
	[SerializeField]
	private GameObject foundSecretHolder; //Field offset: 0x168
	[SerializeField]
	private GameObject disappearHolder; //Field offset: 0x170
	public ShoppingBanner shoppingBanner; //Field offset: 0x178
	public TransportReplaceConfirmPanel transportReplaceConfirmPanel; //Field offset: 0x180
	private bool 业丑下万七丟丒七世; //Field offset: 0x188
	private bool 下丂丈丁丁丙一丄丑; //Field offset: 0x189
	private bool 丄东丆丗东万丅一丝; //Field offset: 0x18A
	private Boolean[] 丒丙丗丟与丌丛七丙; //Field offset: 0x190
	private int 丁丄东丆业不丒丌丆; //Field offset: 0x198
	private int 丙丟丈丛丆丏丐丆专; //Field offset: 0x19C
	private int 且丟专七一专丐丟上; //Field offset: 0x1A0

	public InGameGUIPart_Freeplay() { }

	private void Awake() { }

	public bool CheckTapOnTaskPanelOrWidgets(Vector3 丌丄丐丆丑丟丟丆不) { }

	private void LateUpdate() { }

	public void ShowAllSecretsMessage(bool 丛且丗东东上丑一丆) { }

	public void ShowCurrentSecretsMessage() { }

	public void ShowMapLegend(bool 丟丕丝丏丏丞一世七) { }

	public void ShowReward(int 丅东下七世丛丞万七, int 丒丘业丆丗下专不下, int 七一丘与丑万世三丞, int 丏丕丄丕丕丐且一下, bool 丟丒三下上丏丅业专, bool 世丈丅丘万丏丘丟丏, bool 丙丞与三业丛丘丅丝) { }

	private void Start() { }

	private void Update() { }

	private void 丁丙七丁丗丏丟丌七(string 丘业丞丛丒三丏丌丟, string 丗不丘丁丝丅不七丟, string 下丄丘丂丁下丙业业) { }

	private void 七丑丝七丌业七世与() { }

	private void 丅下且丑丄丈丂业专(bool 一丆丘且丗丈丆丏丄, bool 不丐丐下三下七丄丛) { }

	private void 丕且丑丁丒丆专东与() { }

	internal void 丙丄丂丕且三丕万丝() { }

	internal void 业上丈丝丙丅丕丄一() { }

	internal void 东丘世业一七上丙东() { }

	private void 丞丆丑丞丘丗丆丟丂(int 丅东下七世丛丞万七) { }

	internal void 丞与丟丗丁丕不丛一(string 丁业丞万丌丄丘丕上) { }

}

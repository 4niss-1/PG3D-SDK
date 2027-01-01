//Type is in global namespace

public class InGameGUIPart_Freeplay : InGameGUIPartContainer
{
	private const string 七丂东丗下丈上丟丌; //Field offset: 0x0
	private const string 与丂丕丈专世丟丛丞; //Field offset: 0x0
	private const string 丟七丘三丈丞专丄丑; //Field offset: 0x0
	private const string 丆世下一专丕丝万丕; //Field offset: 0x0
	private const string 上上丐丂丁丅万且下; //Field offset: 0x0
	private const string 丂上丏丑丝不下丛一; //Field offset: 0x0
	private const string 丄丆丗丂且世丟丘下; //Field offset: 0x0
	private const string 丞丘丈丘丗丄七丁丒; //Field offset: 0x0
	private const string 上丏丗且丟丄东不丒; //Field offset: 0x0
	private const string 上丛丞丞且丒丅丟下; //Field offset: 0x0
	private const string 丟三七丐东丈上丛世; //Field offset: 0x0
	private const string 丝丞丂东丟丅丁不且; //Field offset: 0x0
	private const string 七七业下丙丟丙丗下; //Field offset: 0x0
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
	private bool 丆且专与七丈丛且丘; //Field offset: 0x188
	private bool 丄上丙与丆不丄东丌; //Field offset: 0x189
	private bool 丞丝七丙丛且三丟不; //Field offset: 0x18A
	private bool[] 与专丒三丟世上丆世; //Field offset: 0x190
	private int 丙且不丐三丐丙丞丆; //Field offset: 0x198
	private int 上下丘丘且丈丘世专; //Field offset: 0x19C
	private int 丘不丗丘下丛丝东丂; //Field offset: 0x1A0

	public InGameGUIPart_Freeplay() { }

	private void Awake() { }

	public bool CheckTapOnTaskPanelOrWidgets(Vector3 且丕丈丐丐丒世业丐) { }

	private void LateUpdate() { }

	public void ShowAllSecretsMessage(bool 丟丕丄丂丛三丌业丂) { }

	public void ShowCurrentSecretsMessage() { }

	public void ShowMapLegend(bool 丐丏下下万世与丕世) { }

	public void ShowReward(int 万七丆丛丅世且万不, int 丙东不三丄下丛丂东, int 丂丛丞东丙三七丁专, int 三专三三丆丗丞丄丆, bool 丐万丙丞东丂丙万丒, bool 丝业七丘丒丙丂丙丂, bool 上一七丙丌丑丅下三) { }

	private void Start() { }

	private void Update() { }

	private void 万丑丗世丟专丛下丆(string 丙丗丏丈丙丞丘万丛, string 丗丂专丛专上一万一, string 三丕丈世丂万丟丗丅) { }

	internal void 丈业专三丘丆丌丗业() { }

	private void 三丙下且丁丂七且丕() { }

	internal void 丌万下丈丙丁丗丁丒(string 丄七丏丝万万丈三且) { }

	private void 专三丁与丌丆下万七(int 万七丆丛丅世且万不) { }

	internal void 业七丑丄业丄丌丘丙() { }

	internal void 丞丗世丑下丙东七丈() { }

	private void 丞丘与丗丛世丌丁世(bool 丕且上丙丆丒丈东与, bool 丆三丌丛丘丙专世丙) { }

	private void 丟与丕下且下丅丌丝() { }

}

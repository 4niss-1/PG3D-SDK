//Type is in global namespace

public class PetInfoController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__104_1; //Field offset: 0x8
		public static Action<GameLoopSpriteOnButton> <>9__113_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 丄万且上万丛丒丒丘() { }

		internal void 丕丂专与丒世丌丅丁(GameLoopSpriteOnButton x) { }

	}

	[CompilerGenerated]
	private sealed class 世丒丄丈丞东丗一丒
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public 丕万丑丗丏丟万东丟 price; //Field offset: 0x18

		public 世丒丄丈丞东丗一丒() { }

		internal void 东万丞丘不丆丄七丑() { }

	}

	[CompilerGenerated]
	private sealed class 丙东丒丆与丙世丞专
	{
		public Color frameSpritesColor; //Field offset: 0x10

		public 丙东丒丆与丙世丞专() { }

		internal void 丘丏丏丕丑上与丙上(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 丟丙丐丑丝不丟丈且
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public Action<bool> onBuyCraftDetailsWindowVisibilityStateChanged; //Field offset: 0x18

		public 丟丙丐丑丝不丟丈且() { }

		internal void 东万丏丁丂丂丄丞业(bool state) { }

	}

	[CompilerGenerated]
	private static PetInfoController <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x0
	private const string 万丐丞与丑丟三不一; //Field offset: 0x0
	private const string 下丁与下一丏下业丟; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 东上丂丟丟丛东东丗; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丘上丌丘丒丆业丘丏; //Field offset: 0x10
	[CompilerGenerated]
	private Action 丏丝丛丕七不上一丞; //Field offset: 0x20
	[SerializeField]
	private GameObject _infoPanel; //Field offset: 0x28
	[SerializeField]
	private GameObject _touchBlockerPanel; //Field offset: 0x30
	[Header("Buttons")]
	public ButtonHandler renameButton; //Field offset: 0x38
	public ButtonHandler equipButton; //Field offset: 0x40
	public ButtonHandler unequipButton; //Field offset: 0x48
	public ButtonHandler upgradeButton; //Field offset: 0x50
	public ButtonHandler reEqipButton; //Field offset: 0x58
	public GameObject lockedUpgradeButton; //Field offset: 0x60
	public GameObject needLevel; //Field offset: 0x68
	public UILabel needLevelLabel; //Field offset: 0x70
	[Header("Informational objects")]
	[SerializeField]
	private GameObject upgradeArrows; //Field offset: 0x78
	[Header("For price")]
	[SerializeField]
	private PriceContainer priceContainer; //Field offset: 0x80
	[Header("For pet model")]
	public CharacterViewRotator petRotator; //Field offset: 0x88
	public AnimationCoroutineRunner petProfileAnimationRunner; //Field offset: 0x90
	[SerializeField]
	private Transform _modelPoint; //Field offset: 0x98
	[SerializeField]
	private GameObject upgradeParticles; //Field offset: 0xA0
	public Camera petCamera; //Field offset: 0xA8
	[Header("Pet param labels")]
	[SerializeField]
	private UILabel attackValueLabel; //Field offset: 0xB0
	[SerializeField]
	private UILabel healthValueLabel; //Field offset: 0xB8
	[SerializeField]
	private UILabel speedValueLabel; //Field offset: 0xC0
	[SerializeField]
	private UILabel respawnValueLabel; //Field offset: 0xC8
	[SerializeField]
	private List<UILabel> levelValueLabel; //Field offset: 0xD0
	[SerializeField]
	private UILabel currentUpgradeLabel; //Field offset: 0xD8
	[SerializeField]
	private UILabel rarityLabel; //Field offset: 0xE0
	[SerializeField]
	private UILabel nameLabel; //Field offset: 0xE8
	[SerializeField]
	private UILabel upgradeCountLabel; //Field offset: 0xF0
	[SerializeField]
	private UILabel notEnoughCards; //Field offset: 0xF8
	[Header("Special params")]
	[SerializeField]
	private UITable specialParamsTable; //Field offset: 0x100
	[SerializeField]
	private List<UILabel> specialParams; //Field offset: 0x108
	[SerializeField]
	private List<UISprite> specialParamsSprites; //Field offset: 0x110
	[SerializeField]
	private GameObject upgradeProgressBar; //Field offset: 0x118
	[SerializeField]
	private UILabel upgradePointsLabel; //Field offset: 0x120
	[SerializeField]
	[Space(10)]
	private List<UISprite> frames; //Field offset: 0x128
	[Header("Buy cards section")]
	[SerializeField]
	private GameObject _buyCardsBody; //Field offset: 0x130
	[SerializeField]
	private UILabel _cardsLabel; //Field offset: 0x138
	[SerializeField]
	private UISprite _gearSprite; //Field offset: 0x140
	[SerializeField]
	private GameObject _renameButtonHolder; //Field offset: 0x148
	[Header("Navigation Buttons")]
	[SerializeField]
	private GameObject goToGatchaButton; //Field offset: 0x150
	[SerializeField]
	private GameObject goToChestsEventButton; //Field offset: 0x158
	[SerializeField]
	private UIButton freeBattlePassButton; //Field offset: 0x160
	[SerializeField]
	private UIButton paidBattlePassButton; //Field offset: 0x168
	[SerializeField]
	private GameObject goToArmory; //Field offset: 0x170
	[Header("Modes params")]
	[SerializeField]
	private GameObject _simpleBGContainer; //Field offset: 0x178
	[SerializeField]
	private float _simpleInfoPanelY; //Field offset: 0x180
	[SerializeField]
	private float _simplePetModelY; //Field offset: 0x184
	[SerializeField]
	private GameObject _battlePassBGContainer; //Field offset: 0x188
	[SerializeField]
	private float _battlePassInfoPanelY; //Field offset: 0x190
	[SerializeField]
	private float _battlePassPetModelY; //Field offset: 0x194
	[Header("Efficiency bar")]
	[SerializeField]
	private EfficiencyBar _efficiencyBar; //Field offset: 0x198
	private GameObject 丌且丝丝万丞丐丄丌; //Field offset: 0x1A0
	private bool 上世丘七一丆下丗不; //Field offset: 0x1A8
	private PetInfo 丐丆一不丒丅丆丅丗; //Field offset: 0x1B0
	private GameObject 丟七上七业丟丑丁丂; //Field offset: 0x1B8
	private AudioClip 丟七丟不丆专丐丄与; //Field offset: 0x1C0
	private bool 专丐丒世与三丄丟丆; //Field offset: 0x1C8
	private string 万万丗下丞丑丗业与; //Field offset: 0x1D0
	private bool 丞丏丕丌上丙丑业丛; //Field offset: 0x1D8
	private IDisposable 三丟七东丝上东上丟; //Field offset: 0x1E0
	private string 专专专丒三且专一专; //Field offset: 0x1E8
	private AudioSource 丝丈三丒丗丕丄不丙; //Field offset: 0x1F0

	internal event Action 丏丝丛丕七不上一丞
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal static event Action 丘上丌丘丒丆业丘丏
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal static event Action 东上丂丟丟丛东东丗
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	private string 丈丄丗丏与丙三丁丗
	{
		 get { } //Length: 72
	}

	public GameObject 下丁丙丒且丌丂丐世
	{
		 get { } //Length: 8
	}

	public bool 东三专东丆上丌丈世
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public static PetInfoController 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public PetInfoController() { }

	private void Awake() { }

	public void Close() { }

	public void DeleteModel() { }

	public void DestroyWindow() { }

	public void EnablePetCamera() { }

	public GameObject get_buyCardsBody() { }

	[CompilerGenerated]
	public static PetInfoController get_Instance() { }

	public bool get_WasCreated() { }

	public void Handle_Pet_UpgradeClicked() { }

	public void HandleEquipClicked() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void PlayTapAnimation() { }

	public void set_WasCreated(bool 丁丗世下七丒丑丏丒) { }

	public void Show(string 与丂世丄丙不一丗下, 业三丕万东丂丅丑丌 与专不丁丆丛丙丑丙 = 0, bool 丈丐丏下丂丆丕丐丅 = true, int 丟东丕丙丑丗不丟下 = -1, bool 专与丌丙丟丂丂丛丝 = true) { }

	public void U_BuyCards() { }

	public void U_HandleGoToBattlePass() { }

	public void U_HandleGoToChestsEvent() { }

	public void U_HandleGoToGatcha() { }

	public void UI_Move() { }

	public void UpdateState() { }

	private void 一丗七丈上与丟不丁() { }

	[CompilerGenerated]
	internal static void 丁丅万丁不丒七上丗(Action 丁丗世下七丒丑丏丒) { }

	private void 丁丑东且上且丙丏丝() { }

	private void 丂七丅上且且且丐丙() { }

	private int 七一丂丕下丞与丗世() { }

	private void 七丅丁且丟丄丐丐丗(bool 专与丌丙丟丂丂丛丝 = true) { }

	private void 丆丄丑三丞与业万丝() { }

	[CompilerGenerated]
	internal static void 丆丑丌丟三丐丁不一(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 万一万丌丑丕与不七(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 万丄丒丆专东万丑丆(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	internal static void 万万丅丗一丌丑上上(Action 丁丗世下七丒丑丏丒) { }

	private void 丈上丕丒且丂丗丝丅(bool 专与丌丙丟丂丂丛丝 = true) { }

	[CompilerGenerated]
	private void 丈丗丒丘一丆专丛万(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 三丅东丂七三丟下七() { }

	private void 三三丗丐丅不丛与丑() { }

	[CompilerGenerated]
	private void 三丌丕专丈七丌丛下(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	internal void 三丝与丙丙业丄且业(Action 丁丗世下七丒丑丏丒) { }

	private string 三丟不不丆一丞世与() { }

	[CompilerGenerated]
	internal static void 丏丈丛丝丙丏下上丗(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丑丁丌丝丛丝丄下万(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	private void 丑丂上与东三三丁丂() { }

	[CompilerGenerated]
	private static void 丑下丟东丌丟丕丝丑(PetInfoController 丁丗世下七丒丑丏丒) { }

	private void 丒不下专不丘三丞丗(string 下丅丑丛丝下专且丟, Action 丁丈丆下丂丄丕丄一 = null) { }

	[CompilerGenerated]
	private void 专世丘丏丘丕且丟丝(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private GameObject 世一丘上丛丑且东世() { }

	private void 丘专丌丑万七丌丂丗() { }

	private void 业丆一七不丛丈丆丆() { }

	private void 丟丈丒丕专丘不专专() { }

}

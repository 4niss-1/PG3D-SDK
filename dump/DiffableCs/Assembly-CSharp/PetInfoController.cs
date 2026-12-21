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

		internal void 丑东业丛三万丝丛丘() { }

		internal void 丕世专下丏丙丅下万(GameLoopSpriteOnButton x) { }

	}

	[CompilerGenerated]
	private sealed class 与世丘丑下丙丒丒丈
	{
		public Color frameSpritesColor; //Field offset: 0x10

		public 与世丘丑下丙丒丒丈() { }

		internal void 丝七丝与丞万丒丝丐(UISprite x) { }

	}

	[CompilerGenerated]
	private sealed class 且一上丒万丝东丛三
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public Action<Boolean> onBuyCraftDetailsWindowVisibilityStateChanged; //Field offset: 0x18

		public 且一上丒万丝东丛三() { }

		internal void 丕丁丕丁业丁丘丞丑(bool state) { }

	}

	[CompilerGenerated]
	private sealed class 且三丌与丞与丌不丂
	{
		public PetInfoController <>4__this; //Field offset: 0x10
		public 丘东丏不丟七丌一一 price; //Field offset: 0x18

		public 且三丌与丞与丌不丂() { }

		internal void 与丏一丝丅丐丄丛丘() { }

	}

	[CompilerGenerated]
	private static PetInfoController <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x0
	private const string 万世与且业丏丒一丕; //Field offset: 0x0
	private const string 东与东与丘丆丘丟业; //Field offset: 0x0
	[CompilerGenerated]
	private static Action 丝丝丑丑万丁丈东丐; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丘丁世丄且专丏丗上; //Field offset: 0x10
	[CompilerGenerated]
	private Action 万丛丆丏丘七丟东丂; //Field offset: 0x20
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
	private GameObject 丘丂丛丄业丙丁上丂; //Field offset: 0x1A0
	private bool 东三不业丑上丌丅不; //Field offset: 0x1A8
	private PetInfo 丛丐丈专丟上丂丂丏; //Field offset: 0x1B0
	private GameObject 丕丐与丛丁丝丐丝丐; //Field offset: 0x1B8
	private AudioClip 丙世业丑丞丙丕七一; //Field offset: 0x1C0
	private bool 丁丒丅三下丏丅丏丛; //Field offset: 0x1C8
	private string 上丄与丆丒丛世一下; //Field offset: 0x1D0
	private bool 丅世丅专一丗丛下丞; //Field offset: 0x1D8
	private IDisposable 一丑下丒丆丅丘丄丈; //Field offset: 0x1E0
	private string 丟东一丂丐丙东丕三; //Field offset: 0x1E8
	private AudioSource 丘丘丘丈丂下丞丆丒; //Field offset: 0x1F0

	internal event Action 万丛丆丏丘七丟东丂
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action 丘丁世丄且专丏丗上
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal static event Action 丝丝丑丑万丁丈东丐
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	private string 丂丁业与丅丌万丆一
	{
		private get { } //Length: 72
	}

	public GameObject 丄丄丂丌丂丏专与丟
	{
		 get { } //Length: 8
	}

	public private static PetInfoController 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public bool 业丘丁三世丏丂丏丘
	{
		 get { } //Length: 8
		 set { } //Length: 7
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

	public void set_WasCreated(bool 丒丂丐丘丂三丅丐丕) { }

	public void Show(string 丘业丒下丁专丑三且, 丙专下万东丝丙不万 三丑东丅东专丗上三 = 0, bool 丟丄丘一万丏丆丐世 = true, int 世丁丆丐丑上上丟丌 = -1, bool 丐丘丘万下丐丛丙七 = true) { }

	public void U_BuyCards() { }

	public void U_HandleGoToBattlePass() { }

	public void U_HandleGoToChestsEvent() { }

	public void U_HandleGoToGatcha() { }

	public void UI_Move() { }

	public void UpdateState() { }

	private void 丁丕一上丂世丝丏业() { }

	[CompilerGenerated]
	internal void 万丐丒丅丒丘丅七不(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 三一三丆丟丂丙万丌(Action 丒丂丐丘丂三丅丐丕) { }

	private void 三丐丙丄丁丒下业丁(bool 丐丘丘万下丐丛丙七 = true) { }

	private void 上且丛丞七丕丟丘丄() { }

	private void 上丞丂丅业丞丟不不() { }

	private int 下丈世丕且丘东丆丄() { }

	private void 丌丄下七且专东专丈() { }

	private void 不不三丒专世丐且丞() { }

	private void 与丈下上一丛三丌上() { }

	private void 与丛丆万丕丁丒丝三(string 丌丕丁丒不丁一丕上, Action 七且丏丁专世三丕丕 = null) { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(PetInfoController 丒丂丐丘丂三丅丐丕) { }

	private void 丐万丛丒丑丛丏丌不() { }

	[CompilerGenerated]
	internal static void 丐丟上丞丙三丈丏丟(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丗丝上丕丗丅丒丏丅(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 且丒丛丌不上七丆丘(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	internal static void 丕丕丌丂丈下丌丗丌(Action 丒丂丐丘丂三丅丐丕) { }

	private void 世丙丑丘专丂下万且(bool 丐丘丘万下丐丛丙七 = true) { }

	[CompilerGenerated]
	private void 丘丝上丙丑丆三丘丑() { }

	[CompilerGenerated]
	private void 丙丟丁不丅丏丁丒丏(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	private void 业专万丟丙丟与丆三(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 业专下丕丏丝丕三丑() { }

	[CompilerGenerated]
	private void 丛七丆丏丂丏东不丕(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	[CompilerGenerated]
	internal void 丛丐丑东丟丐丕丕丈(Action 丒丂丐丘丂三丅丐丕) { }

	private string 丛丛丑丕世与东丏下() { }

	private GameObject 东上丌丘东丟丂丅丘() { }

	private void 东丌丗丝丒丏东丟世() { }

	[CompilerGenerated]
	private void 东业一丄丆上七专丄(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

}

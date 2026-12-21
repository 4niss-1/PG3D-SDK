namespace Rilisoft;

public class ItemViewer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁丝丆丞丁七东丂丌
	{
		public UIPanel panel; //Field offset: 0x10

		public 丁丝丆丞丁七东丂丌() { }

		internal void 丗丌业七丏丒丑七丁(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丁丞丅丐丆且丂丒丑
	{
		public UIPanel panel; //Field offset: 0x10

		public 丁丞丅丐丆且丂丒丑() { }

		internal void 万丕丐七东丝三丄下(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丂丞丛上丆丅万丑东
	{
		public string itemTag; //Field offset: 0x10

		public 丂丞丛上丆丅万丑东() { }

		internal bool 丁丏丐上一丒上一不(丈丌丗丟万丄丐丛丗 i) { }

		internal bool 七丘丞丙万丅丘丒三(丈丌丗丟万丄丐丛丗 i) { }

		internal bool 东丒丟与丟丌丒业丘(丕东丏专丂七东且丟 egg) { }

	}

	internal class 丆丐七一丐东丌丙丗
	{
		internal 丞丁业丝丁丒七一丏 丅且丟丙专丅丞丂与; //Field offset: 0x10
		internal int 东上丕丞丄一世丄丄; //Field offset: 0x18
		internal 一丁业业丈丑丑丌三 丘一一世万丆不东业; //Field offset: 0x20
		internal 七丗丛丁丗与三不万 丗世东且丘丈世丙丟; //Field offset: 0x28
		internal ItemRarity 丁与丐丛丄七三三丆; //Field offset: 0x68

		public 丆丐七一丐东丌丙丗() { }

	}

	[CompilerGenerated]
	private sealed class 不丂一世专三万丟七
	{
		public ItemViewer <>4__this; //Field offset: 0x10
		public 七丗丛丁丗与三不万 mapItem; //Field offset: 0x18
		public TreasureMapInfoView mapInfo; //Field offset: 0x58

		public 不丂一世专三万丟七() { }

		internal void 丟下且业丑一丏丂不() { }

	}

	[CompilerGenerated]
	private sealed class 世世三丗世丑丄丏东
	{
		public UIPanel panel; //Field offset: 0x10

		public 世世三丗世丑丄丏东() { }

		internal void 丝且与丆专丄与丝丕(UIPanel p) { }

	}

	internal enum 丙专下万东丝丙不万 : int
	{
		none = 0,
		battlePass = 1,
	}

	[CompilerGenerated]
	private sealed class 丛万一三丕丘下丁丈
	{
		public UIPanel panel; //Field offset: 0x10

		public 丛万一三丕丘下丁丈() { }

		internal void 丄世业上丙业丈丝丝(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丟与丑丌丏丏丆丄丆
	{
		public UIPanel panel; //Field offset: 0x10

		public 丟与丑丌丏丏丆丄丆() { }

		internal void 专丌七世下丅丗丆丗(UIPanel p) { }

	}

	internal struct 丟丑一丑丄丗丟业专
	{
		public Texture 三不世丛丟丄丘专丙; //Field offset: 0x0
		public string 丗专业丈丝上七丅丆; //Field offset: 0x8
		public string 丐东三丟丆下丈丝丕; //Field offset: 0x10
		public string 丆万丘丑七专丆七且; //Field offset: 0x18
		public string 上与丏世丏丆丈丟业; //Field offset: 0x20

	}

	internal static ItemViewer 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	internal const string 丛丝丆一丂丏下丝业; //Field offset: 0x0
	internal const string 丌东一三三丑丙丐丕; //Field offset: 0x0
	internal const string 丛丆业且不丒丕与丙; //Field offset: 0x0
	internal const string 丞丂丌丅丅丄丄丙丈; //Field offset: 0x0
	private const string 一且丗丑与丛三丂丐; //Field offset: 0x0
	private static readonly List<ItemViewer> 万三丘丛不丅丄东一; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 与丒丐三下丂丕丗世; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 丘丞丌东专丒七万丘; //Field offset: 0x18
	[SerializeField]
	private GameObject _baseWindow; //Field offset: 0x20
	[SerializeField]
	private UIBasicSprite _itemTexture; //Field offset: 0x28
	[SerializeField]
	private TextGroup _headerText; //Field offset: 0x30
	[SerializeField]
	private TextGroup _itemNameText; //Field offset: 0x38
	[SerializeField]
	private UILabel _itemSubNameLabel; //Field offset: 0x40
	[SerializeField]
	private UILabel _itemDescriptionLabel; //Field offset: 0x48
	[SerializeField]
	private ItemPreviewInArmoryInfoScreen _3dItemPreview; //Field offset: 0x50
	[SerializeField]
	private GameObject _skinPreview; //Field offset: 0x58
	[SerializeField]
	private GameObject _buttonTransitionContainer; //Field offset: 0x60
	[SerializeField]
	private UILabel _buttonTransitionLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject _window; //Field offset: 0x70
	[Header("Modes params")]
	[SerializeField]
	private float _simpleWindowY; //Field offset: 0x78
	[SerializeField]
	private float _battlePassWindowY; //Field offset: 0x7C
	[CompilerGenerated]
	private Action 东下七丑不一七一丞; //Field offset: 0x80
	private Color 丟丕丌丟一丐丈丏与; //Field offset: 0x88
	private Color 丅丏不丘丝丈与丛丑; //Field offset: 0x98
	private Color 丁丌丙专丆丗丟丞不; //Field offset: 0xA8
	private bool 东丁丕丟丄丑丂丄与; //Field offset: 0xB8
	private ArmoryInfoScreenController 丝丁专丞丑丕丕丟丂; //Field offset: 0xC0
	private PetInfoController 丁丁七丒丂丘丈三丆; //Field offset: 0xC8
	private GameEventExtendedEventInfoView 丞丏一一不丌丛东丅; //Field offset: 0xD0
	private LootBoxInfo 丏一丑丘丆丄丄丟东; //Field offset: 0xD8
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0xE0
	private bool 丛丆不丞丛丌下与丐; //Field offset: 0xE8
	[CompilerGenerated]
	private bool <丆不丅丈专专东且丈>k__BackingField; //Field offset: 0xE9
	private string 丘丈丄万丌丕丌丙专; //Field offset: 0xF0
	private Nullable<CategoryNames> 下万丒丞丙丅专丈不; //Field offset: 0xF8
	private bool 业丂丒丅业万东丕丗; //Field offset: 0x100
	private OfferItemType 丗东丛丛丛与七七专; //Field offset: 0x104

	public static event Action 与丒丐三下丂丕丗世
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action 丘丞丌东专丒七万丘
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public event Action 东下七丑不一七一丞
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static bool 七丕世专丞丗一七丁
	{
		internal get { } //Length: 99
	}

	public bool 丆万丙丝丑丏丝上世
	{
		 get { } //Length: 8
		 set { } //Length: 326
	}

	public bool 三万丆与下业丈不丞
	{
		 get { } //Length: 8
		 set { } //Length: 113
	}

	public bool 丏万丐丐丆不不一业
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private UIBasicSprite 丗三丟丗丞丕丝丛上
	{
		private get { } //Length: 107
	}

	internal UILabel 东丞丛世丐业丂不与
	{
		internal get { } //Length: 5
	}

	private static ItemViewer() { }

	public ItemViewer() { }

	[CompilerGenerated]
	public void add_OnHide(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public static void add_OnViewerHided(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public static void add_OnViewerShow(Action 丒丂丐丘丂三丅丐丕) { }

	public static void DevShow(OfferItem 丂丛且丒且丈上不东) { }

	public bool get_DoNotChangeAmbientColor() { }

	public bool get_HideByBack() { }

	[CompilerGenerated]
	public bool get_PossibleBack() { }

	public override void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnHide(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public static void remove_OnViewerHided(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public static void remove_OnViewerShow(Action 丒丂丐丘丂三丅丐丕) { }

	public void set_DoNotChangeAmbientColor(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_HideByBack(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void set_PossibleBack(bool 丒丂丐丘丂三丅丐丕) { }

	public override void SetContent(string 七丛丁丏世丒丂下丑, int 世业丒专丕丘一丒丑, string 丆丝丂万万万丕下丐, 丆丐七一丐东丌丙丗 七丅专丝丞丐丂东丌, bool 丘专世丙下丁业丛东, OfferItemType 丆丗丑丏丌三业丅丈, bool 丐丘丘万下丐丛丙七 = true, bool 丆一丘丑业丘丒三与 = false, bool 上三丑丙丌专世东专 = false) { }

	public void UI_Move() { }

	private void 丁丙东三业专不丄丆() { }

	internal static bool 丄且丑丐不丏一丅丂(out ItemViewer 万丗丙丘丁七丆与丆) { }

	private void 万世丅丂丏丁世丙丅() { }

	private UIBasicSprite 下上丑且丗丟上上丆() { }

	internal static ItemViewer 下丘丕万丕丒丁丏三(string 丆丝丂万万万丕下丐, Transform 下业丁专三丄丑东丟, 七丗丛丁丗与三不万 丂丐与丑下丒丁世丆, 丆丐七一丐东丌丙丗 七丅专丝丞丐丂东丌 = null, bool 与三且丘不丝丂丐丒 = false, bool 东丞丘东丆丁下丁丛 = false) { }

	internal static ItemViewer 下丘丕万丕丒丁丏三(string 丆丝丂万万万丕下丐, Transform 下业丁专三丄丑东丟, string 七丛丁丏世丒丂下丑, int 世业丒专丕丘一丒丑 = 0, 丆丐七一丐东丌丙丗 七丅专丝丞丐丂东丌 = null, bool 与三且丘不丝丂丐丒 = false, bool 丘专世丙下丁业丛东 = false, OfferItemType 丆丗丑丏丌三业丅丈 = 0, bool 东丞丘东丆丁下丁丛 = false, bool 丆丌业丒丙七丛一万 = false, bool 丐丘丘万下丐丛丙七 = true, bool 丆一丘丑业丘丒三与 = false) { }

	internal static ItemViewer 下丘丕万丕丒丁丏三(string 丆丝丂万万万丕下丐, Transform 下业丁专三丄丑东丟, 一丟丙与丝丛不丈且 丂丛且丒且丈上不东, OfferItemType 丆丗丑丏丌三业丅丈, 丆丐七一丐东丌丙丗 七丅专丝丞丐丂东丌 = null, bool 与三且丘不丝丂丐丒 = false, bool 东丞丘东丆丁下丁丛 = false, bool 丆丌业丒丙七丛一万 = false) { }

	internal static ItemViewer 下丘丕万丕丒丁丏三(string 丆丝丂万万万丕下丐, Transform 下业丁专三丄丑东丟, 一丟丙与丝丛不丈且 丂丛且丒且丈上不东, 丆丐七一丐东丌丙丗 七丅专丝丞丐丂东丌 = null, bool 与三且丘不丝丂丐丒 = false, bool 丘专世丙下丁业丛东 = false, bool 东丞丘东丆丁下丁丛 = false) { }

	internal static ItemViewer 下丘丕万丕丒丁丏三(string 丆丝丂万万万丕下丐, Transform 下业丁专三丄丑东丟, OfferItem 与且一丞丌丞丗且万, 丆丐七一丐东丌丙丗 七丅专丝丞丐丂东丌 = null, bool 与三且丘不丝丂丐丒 = false, bool 东丞丘东丆丁下丁丛 = false) { }

	private void 丌丝三丑东七丅丆不() { }

	private static void 不世丛业丌丟丙丁丘(ItemViewer 一丁与三业业丄丑丟) { }

	internal static 丟丑一丑丄丗丟业专 与丁丗万丌丕下与七(string 七丛丁丏世丒丂下丑, int 世业丒专丕丘一丒丑 = 1) { }

	private void 丒丞丁一且丒丝上丒(string 七丛丁丏世丒丂下丑, ArmoryInfoScreenController 丟丅与丗丏且七丆丙) { }

	internal UILabel 丕丛丈丅一丕丌三丏() { }

	private void 丛丑下丟丞丘三丙丈() { }

	private static void 丝东丁东业丄三不丂() { }

	internal static bool 丟丄且与三丁丗不丏() { }

	private static string 丟丝丑丏丈丙上一丙(string 丘万丗丙丆丟丒丂万, int 世丟下丝万丆丂且与) { }

}

namespace Rilisoft;

public class ItemViewer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁上丅丙丏丟一业丒
	{
		public string itemTag; //Field offset: 0x10

		public 丁上丅丙丏丟一业丒() { }

		internal bool 七万万业丈丟丆丘丗(业丘丕一丂万与丑下 i) { }

		internal bool 下丗丙下业万丗丂丝(三丈丟世专七丟丄丁 egg) { }

		internal bool 丛丝七丏业丞丐丟丆(业丘丕一丂万与丑下 i) { }

	}

	public class 丂丝丌与丛丁丛业丆
	{
		internal 丑丑丌丛丝下上丅丒 下下上三丁东丛丄且; //Field offset: 0x10
		internal int 丅七丏丂丛专丅丈一; //Field offset: 0x18
		internal 三丄万东丌上且不丅 丑万丈专业丁丆丆丝; //Field offset: 0x20
		internal 丅万丟丂丆丙且一丂 七东丏一丌专丄丞丅; //Field offset: 0x28
		internal ItemRarity 万丟万丘丏丞丐丆丛; //Field offset: 0x68

		public 丂丝丌与丛丁丛业丆() { }

	}

	[CompilerGenerated]
	private sealed class 与不丅丆丆东丕下丟
	{
		public UIPanel panel; //Field offset: 0x10

		public 与不丅丆丆东丕下丟() { }

		internal void 上丈丒一丏丅丏丌丕(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丐一丝丒丙东丘三丛
	{
		public UIPanel panel; //Field offset: 0x10

		public 丐一丝丒丙东丘三丛() { }

		internal void 下丈世丂丆且丏业专(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 丐万上丂丝与专业七
	{
		public UIPanel panel; //Field offset: 0x10

		public 丐万上丂丝与专业七() { }

		internal void 丙且丆丒七业丙丐丈(UIPanel p) { }

	}

	public struct 丒一丘七丆丞丐丈丄
	{
		public Texture 丁丘丛丘万东丝丙丏; //Field offset: 0x0
		public string 业丌丁丝丐丂与与三; //Field offset: 0x8
		public string 七万不三业丆丟一专; //Field offset: 0x10
		public string 丐丆不丞丕东丂不一; //Field offset: 0x18
		public string 丘业丅丐丂业丄专丂; //Field offset: 0x20

	}

	public enum 业三丕万东丂丅丑丌
	{
		none = 0,
		battlePass = 1,
	}

	[CompilerGenerated]
	private sealed class 业不丒且专丘丁丒业
	{
		public UIPanel panel; //Field offset: 0x10

		public 业不丒且专丘丁丒业() { }

		internal void 且丑世丘丛丐丝下丏(UIPanel p) { }

	}

	[CompilerGenerated]
	private sealed class 业丝不业丑三丈丟丁
	{
		public ItemViewer <>4__this; //Field offset: 0x10
		public 丅万丟丂丆丙且一丂 mapItem; //Field offset: 0x18
		public TreasureMapInfoView mapInfo; //Field offset: 0x58

		public 业丝不业丑三丈丟丁() { }

		internal void 丄丅丁丞上一丙丟丈() { }

	}

	[CompilerGenerated]
	private sealed class 东丂丏万上一丄业一
	{
		public UIPanel panel; //Field offset: 0x10

		public 东丂丏万上一丄业一() { }

		internal void 三东丄丙上丟七丄不(UIPanel p) { }

	}

	internal static ItemViewer 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	internal const string 丌专丏七丁丁丝世丈; //Field offset: 0x0
	internal const string 丗三业上丈一丈下丕; //Field offset: 0x0
	internal const string 丛且三丗丆三三丅丗; //Field offset: 0x0
	internal const string 东丟上丄丁丂丙丁与; //Field offset: 0x0
	private const string 丒一丆世丛丆与丝丕; //Field offset: 0x0
	private static readonly List<ItemViewer> 丛下丝丅丒丆与丐业; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丕丏丛丄丙丏丂且丁; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 丂丄丘专且丈一七丙; //Field offset: 0x18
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
	private Action 世丐丈丅丆万业丟丘; //Field offset: 0x80
	private Color 丝丝下世专七丑丅专; //Field offset: 0x88
	private Color 丌世丑业世丁丟丞丌; //Field offset: 0x98
	private Color 东专专丁丟丌与专不; //Field offset: 0xA8
	private bool 且不不东丝丟丑丆丄; //Field offset: 0xB8
	private ArmoryInfoScreenController 丗丅三万世丟丆丆不; //Field offset: 0xC0
	private PetInfoController 三下丘且不丌丝东丘; //Field offset: 0xC8
	private GameEventExtendedEventInfoView 专万与丆且一丙上七; //Field offset: 0xD0
	private LootBoxInfo 丟丛丝丒且丌丆丘下; //Field offset: 0xD8
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0xE0
	private bool 三不东专丘丐丂丕丏; //Field offset: 0xE8
	[CompilerGenerated]
	private bool <丄丝丛丅丝万丒丒上>k__BackingField; //Field offset: 0xE9
	private string 丆丛丒丌丟丅三不且; //Field offset: 0xF0
	private Nullable<CategoryNames> 且丄与一东丆万一丏; //Field offset: 0xF8
	private bool 万丂与不丝丂七与丐; //Field offset: 0x100
	private OfferItemType 丛东丌丟丁丆丝丅丞; //Field offset: 0x104

	public static event Action 丂丄丘专且丈一七丙
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action 丕丏丛丄丙丏丂且丁
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public event Action 世丐丈丅丆万业丟丘
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal UILabel 丄业丄且与丁上一东
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 丐一丘丁丒三上丆丄
	{
		 get { } //Length: 107
	}

	public bool 丑丅不万丟下丒七三
	{
		 get { } //Length: 8
		 set { } //Length: 113
	}

	public bool 丕世万七丅丂丕专丈
	{
		 get { } //Length: 8
		 set { } //Length: 326
	}

	internal static bool 世三丕丅上丘丗不丂
	{
		 get { } //Length: 99
	}

	public bool 丝一丝丒下丕下丏不
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private static ItemViewer() { }

	public ItemViewer() { }

	[CompilerGenerated]
	public void add_OnHide(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public static void add_OnViewerHided(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public static void add_OnViewerShow(Action 丁丗世下七丒丑丏丒) { }

	public static void DevShow(OfferItem 丂一丈七丈丂且丂丑) { }

	public bool get_DoNotChangeAmbientColor() { }

	public bool get_HideByBack() { }

	[CompilerGenerated]
	public bool get_PossibleBack() { }

	public virtual void Hide() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnHide(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public static void remove_OnViewerHided(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public static void remove_OnViewerShow(Action 丁丗世下七丒丑丏丒) { }

	public void set_DoNotChangeAmbientColor(bool 丁丗世下七丒丑丏丒) { }

	public void set_HideByBack(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void set_PossibleBack(bool 丁丗世下七丒丑丏丒) { }

	public virtual void SetContent(string 丈丝与一丈丞丛丟丝, int 三丈不下丄丂丌丕丑, string 万业丗丛丈下丏丆丟, 丂丝丌与丛丁丛业丆 世与三丘丏丟上专业, bool 万与七上上东丙丆一, OfferItemType 与丕下丒丄丅一丑上, bool 专与丌丙丟丂丂丛丝 = true, bool 丘世世与丒丆丄专业 = false, bool 丒丂东丐丂丝七丈与 = false) { }

	public void UI_Move() { }

	private void 七丒丄世丟且七丆丈() { }

	private void 丄丌专丄专与专与丛() { }

	private void 丆三三丐丄丝上万世(string 丈丝与一丈丞丛丟丝, ArmoryInfoScreenController 且丒丗丂丝丛丏且上) { }

	internal static bool 丈三丁丁三丗业丙上() { }

	private static void 丈丑丟丁与丏丄东三() { }

	private UIBasicSprite 上专与丂丗丁丐东七() { }

	private static void 下丒下丄丈丛专专丟(ItemViewer 丆东丁下丘丛丑丞专) { }

	private void 丌丞丏丙丕一且七一() { }

	internal UILabel 丐七丌丈专与丈丙丂() { }

	private static string 丒丈丒丌三一丗丁丕(string 丟七且丞丛东丗三丘, int 丘丙丝与专丆东丞丘) { }

	private void 且丗三丏丞丗三丑专() { }

	internal static 丒一丘七丆丞丐丈丄 丙下一七与丒丆丟丕(string 丈丝与一丈丞丛丟丝, int 三丈不下丄丂丌丕丑 = 1) { }

	internal static ItemViewer 丛丅丅下丆丐丆业丆(string 万业丗丛丈下丏丆丟, Transform 丌不丝丆专丁三东丄, string 丈丝与一丈丞丛丟丝, int 三丈不下丄丂丌丕丑 = 0, 丂丝丌与丛丁丛业丆 世与三丘丏丟上专业 = null, bool 丄三且与且七世丒下 = false, bool 万与七上上东丙丆一 = false, OfferItemType 与丕下丒丄丅一丑上 = 0, bool 业东东专丑丙丟丝三 = false, bool 丞七丌一七与东世一 = false, bool 专与丌丙丟丂丂丛丝 = true, bool 丘世世与丒丆丄专业 = false) { }

	internal static ItemViewer 丛丅丅下丆丐丆业丆(string 万业丗丛丈下丏丆丟, Transform 丌不丝丆专丁三东丄, 下丅上丐丆丁丄丒丗 丂一丈七丈丂且丂丑, OfferItemType 与丕下丒丄丅一丑上, 丂丝丌与丛丁丛业丆 世与三丘丏丟上专业 = null, bool 丄三且与且七世丒下 = false, bool 业东东专丑丙丟丝三 = false, bool 丞七丌一七与东世一 = false) { }

	internal static ItemViewer 丛丅丅下丆丐丆业丆(string 万业丗丛丈下丏丆丟, Transform 丌不丝丆专丁三东丄, 下丅上丐丆丁丄丒丗 丂一丈七丈丂且丂丑, 丂丝丌与丛丁丛业丆 世与三丘丏丟上专业 = null, bool 丄三且与且七世丒下 = false, bool 万与七上上东丙丆一 = false, bool 业东东专丑丙丟丝三 = false) { }

	internal static ItemViewer 丛丅丅下丆丐丆业丆(string 万业丗丛丈下丏丆丟, Transform 丌不丝丆专丁三东丄, OfferItem 丞上丒丛丟丄丛丅且, 丂丝丌与丛丁丛业丆 世与三丘丏丟上专业 = null, bool 丄三且与且七世丒下 = false, bool 业东东专丑丙丟丝三 = false) { }

	internal static ItemViewer 丛丅丅下丆丐丆业丆(string 万业丗丛丈下丏丆丟, Transform 丌不丝丆专丁三东丄, 丅万丟丂丆丙且一丂 且丙上七世丐万且丂, 丂丝丌与丛丁丛业丆 世与三丘丏丟上专业 = null, bool 丄三且与且七世丒下 = false, bool 业东东专丑丙丟丝三 = false) { }

	internal static bool 丛丕下上专三专丆万(out ItemViewer 丛丛丝丏丄丕一且下) { }

}

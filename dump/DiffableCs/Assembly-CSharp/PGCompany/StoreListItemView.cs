namespace PGCompany;

internal class StoreListItemView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ItemButtonAbstract> <>9__52_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丘与丟丄丕丁丂上丄(ItemButtonAbstract x) { }

	}

	private class ScrollSettings
	{
		public 东丐丐世丅上丐丒丌 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public ScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 七丝东且不上丌不丏
	{
		public StoreListItemView <>4__this; //Field offset: 0x10
		public Transform storeItemView; //Field offset: 0x18

		public 七丝东且不上丌不丏() { }

		internal void 丗丌丛丈专丘业七丙() { }

	}

	[CompilerGenerated]
	private sealed class 丗万专丕丕与三丟七
	{
		public 东丐丐世丅上丐丒丌 ratio; //Field offset: 0x10

		public 丗万专丕丕与三丟七() { }

		internal bool 丅万万丈丝万东丅且(ScrollSettings x) { }

		internal bool 丑下丏丑丏下丄丐丄(ScrollSettings x) { }

	}

	[SerializeField]
	private EndlessScroll _scroll; //Field offset: 0x50
	[SerializeField]
	private UIWidget _scrollHolder; //Field offset: 0x58
	[SerializeField]
	private InventoryItemView _itemView; //Field offset: 0x60
	[SerializeField]
	private List<ScrollSettings> _scrollSettings; //Field offset: 0x68
	[SerializeField]
	private List<UIRect> _rectsToUpdate; //Field offset: 0x70
	[SerializeField]
	private StoreCharacterHelper _character; //Field offset: 0x78
	[SerializeField]
	private GameObject _buttonShoot; //Field offset: 0x80
	[SerializeField]
	private GameObject _lockInfoView; //Field offset: 0x88
	[Header("buttons")]
	[SerializeField]
	private WidgetLayout _widgetLayout; //Field offset: 0x90
	[SerializeField]
	private ItemButtonEquip _buttonEquip; //Field offset: 0x98
	[SerializeField]
	private ItemButtonPurchase _buttonPurchase; //Field offset: 0xA0
	[SerializeField]
	private ItemButtonUpgrade _buttonUpgrade; //Field offset: 0xA8
	[SerializeField]
	private ItemButtonCraft _buttonCraft; //Field offset: 0xB0
	[SerializeField]
	private ItemButtonAddDetail _buttonAddDetail; //Field offset: 0xB8
	[SerializeField]
	private UIButton _buttonShowBlockInfo; //Field offset: 0xC0
	[SerializeField]
	private UIButton _buttonGetPartsWeapons; //Field offset: 0xC8
	[SerializeField]
	private UIButton _buttonToArmory; //Field offset: 0xD0
	[SerializeField]
	private GameObject _boughtArmorClosedByDivision; //Field offset: 0xD8
	[SerializeField]
	private UILabel _boughtArmorClosedByDivisionLabel; //Field offset: 0xE0
	[SerializeField]
	private UISprite _boughtArmorClosedByDivisionShield; //Field offset: 0xE8
	[SerializeField]
	private UIButton _propertiesPopupButton; //Field offset: 0xF0
	[SerializeField]
	private PropertiesPopupController _propertiesPopupController; //Field offset: 0xF8
	public GameObject GadgetBannerGo; //Field offset: 0x100
	private List<ItemButtonAbstract> 专丛且不丘丅丆丆丆; //Field offset: 0x108
	private List<丌丝专丆一丅丌丕下> 丒丐七下丑丁丕丘丅; //Field offset: 0x110
	private int 丗上丌世丗丛丅丈东; //Field offset: 0x118
	private int 丟且丂丈世上世丒不; //Field offset: 0x11C
	private 丌丝专丆一丅丌丕下 丌丐丞业丏丗丁丗丞; //Field offset: 0x120
	[SerializeField]
	internal AssetBundlesStateMonitorView AssetBundlesStateMonitorView; //Field offset: 0x128
	private 丗丑丆东丑世不丆丛 丝丑丏丂丄丒世丒丒; //Field offset: 0x130
	internal MonoBehaviour 业上丈丕丘三丘且丐; //Field offset: 0x138

	internal PropertiesPopupController 丁东丈丈丒丛七一下
	{
		internal get { } //Length: 8
	}

	internal UIButton 丆上一丐丒丏世丁丄
	{
		internal get { } //Length: 8
	}

	internal StoreCharacterHelper 丒丐丒世下万丐丂业
	{
		internal get { } //Length: 5
	}

	private List<ItemButtonAbstract> 丕万丏万丅业丝万丏
	{
		private get { } //Length: 147
	}

	public StoreListItemView() { }

	public void GetPartsButtonHandler() { }

	public void HandlePropertiesPopupButton() { }

	private void OnDisable() { }

	public void ShowLockInfo() { }

	public void U_GoToArmory() { }

	public void UpdateRects() { }

	internal void 一丝不丐丞万丄丌丑(丌丝专丆一丅丌丕下 与丗丑丈七丙丁丟丂) { }

	internal void 一丝不丐丞万丄丌丑() { }

	[CompilerGenerated]
	private void 丂上丑丁丑三丁丙三(ItemButtonAbstract 且三业与丅一丐丒丝) { }

	private void 丂丕世东三上丛东不() { }

	internal PropertiesPopupController 丅丞上专下与丛丝专() { }

	[CompilerGenerated]
	private void 万丂丒丘丆丂不丄上(ItemButtonAbstract 且三业与丅一丐丒丝) { }

	private void 万专一丞与丕丗三丆(EndlessScrollCell 世上丑丅丛七丏七丂) { }

	private void 与丅丟丒世东万专丘(int 丄三东丂丘丅丅丄一, bool 丁下丁丙不丆丐丂与 = false) { }

	internal void 与世七丟丘丝下丄丐() { }

	private void 丏丟丒丛丌丗专丑丝(int 丄三东丂丘丅丅丄一) { }

	internal void 丑万下丈丟丙丗丞丛(丌丝专丆一丅丌丕下 与丗丑丈七丙丁丟丂) { }

	private void 丑且不丛丈专三丝丗() { }

	private ScrollSettings 丒三丑丂丁丗丁东万() { }

	internal UIButton 丗世丐七丈七万不丗() { }

	private void 且丏丝丗丒七丁一下(丌丝专丆一丅丌丕下 与丗丑丈七丙丁丟丂) { }

	internal void 丘丅业丅不丑丟丗丟(List<丌丝专丆一丅丌丕下> 世丟丞丝三丝丗丁丆) { }

	private void 丘上上丕三丒专丛丁() { }

	private void 丙丌与三丐不且丈丅() { }

	private bool 丙丗丆丘丛世上上不(EndlessScrollCell 世上丑丅丛七丏七丂) { }

	private static bool 丙丘丕与专丏一丅丛(丌丝专丆一丅丌丕下 与丗丑丈七丙丁丟丂) { }

	internal StoreCharacterHelper 丙丞与下万上不丗丝() { }

	private void 东一与丄一丗丟丙世(ScrollSettings 三东丄三一且丈专丄) { }

	private List<ItemButtonAbstract> 丝丑丝丘丘七七丄丟() { }

}

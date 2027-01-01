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

		internal void 一一丑丌专丑丂上一(ItemButtonAbstract x) { }

	}

	private class ScrollSettings
	{
		public 丁下丙下丏丒丏丑丗 aspectRatio; //Field offset: 0x10
		public int cellsInRow; //Field offset: 0x14

		public ScrollSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丆丅一丏丟一三丛三
	{
		public 丁下丙下丏丒丏丑丗 ratio; //Field offset: 0x10

		public 丆丅一丏丟一三丛三() { }

		internal bool 三丌丈丄下一不丗七(ScrollSettings x) { }

		internal bool 丐一与且丆世万且丒(ScrollSettings x) { }

	}

	[CompilerGenerated]
	private sealed class 业丐丌丘下丝丟不丝
	{
		public StoreListItemView <>4__this; //Field offset: 0x10
		public Transform storeItemView; //Field offset: 0x18

		public 业丐丌丘下丝丟不丝() { }

		internal void 上丁丘专下丝丝丐世() { }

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
	private List<ItemButtonAbstract> 丞丈丆东世七丏丄丈; //Field offset: 0x108
	private List<丟丑丑丅丒且下丞丐> 丙丑丒丝上上三三专; //Field offset: 0x110
	private int 七丐专不世上丌丝且; //Field offset: 0x118
	private int 丘丙丁丆且与丝一丆; //Field offset: 0x11C
	private 丟丑丑丅丒且下丞丐 丝丙与世丏丈业专丏; //Field offset: 0x120
	[SerializeField]
	internal AssetBundlesStateMonitorView AssetBundlesStateMonitorView; //Field offset: 0x128
	private 七丂丕下三丈业丑丌 三丑丟专不丌丗万丅; //Field offset: 0x130
	internal MonoBehaviour 丗丏不下丄七丐七与; //Field offset: 0x138

	internal StoreCharacterHelper 丄丝丙丂丂丄丐七丑
	{
		 get { } //Length: 5
	}

	private List<ItemButtonAbstract> 丐下丆丕丌七丘一且
	{
		 get { } //Length: 147
	}

	internal PropertiesPopupController 专东与丑上东且丆一
	{
		 get { } //Length: 8
	}

	internal UIButton 丟东下三丄下丝东丆
	{
		 get { } //Length: 8
	}

	public StoreListItemView() { }

	public void GetPartsButtonHandler() { }

	public void HandlePropertiesPopupButton() { }

	private void OnDisable() { }

	public void ShowLockInfo() { }

	public void U_GoToArmory() { }

	public void UpdateRects() { }

	private void 丂万与丝专丑一与与(ScrollSettings 丙丈三丘丄与丙丁东) { }

	private void 丂上东丕与丛丁不丒() { }

	private void 七三三丈丆丛与丕且(int 丒丐丑万丝丗七丕丑, bool 丗专丒丕一丄世丄丝 = false) { }

	internal UIButton 丄东一丘丆丘与丐丞() { }

	internal void 丅丞与业世七丂万丂(List<丟丑丑丅丒且下丞丐> 丗丄与丛丙丏丂不丆) { }

	private void 万与万丌上专丙且丝(int 丒丐丑万丝丗七丕丑) { }

	internal void 丈东丅与业东与丑丅(丟丑丑丅丒且下丞丐 与不七七丈丏东与丒) { }

	[CompilerGenerated]
	private void 上且丟丑丘万丄一丒(ItemButtonAbstract 丈丘专丁丒万丄丒丝) { }

	private void 丌丌丟丞丈丌下丛三() { }

	internal void 丌丕丞丘丈且丙丂业() { }

	private static bool 不丆丂丘丐丑丐上三(丟丑丑丅丒且下丞丐 与不七七丈丏东与丒) { }

	private ScrollSettings 与七丛丟丟丂下且下() { }

	private void 丏一丟丆与东世丑丛(丟丑丑丅丒且下丞丐 与不七七丈丏东与丒) { }

	private void 丏下业丐一上世下丘(EndlessScrollCell 世丘丂且丄丗一七世) { }

	internal PropertiesPopupController 丑且业丈七丄丅丅丁() { }

	private List<ItemButtonAbstract> 丒丛丅东丟业业业下() { }

	internal StoreCharacterHelper 且丁不专不丈三丕丗() { }

	private void 丙不万丗一上丟上丙() { }

	internal void 丙业丒丒业世三丙丐(丟丑丑丅丒且下丞丐 与不七七丈丏东与丒) { }

	internal void 丙业丒丒业世三丙丐() { }

	private bool 丛且业丞丘丘业丁丘(EndlessScrollCell 世丘丂且丄丗一七世) { }

	[CompilerGenerated]
	private void 东丐丆东丛丒丝丗丛(ItemButtonAbstract 丈丘专丁丒万丄丒丝) { }

	private void 丝下世且丒七且丈万() { }

}

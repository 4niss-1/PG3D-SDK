//Type is in global namespace

public class PlaceableItemButton : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIWidget> <>9__31_0; //Field offset: 0x8
		public static Action<UIWidget> <>9__31_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 与专丈丞专丈专丒世(UIWidget x) { }

		internal void 丒丄丞丟上丞丞丂一(UIWidget x) { }

	}

	[CompilerGenerated]
	private sealed class 七七业丄丈三丄丗七
	{
		public 丅万丟丂丆丙且一丂 itemParams; //Field offset: 0x10
		public 下丅上丐丆丁丄丒丗 itemToBuy; //Field offset: 0x50

		public 七七业丄丈三丄丗七() { }

		internal void 且丅东丂丑丂丏丘丂() { }

	}

	private PlaceableItemSettings 不业东东丈且三丘上; //Field offset: 0x50
	public SelectableButton selectableButton; //Field offset: 0x58
	[SerializeField]
	protected UILabel title; //Field offset: 0x60
	[SerializeField]
	protected UITextureMasked texture; //Field offset: 0x68
	[SerializeField]
	protected UILabel energyCount; //Field offset: 0x70
	[SerializeField]
	protected List<GameObject> notEnoughEnergy; //Field offset: 0x78
	[SerializeField]
	protected List<UIWidget> notEnoughEnergyWidgets; //Field offset: 0x80
	[SerializeField]
	protected GameObject parametersGO; //Field offset: 0x88
	[SerializeField]
	protected GameObject infoButton; //Field offset: 0x90
	[SerializeField]
	private PropertiesLayout propertiesLayout; //Field offset: 0x98
	[SerializeField]
	private ClanDivisionUI lockedByClanDivision; //Field offset: 0xA0
	[SerializeField]
	private PlaceableItemUpgradableUI upgradableUI; //Field offset: 0xA8
	[SerializeField]
	private PlaceableItemNotUpgradableUI notNpgradableUI; //Field offset: 0xB0
	[SerializeField]
	private GameObject newNotifContainer; //Field offset: 0xB8
	[SerializeField]
	private GameObject unknownItemUI; //Field offset: 0xC0

	public bool 一丕世丌丆丂丝丆世
	{
		 get { } //Length: 27
	}

	private bool 丛丙上三丛丟丅与丝
	{
		 get { } //Length: 153
	}

	public bool 丝丘丑一东丂东丅丗
	{
		 get { } //Length: 32
	}

	public PlaceableItemSettings 丞东不丁上东一上丈
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public PlaceableItemButton() { }

	public PlaceableItemSettings get_ItemSettings() { }

	public bool get_Selected() { }

	public bool get_ShowingParameters() { }

	public virtual void HideParameters() { }

	public virtual void OnClick() { }

	private void OnDestroy() { }

	public virtual void PlaceButtonPressed() { }

	public virtual void PurchaseButtonPressed() { }

	public virtual void RemoveButtonPressed() { }

	public void set_ItemSettings(PlaceableItemSettings 丁丗世下七丒丑丏丒) { }

	public void ShowClanDivisionPromo() { }

	public virtual void ShowParameters() { }

	public virtual void UpgrdeButtonPressed() { }

	internal virtual void 丅丞与业世七丂万丂(PlaceableItemSettings 丁东东一专业丐丘丆, bool 丑万七万丈三下丏丑 = false) { }

	internal virtual void 丏与丝丕丏三一丟丙() { }

	private int 丑万下丟丑丏丟丅不() { }

	private void 丙丐丆丙且业丕丐与(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	protected virtual void 东东丙丌丐丁丄丕一() { }

	private bool 丟丑丅丁一丙业丈丒() { }

}

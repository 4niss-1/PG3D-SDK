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

		internal void 丆一丏丟三丗丂丁丈(UIWidget x) { }

		internal void 丟东丈世丈丗下丗丌(UIWidget x) { }

	}

	[CompilerGenerated]
	private sealed class 三且世丆丑世丂丁丏
	{
		public 七丗丛丁丗与三不万 itemParams; //Field offset: 0x10
		public 一丟丙与丝丛不丈且 itemToBuy; //Field offset: 0x50

		public 三且世丆丑世丂丁丏() { }

		internal void 专上东与丗丌丛丁丈() { }

	}

	private PlaceableItemSettings 专丝丑业丆丅丁与一; //Field offset: 0x50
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

	public bool 丁丅丙丑上丏丏丛三
	{
		 get { } //Length: 27
	}

	public bool 丌丙丄世丘下业丟丁
	{
		 get { } //Length: 32
	}

	public PlaceableItemSettings 丐丌丐万万丅丕丘丅
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private bool 丕丛七丙丟与丅丛丘
	{
		private get { } //Length: 153
	}

	public PlaceableItemButton() { }

	public PlaceableItemSettings get_ItemSettings() { }

	public bool get_Selected() { }

	public bool get_ShowingParameters() { }

	public override void HideParameters() { }

	public override void OnClick() { }

	private void OnDestroy() { }

	public override void PlaceButtonPressed() { }

	public override void PurchaseButtonPressed() { }

	public override void RemoveButtonPressed() { }

	public void set_ItemSettings(PlaceableItemSettings 丒丂丐丘丂三丅丐丕) { }

	public void ShowClanDivisionPromo() { }

	public override void ShowParameters() { }

	public override void UpgrdeButtonPressed() { }

	private bool 丂丌三上丘与东丗丒() { }

	private int 丒万丅丐上丒七丛世() { }

	internal override void 专丐丑丆七丑丅一东() { }

	protected override void 丕且丗丛丆丂世丏丟() { }

	internal override void 丘丅业丅不丑丟丗丟(PlaceableItemSettings 业丏丆丐三七丗丑丌, bool 丆专丗万丘丏丝与丛 = false) { }

	private void 东丌万丕东三丐东丘(PlaceableItemSettings 业丏丆丐三七丗丑丌) { }

}

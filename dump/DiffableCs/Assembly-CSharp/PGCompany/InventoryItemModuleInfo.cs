namespace PGCompany;

internal class InventoryItemModuleInfo : InventoryItemInfo
{
	private 丒七丄丌丙丐丄丞丘 丌丄丌丟丆一丙万且; //Field offset: 0x50
	[SerializeField]
	private PropertiesLayout propertiesLayout; //Field offset: 0x58
	[SerializeField]
	public GameObject _upgradeButton; //Field offset: 0x60
	[SerializeField]
	private CurrencyUI _upgradePriceUI; //Field offset: 0x68
	[SerializeField]
	private UISprite _propertySprite; //Field offset: 0x70
	[SerializeField]
	public GameObject _insertButtonL; //Field offset: 0x78
	[SerializeField]
	public GameObject _insertButtonR; //Field offset: 0x80

	public InventoryItemModuleInfo() { }

	public override void Setup(下丅上丐丆丁丄丒丗 丒专丐不丌丄丙丆丂) { }

	protected override void UpdateView() { }

	public void UpgradeModule() { }

}

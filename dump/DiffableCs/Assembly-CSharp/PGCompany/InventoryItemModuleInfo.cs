namespace PGCompany;

internal class InventoryItemModuleInfo : InventoryItemInfo
{
	private 丈丅三丂丙丂丗丕七 东丛与丆世丈一丌丒; //Field offset: 0x50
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

	public virtual void Setup(一丟丙与丝丛不丈且 丅且下丛一丏世丗不) { }

	protected virtual void UpdateView() { }

	public void UpgradeModule() { }

}

namespace PGCompany;

internal class AlmanachWeaponSetCellMini : MonoBehaviour
{
	public UIWidget mainWidget; //Field offset: 0x20
	[SerializeField]
	public List<UIRect> weaponSetRectsToUpdate; //Field offset: 0x28
	[SerializeField]
	private InventoryItemView _itemView; //Field offset: 0x30
	[SerializeField]
	private List<UILabel> number; //Field offset: 0x38
	[SerializeField]
	private UITextureMasked texture; //Field offset: 0x40
	[SerializeField]
	private UIBasicSprite silhouetteTexture; //Field offset: 0x48
	[SerializeField]
	private GameObject silhouetteGO; //Field offset: 0x50
	[SerializeField]
	private GameObject purchasedGO; //Field offset: 0x58
	[SerializeField]
	private GameObject lockedGO; //Field offset: 0x60
	private 丛三丌丆业丝上丟丒 丘丂丈世一丒丙丟专; //Field offset: 0x68

	public AlmanachWeaponSetCellMini() { }

	public void UpdateWeaponSetRects() { }

	internal void 丅丞与业世七丂万丂(丛三丌丆业丝上丟丒 七与丈丟丐与丁丅丏) { }

}

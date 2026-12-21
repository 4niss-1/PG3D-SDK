namespace PGCompany.Armory.UI.CollectionViews;

internal sealed class ArmorySetCell : EndlessScrollCellDynamic
{
	[SerializeField]
	private ItemListUI _itemListUi; //Field offset: 0x48
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x50
	[SerializeField]
	private UILabel setNameLabel; //Field offset: 0x58
	[SerializeField]
	private UISprite setIcon; //Field offset: 0x60
	[SerializeField]
	private List<WidgetLayout> layouts; //Field offset: 0x68
	[SerializeField]
	private List<GameObject> enableIfSelected; //Field offset: 0x70
	[SerializeField]
	private List<GameObject> disableIfSelected; //Field offset: 0x78
	private 七丛专丕丙且丌业丂 丐丐丙丛丗丏丛七丐; //Field offset: 0x80

	public ArmorySetCell() { }

	public virtual void OnSelectStateUpdate() { }

	private void 丒丝专下专丐丛丛专() { }

	internal void 丘丅业丅不丑丟丗丟(七丛专丕丙且丌业丂 且丅丛丟且业丕丄丆) { }

}

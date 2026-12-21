//Type is in global namespace

internal sealed class LootBoxClanCellComponent : SPViewComponentBase
{
	public sealed class DevisionViewData
	{
		[SerializeField]
		internal 与丒丟三丆不不丙丗 division; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> gameObjects; //Field offset: 0x18

		public DevisionViewData() { }

	}

	[SerializeField]
	private InventoryItemView superLootBoxPintsView; //Field offset: 0x58
	[SerializeField]
	private InventoryItemView rankPointsView; //Field offset: 0x60
	[SerializeField]
	private GameObject enableIfNotSuperLootBox; //Field offset: 0x68
	[SerializeField]
	private GameObject enableIfSuperLootBox; //Field offset: 0x70
	[SerializeField]
	private GameObject enableIfBarFull; //Field offset: 0x78
	[SerializeField]
	private GameObject enableIfBarNotFull; //Field offset: 0x80
	[SerializeField]
	private UILabel _divisionLabel; //Field offset: 0x88
	[SerializeField]
	private UISprite _divisionSprite; //Field offset: 0x90
	[SerializeField]
	private GameObject lockedByDivision; //Field offset: 0x98
	[SerializeField]
	private UISprite _divisionLockedSprite; //Field offset: 0xA0
	[SerializeField]
	private UILabel _divisionLockedLabel; //Field offset: 0xA8
	[SerializeField]
	private UILabel _divisionLockedDescriptionLabel; //Field offset: 0xB0
	[SerializeField]
	private List<DevisionViewData> devisionViewDataList; //Field offset: 0xB8

	public LootBoxClanCellComponent() { }

	public void SetDivisionView(与丒丟三丆不不丙丗 世丗丐不业专丘万丒) { }

	public virtual void Setup(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

}

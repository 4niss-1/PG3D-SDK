namespace PGCompany;

internal class StoreItemEndlessScrollCell : EndlessScrollCell
{
	[SerializeField]
	private InventoryItemView _itemView; //Field offset: 0x50
	[SerializeField]
	private GameObject _selectableGO; //Field offset: 0x58
	[SerializeField]
	private InventoryItemView _price; //Field offset: 0x60
	[SerializeField]
	private GameObject _craftContainer; //Field offset: 0x68
	[SerializeField]
	private UILabel _craftCount; //Field offset: 0x70
	[SerializeField]
	private GameObject _canCraftContainer; //Field offset: 0x78
	[SerializeField]
	private GameObject _purchasedContainer; //Field offset: 0x80
	[SerializeField]
	private GameObject _equippedContainer; //Field offset: 0x88
	[SerializeField]
	private GameObject _craftedContainer; //Field offset: 0x90
	[SerializeField]
	private GameObject _lockContainer; //Field offset: 0x98
	[SerializeField]
	private UISprite _divisionSprite; //Field offset: 0xA0
	[SerializeField]
	private UITexture _lockTexture; //Field offset: 0xA8
	[SerializeField]
	private UITextureMasked _mainTexture; //Field offset: 0xB0
	[SerializeField]
	private UILabel clanLabel; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> enableOnMaxDivision; //Field offset: 0xC0
	[SerializeField]
	private List<GameObject> enableIfEmptyCell; //Field offset: 0xC8
	[Header("settings")]
	[SerializeField]
	private bool _lookAtItemState; //Field offset: 0xD0
	[SerializeField]
	private AssetBundlesCellView _assetBundlesCellView; //Field offset: 0xD8
	private 丗丑丆东丑世不丆丛 丝丑丏丂丄丒世丒丒; //Field offset: 0xE0
	[CompilerGenerated]
	private 丌丝专丆一丅丌丕下 <且万且七丟一丛丂丝>k__BackingField; //Field offset: 0xE8

	internal bool 下且三丆丕丁世丂丌
	{
		internal get { } //Length: 8
		internal set { } //Length: 317
	}

	internal 丌丝专丆一丅丌丕下 与上万丞丒专丟七丘
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private 七丗丛丁丗与三不万 世丆丆丑丐丌三且丝
	{
		private get { } //Length: 282
	}

	public StoreItemEndlessScrollCell() { }

	protected void OnDestroy() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	public virtual void OnSelectStateUpdate() { }

	[CompilerGenerated]
	private void 一丅丄丙三专丂丑丞(丌丝专丆一丅丌丕下 丒丂丐丘丂三丅丐丕) { }

	internal void 一丅丈丄丌一专丝丞() { }

	private void 丁世丌丕三丐专与与(且丒丘丈上下一上丙 丌丈丗丏丕三专丄专) { }

	[CompilerGenerated]
	internal 丌丝专丆一丅丌丕下 三东丕世上丆上且丙() { }

	internal void 丘丅业丅不丑丟丗丟(丌丝专丆一丅丌丕下 与丗丑丈七丙丁丟丂) { }

	internal bool 丙万丝丝丗丏丕丌丁() { }

	internal void 丙专丏业下一专丒上(bool 丒丂丐丘丂三丅丐丕) { }

	private 七丗丛丁丗与三不万 东丒上丆丒丑下丂业() { }

}

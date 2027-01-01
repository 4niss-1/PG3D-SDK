namespace Rilisoft;

[JsonConverter(typeof(业丐丏丞上丈一丑丙))]
public class OfferItem : ICloneable, IEquatable<OfferItem>, ISerializationCallbackReceiver, 丆丗三下丗丕一丄丌
{
	internal static List<OfferItem> _itemsPool; //Field offset: 0x0
	[SerializeField]
	private string _uniqueId; //Field offset: 0x10
	private Nullable<丝且世丝丐业丏丂丟> _priceInGems; //Field offset: 0x18
	private ItemRecord _record; //Field offset: 0x28
	private Nullable<ItemRarity> _rarity; //Field offset: 0x30
	private Nullable<bool> _stackable; //Field offset: 0x38
	[CompilerGenerated]
	private OfferItemType <Type>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <TemporaryWeaponId>k__BackingField; //Field offset: 0x48
	private Nullable<bool> _isKnownItem; //Field offset: 0x4C
	private Nullable<CategoryNames> _category; //Field offset: 0x50
	private 丝且世丝丐业丏丂丟 _countContainer; //Field offset: 0x58
	private 丕万丑丗丏丟万东丟 _price; //Field offset: 0x60
	private 丅万丟丂丆丙且一丂 _itemParams; //Field offset: 0x68

	internal Nullable<CategoryNames> Category
	{
		 get { } //Length: 180
	}

	internal int Count
	{
		 get { } //Length: 11
		 set { } //Length: 178
	}

	internal string Description
	{
		 get { } //Length: 73
	}

	internal Texture Icon
	{
		 get { } //Length: 461
	}

	internal string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool IsEquipment
	{
		 get { } //Length: 497
	}

	internal bool IsExists
	{
		 get { } //Length: 73
	}

	internal bool IsKnownItem
	{
		 get { } //Length: 167
	}

	internal bool IsStackable
	{
		 get { } //Length: 371
	}

	internal bool IsUniqueTypeItem
	{
		 get { } //Length: 108
	}

	internal 丅万丟丂丆丙且一丂 ItemParams
	{
		 get { } //Length: 211
	}

	internal Texture MiddleTexture
	{
		 get { } //Length: 473
	}

	internal string Name
	{
		 get { } //Length: 73
	}

	internal string NameDefault
	{
		 get { } //Length: 73
	}

	internal int PartsExists
	{
		 get { } //Length: 73
	}

	internal int PartsLeft
	{
		 get { } //Length: 73
	}

	internal int PriceInGems
	{
		 get { } //Length: 454
	}

	internal 丕万丑丗丏丟万东丟 PriceOfThisItem
	{
		 get { } //Length: 284
	}

	internal Nullable<ItemRarity> Rarity
	{
		 get { } //Length: 375
	}

	internal string ReadableCount
	{
		 get { } //Length: 73
	}

	internal ItemRecord Record
	{
		 get { } //Length: 115
	}

	internal Texture SimpleTexture
	{
		 get { } //Length: 76
	}

	internal int TemporaryWeaponId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Texture Texture
	{
		 get { } //Length: 76
	}

	internal int TotalPartsCount
	{
		 get { } //Length: 73
	}

	internal OfferItemType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public string UniqueId
	{
		 get { } //Length: 5
	}

	private static OfferItem() { }

	internal OfferItem() { }

	public OfferItem(string 且七丕丏丒丅丝七丑) { }

	private OfferItem(丝下业万丌专丙且东 东丐专业七下业丅世) { }

	internal OfferItem(int 丒丐丑万丝丗七丕丑) { }

	internal OfferItem(OfferItemType 丄丝丁下七上丆且丌, string 丘专丙丟丌下丝丈丂, int 东七丛七丆东不丛上 = 1) { }

	internal OfferItem(下丅上丐丆丁丄丒丗 丂一丈七丈丂且丂丑) { }

	public object Clone() { }

	public bool Equals(OfferItem 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	internal Nullable<CategoryNames> get_Category() { }

	internal int get_Count() { }

	internal string get_Description() { }

	internal Texture get_Icon() { }

	[CompilerGenerated]
	internal string get_Id() { }

	internal bool get_IsEquipment() { }

	internal bool get_IsExists() { }

	internal bool get_IsKnownItem() { }

	internal bool get_IsStackable() { }

	internal bool get_IsUniqueTypeItem() { }

	internal 丅万丟丂丆丙且一丂 get_ItemParams() { }

	internal Texture get_MiddleTexture() { }

	internal string get_Name() { }

	internal string get_NameDefault() { }

	internal int get_PartsExists() { }

	internal int get_PartsLeft() { }

	internal int get_PriceInGems() { }

	internal 丕万丑丗丏丟万东丟 get_PriceOfThisItem() { }

	internal Nullable<ItemRarity> get_Rarity() { }

	internal string get_ReadableCount() { }

	internal ItemRecord get_Record() { }

	internal Texture get_SimpleTexture() { }

	[CompilerGenerated]
	internal int get_TemporaryWeaponId() { }

	internal Texture get_Texture() { }

	internal int get_TotalPartsCount() { }

	[CompilerGenerated]
	internal OfferItemType get_Type() { }

	public string get_UniqueId() { }

	public override int GetHashCode() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	internal void set_Count(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void set_Id(string 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void set_TemporaryWeaponId(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void set_Type(OfferItemType 丁丗世下七丒丑丏丒) { }

	public override string ToString() { }

	internal T 一上丗丆丙丅丁业不() { }

	internal static OfferItem 丄丁七丛丆丒丞丐丟(string 且七丕丏丒丅丝七丑) { }

	internal void 丆丏丅上世专丙丁东() { }

	internal static void 丈丛丘七七丕与丂丘(OfferItem 丂一丈七丈丂且丂丑) { }

	internal static OfferItem 丏三丄丌与丝丗丗丆(OfferItemType 丝下专丂下与丛东丏, string 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘) { }

	internal static OfferItem 丏三丄丌与丝丗丗丆(int 丒丐丑万丝丗七丕丑, int 丘丙丝与专丆东丞丘) { }

	internal static OfferItem 丏三丄丌与丝丗丗丆(string 且七丕丏丒丅丝七丑) { }

	internal OfferItem 专上丌丕与七东丞七(OfferItemType 丝下专丂下与丛东丏, string 不丟丏丑丆丄丝丛丑, int 东七丛七丆东不丛上 = 1) { }

	private OfferItem 专上丌丕与七东丞七(丝下业万丌专丙且东 东丐专业七下业丅世) { }

	private static string 专丟丆七丁丗世丕丝(OfferItem 丂一丈七丈丂且丂丑) { }

	internal static List<OfferItem> 丘丕专下一且丕丛丝(string 且七丕丏丒丅丝七丑, char 丗下且三专七丅丌丕 = ,) { }

	internal decimal 丝丑丞与丈丁丞丒下() { }

	internal 丅万丟丂丆丙且一丂 丝丛丞丙七上丟丅丘() { }

}

namespace Rilisoft;

[JsonConverter(typeof(丕世丆丄丙丐丏丕丈))]
public class OfferItem : ICloneable, IEquatable<OfferItem>, ISerializationCallbackReceiver, 丝丂万丆丘东下丘丅
{
	internal static List<OfferItem> _itemsPool; //Field offset: 0x0
	[SerializeField]
	private string _uniqueId; //Field offset: 0x10
	private Nullable<丅丂丈丄丆丟专丟万> _priceInGems; //Field offset: 0x18
	private ItemRecord _record; //Field offset: 0x28
	private Nullable<ItemRarity> _rarity; //Field offset: 0x30
	private Nullable<Boolean> _stackable; //Field offset: 0x38
	[CompilerGenerated]
	private OfferItemType <Type>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <TemporaryWeaponId>k__BackingField; //Field offset: 0x48
	private Nullable<Boolean> _isKnownItem; //Field offset: 0x4C
	private Nullable<CategoryNames> _category; //Field offset: 0x50
	private 丅丂丈丄丆丟专丟万 _countContainer; //Field offset: 0x58
	private 丘东丏不丟七丌一一 _price; //Field offset: 0x60
	private 七丗丛丁丗与三不万 _itemParams; //Field offset: 0x68

	internal Nullable<CategoryNames> Category
	{
		internal get { } //Length: 180
	}

	internal int Count
	{
		internal get { } //Length: 11
		internal set { } //Length: 178
	}

	internal string Description
	{
		internal get { } //Length: 73
	}

	internal Texture Icon
	{
		internal get { } //Length: 461
	}

	internal string Id
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool IsEquipment
	{
		internal get { } //Length: 497
	}

	internal bool IsExists
	{
		internal get { } //Length: 73
	}

	internal bool IsKnownItem
	{
		internal get { } //Length: 167
	}

	internal bool IsStackable
	{
		internal get { } //Length: 371
	}

	internal bool IsUniqueTypeItem
	{
		internal get { } //Length: 108
	}

	internal 七丗丛丁丗与三不万 ItemParams
	{
		internal get { } //Length: 211
	}

	internal Texture MiddleTexture
	{
		internal get { } //Length: 473
	}

	internal string Name
	{
		internal get { } //Length: 73
	}

	internal string NameDefault
	{
		internal get { } //Length: 73
	}

	internal int PartsExists
	{
		internal get { } //Length: 73
	}

	internal int PartsLeft
	{
		internal get { } //Length: 73
	}

	internal int PriceInGems
	{
		internal get { } //Length: 454
	}

	internal 丘东丏不丟七丌一一 PriceOfThisItem
	{
		internal get { } //Length: 284
	}

	internal Nullable<ItemRarity> Rarity
	{
		internal get { } //Length: 375
	}

	internal string ReadableCount
	{
		internal get { } //Length: 73
	}

	internal ItemRecord Record
	{
		internal get { } //Length: 115
	}

	internal Texture SimpleTexture
	{
		internal get { } //Length: 76
	}

	internal int TemporaryWeaponId
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Texture Texture
	{
		internal get { } //Length: 76
	}

	internal int TotalPartsCount
	{
		internal get { } //Length: 73
	}

	internal OfferItemType Type
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public string UniqueId
	{
		 get { } //Length: 5
	}

	private static OfferItem() { }

	internal OfferItem() { }

	public OfferItem(string 丂丙丞丄丗丌丗丆业) { }

	private OfferItem(丙东丕世业丝世三万 与丅万七丟与三丐丄) { }

	internal OfferItem(int 丄三东丂丘丅丅丄一) { }

	internal OfferItem(OfferItemType 一万丌丟一丐下丈万, string 丅丅丈东三丈且东世, int 丁丕丁丂丈丒不三丄 = 1) { }

	internal OfferItem(一丟丙与丝丛不丈且 丂丛且丒且丈上不东) { }

	public override object Clone() { }

	public override bool Equals(OfferItem 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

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

	internal 七丗丛丁丗与三不万 get_ItemParams() { }

	internal Texture get_MiddleTexture() { }

	internal string get_Name() { }

	internal string get_NameDefault() { }

	internal int get_PartsExists() { }

	internal int get_PartsLeft() { }

	internal int get_PriceInGems() { }

	internal 丘东丏不丟七丌一一 get_PriceOfThisItem() { }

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

	public virtual int GetHashCode() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal void set_Count(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_Id(string 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_TemporaryWeaponId(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_Type(OfferItemType 丒丂丐丘丂三丅丐丕) { }

	public virtual string ToString() { }

	internal T 丁丄丆丐丛丁且丄丏() { }

	internal OfferItem 万下丈丈丈丕丒七与(OfferItemType 丟丆丆丐丝丙万丑且, string 丅丐丝与一丌丛丑丒, int 丁丕丁丂丈丒不三丄 = 1) { }

	private OfferItem 万下丈丈丈丕丒七与(丙东丕世业丝世三万 与丅万七丟与三丐丄) { }

	internal 七丗丛丁丗与三不万 三丗世下上万丆丝三() { }

	internal static void 不一丌丑丑丅上七一(OfferItem 丂丛且丒且丈上不东) { }

	internal void 与不丛丗丐且丆万与() { }

	internal decimal 丕丕丅丐丞丏一丘丁() { }

	internal static OfferItem 丘业七丄丆丈丌丒七(string 丂丙丞丄丗丌丗丆业) { }

	internal static OfferItem 丙一且丏业世丁丈丁(OfferItemType 丟丆丆丐丝丙万丑且, string 丅丐丝与一丌丛丑丒, int 世丟下丝万丆丂且与) { }

	internal static OfferItem 丙一且丏业世丁丈丁(int 丄三东丂丘丅丅丄一, int 世丟下丝万丆丂且与) { }

	internal static OfferItem 丙一且丏业世丁丈丁(string 丂丙丞丄丗丌丗丆业) { }

	internal static List<OfferItem> 东且丘东下业专丄丅(string 丂丙丞丄丗丌丗丆业, char 丆业不丞丘丒丆下且 = ,) { }

	private static string 丞下下丐下丕下丙丏(OfferItem 丂丛且丒且丈上不东) { }

}

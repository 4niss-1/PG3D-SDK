//Type is in global namespace

public class ClanItem
{
	private 丛东下一丂丈与东丂<Texture> _backgroundTexture; //Field offset: 0x10
	[SerializeField]
	private int _count; //Field offset: 0x18
	[SerializeField]
	private string _id; //Field offset: 0x20
	private 丛东下一丂丈与东丂<ItemRarity> _rarity; //Field offset: 0x28
	[SerializeField]
	private int _sortOrder; //Field offset: 0x30
	private 丛东下一丂丈与东丂<Texture> _texture; //Field offset: 0x38
	[SerializeField]
	private ClanItemType _type; //Field offset: 0x40
	private bool _isDefaultItem; //Field offset: 0x44

	public Texture BackgroundTexture
	{
		 get { } //Length: 68
	}

	public int Count
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public string Id
	{
		 get { } //Length: 5
	}

	public bool IsCrafted
	{
		 get { } //Length: 100
	}

	public bool IsDefault
	{
		 get { } //Length: 5
	}

	public string LocalizedName
	{
		 get { } //Length: 596
	}

	internal ItemRarity Rarity
	{
		 get { } //Length: 68
	}

	public int SortOrder
	{
		 get { } //Length: 4
	}

	public Texture Texture
	{
		 get { } //Length: 68
	}

	public ClanItemType Type
	{
		 get { } //Length: 4
	}

	public ClanItem() { }

	public ClanItem(ClanItemType 丝下专丂下与丛东丏, string 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘 = 1, int 丆丆丗丏丞万丅不丗 = 0) { }

	public Texture get_BackgroundTexture() { }

	public int get_Count() { }

	public string get_Id() { }

	public bool get_IsCrafted() { }

	public bool get_IsDefault() { }

	public string get_LocalizedName() { }

	internal ItemRarity get_Rarity() { }

	public int get_SortOrder() { }

	public Texture get_Texture() { }

	public ClanItemType get_Type() { }

	public void set_Count(int 丁丗世下七丒丑丏丒) { }

	public override string ToString() { }

	[CompilerGenerated]
	private Texture 丈一丞丂丞丄丄丌丙() { }

	[CompilerGenerated]
	private Texture 三业丄丛丟一丆丝且() { }

	private static ItemRarity 丒丙丞丆丁且东丅丕(ClanItem 丂一丈七丈丂且丂丑) { }

	private static Texture 专三且丈丑丒且三上(ClanItem 丂一丈七丈丂且丂丑) { }

	private static Texture 世丏丐丆不不且丘丞(ClanItem 丂一丈七丈丂且丂丑) { }

	[CompilerGenerated]
	private ItemRarity 丞一一东三业不下且() { }

}

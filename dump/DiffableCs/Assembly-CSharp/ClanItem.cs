//Type is in global namespace

public class ClanItem
{
	private 丈一七七丂三丐东丆<Texture> _backgroundTexture; //Field offset: 0x10
	[SerializeField]
	private int _count; //Field offset: 0x18
	[SerializeField]
	private string _id; //Field offset: 0x20
	private 丈一七七丂三丐东丆<ItemRarity> _rarity; //Field offset: 0x28
	[SerializeField]
	private int _sortOrder; //Field offset: 0x30
	private 丈一七七丂三丐东丆<Texture> _texture; //Field offset: 0x38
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
		internal get { } //Length: 68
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

	public ClanItem(ClanItemType 丟丆丆丐丝丙万丑且, string 丅丐丝与一丌丛丑丒, int 世丟下丝万丆丂且与 = 1, int 世丅丂丕且丗丐且丈 = 0) { }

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

	public void set_Count(int 丒丂丐丘丂三丅丐丕) { }

	public virtual string ToString() { }

	[CompilerGenerated]
	private ItemRarity 万三丟丞东不丄且丗() { }

	private static Texture 下专下丆上丅丟且丌(ClanItem 丂丛且丒且丈上不东) { }

	private static ItemRarity 专丈丐丒下丞丕丏丒(ClanItem 丂丛且丒且丈上不东) { }

	[CompilerGenerated]
	private Texture 且三丘东丑专丟丒三() { }

	[CompilerGenerated]
	private Texture 丝丏丈一一丂丟丛丞() { }

	private static Texture 丝丒丘丐丐业丗丅丗(ClanItem 丂丛且丒且丈上不东) { }

}

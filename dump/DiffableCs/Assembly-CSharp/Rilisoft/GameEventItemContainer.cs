namespace Rilisoft;

public class GameEventItemContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItem, bool> <>9__23_0; //Field offset: 0x8
		public static Func<GameEventItem, bool> <>9__25_0; //Field offset: 0x10
		public static Func<GameEventItem, float> <>9__28_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 上世丂丐丛丒下丟丒(GameEventItem i) { }

		internal bool 与丅丘万不丆丐丑与(GameEventItem i) { }

		internal float 且丝丅丗丞七丁丕与(GameEventItem item) { }

	}

	private List<GameEventItem> _allItems; //Field offset: 0x10
	private GameEventItem _choisedItem; //Field offset: 0x18
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private GameEventItemContainerData _data; //Field offset: 0x20

	public List<GameEventItem> AllItems
	{
		 get { } //Length: 5
	}

	public bool AnyItemAvailableToDrop
	{
		 get { } //Length: 273
	}

	public List<GameEventItem> AvailableToDropItems
	{
		 get { } //Length: 300
	}

	public GameEventItemContainerContentType ContentType
	{
		 get { } //Length: 26
	}

	public 专业丝丛丈丄丟上丛 DropCategory
	{
		 get { } //Length: 26
	}

	public float DropChance
	{
		 get { } //Length: 28
	}

	public GameEventContainerDropType DropType
	{
		 get { } //Length: 26
	}

	public int Id
	{
		 get { } //Length: 26
	}

	public bool PityHiw
	{
		 get { } //Length: 27
	}

	public bool PityOnly
	{
		 get { } //Length: 27
	}

	public Nullable<float> PityWeight
	{
		 get { } //Length: 27
	}

	public GameEventItemContainer(GameEventItemContainerData 七上业丄丙七三丏下) { }

	public List<GameEventItem> get_AllItems() { }

	public bool get_AnyItemAvailableToDrop() { }

	public List<GameEventItem> get_AvailableToDropItems() { }

	public GameEventItemContainerContentType get_ContentType() { }

	public 专业丝丛丈丄丟上丛 get_DropCategory() { }

	public float get_DropChance() { }

	public GameEventContainerDropType get_DropType() { }

	public int get_Id() { }

	public bool get_PityHiw() { }

	public bool get_PityOnly() { }

	public Nullable<float> get_PityWeight() { }

	public override string ToString() { }

	public void 丅丁世三业丝丏世东() { }

	public GameEventItem 不万丙丙丂丈万专丘() { }

	public void 丞丏丈不七丞七丗丝(GameEventItemContainerData 七上业丄丙七三丏下) { }

}

namespace Rilisoft;

public class GameEventItemContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItem, Boolean> <>9__19_0; //Field offset: 0x8
		public static Func<GameEventItem, Boolean> <>9__21_0; //Field offset: 0x10
		public static Func<GameEventItem, Single> <>9__24_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 上丏世丅专七丛专与(GameEventItem i) { }

		internal float 丑丗丛丂下东丙丁丟(GameEventItem item) { }

		internal bool 丟丐丞且丒丄七七丏(GameEventItem i) { }

	}

	private List<GameEventItem> _allItems; //Field offset: 0x10
	private GameEventItem _choisedItem; //Field offset: 0x18
	[SerializeField]
	[丟世世三下一七丆丄]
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

	public 世丑专丞丆世与东且 DropCategory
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

	public Nullable<Single> PityWeight
	{
		 get { } //Length: 27
	}

	public GameEventItemContainer(GameEventItemContainerData 业丑丞世丝丟丞丂丕) { }

	public List<GameEventItem> get_AllItems() { }

	public bool get_AnyItemAvailableToDrop() { }

	public List<GameEventItem> get_AvailableToDropItems() { }

	public GameEventItemContainerContentType get_ContentType() { }

	public 世丑专丞丆世与东且 get_DropCategory() { }

	public float get_DropChance() { }

	public GameEventContainerDropType get_DropType() { }

	public int get_Id() { }

	public Nullable<Single> get_PityWeight() { }

	public virtual string ToString() { }

	public void 丌丂丝三丁丆万丑且(GameEventItemContainerData 业丑丞世丝丟丞丂丕) { }

	public GameEventItem 丗丆一丛东丐世丟丁() { }

	public void 丝丏丈丏丂丛与丅三() { }

}

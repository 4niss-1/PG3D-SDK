namespace Rilisoft;

public abstract class 丑七丙不丈丑丈丂丑
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemContainer, bool> <>9__41_0; //Field offset: 0x8
		public static Func<GameEventItemContainer, int> <>9__102_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 东业丒丆丄一万丈万(GameEventItemContainer c) { }

		internal bool 丞专东丛丘丆丟丅丘(GameEventItemContainer c) { }

	}

	public class ChestProgressDataObject : ISerializationCallbackReceiver
	{
		[SerializeField]
		private int _freeSpinTimerStart; //Field offset: 0x10
		[SerializeField]
		public List<int> ContainersPositions; //Field offset: 0x18
		[SerializeField]
		public int CurrentLap; //Field offset: 0x20
		[SerializeField]
		public List<int> DropContainersHistory; //Field offset: 0x28
		[SerializeField]
		public List<int> DroppedContainers; //Field offset: 0x30
		[SerializeField]
		public List<int> ExcludeContainers; //Field offset: 0x38
		[SerializeField]
		public bool LastLapRewardGetted; //Field offset: 0x40
		[SerializeField]
		public int LastResetTime; //Field offset: 0x44
		[SerializeField]
		public int ResetInterval; //Field offset: 0x48
		[SerializeField]
		public int SpinsCount; //Field offset: 0x4C

		public Nullable<DateTime> FreeSpinTimerStartAt
		{
			 get { } //Length: 165
			 set { } //Length: 293
		}

		public ChestProgressDataObject() { }

		public Nullable<DateTime> get_FreeSpinTimerStartAt() { }

		public void OnAfterDeserialize() { }

		public void OnBeforeSerialize() { }

		public void set_FreeSpinTimerStartAt(Nullable<DateTime> 丁丗世下七丒丑丏丒) { }

		internal Dictionary<string, object> 一一丟丑东丆丐东丄() { }

		internal static ChestProgressDataObject 丄三丅丗且万丌业丘(Dictionary<string, object> 丏七丝丂万业丙丐专) { }

		internal Dictionary<string, object> 上下丈丒丌与东丑不() { }

		internal ChestProgressDataObject 且丞世不下下丁丑丟() { }

		internal static Dictionary<string, object> 丙丄丝丛三上丞专丆(GameEventType 专丂丞丒三下东丂上, ChestProgressDataObject 丛专业专一丑七丕一, ChestProgressDataObject 丄丗专丝不三三丌丄) { }

		internal ChestProgressDataObject 丟不万丌丁丆专丘丏() { }

	}

	public enum SpinRule
	{
		Default = 0,
		Dice = 1,
	}

	[CompilerGenerated]
	private sealed class 丂世且丅且丛丙丁专
	{
		public int containerId; //Field offset: 0x10

		public 丂世且丅且丛丙丁专() { }

		internal bool 与世丌丁丅丅丟丞丂(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 专三丐丗丟丗丄东丟
	{
		public GameEventItemContainer container; //Field offset: 0x10

		public 专三丐丗丟丗丄东丟() { }

		internal bool 业丝丝丘丆丐丙丐丁(GameEventItemContainerData d) { }

	}

	internal const int 丞七丒丈丂丛不下丅; //Field offset: 0x0
	internal const int 不丆一丈不且丝丟丐; //Field offset: 0x0
	internal const string 丘丆与丂丛下丞丌上; //Field offset: 0x0
	internal const string 万东丘丄丛丂下丞丕; //Field offset: 0x0
	internal const string 丄七业且下丑东丒下; //Field offset: 0x0
	private static readonly string 丈丁丒丘丌一丏丁世; //Field offset: 0x0
	internal const int 丏丟东七上不丕丟丌; //Field offset: 0x0
	internal const int 东丕上且专丟三丟一; //Field offset: 0x0
	internal const int 且不业万且丅丏丑丌; //Field offset: 0x0
	internal const string 东丛世东丘世丐丒不; //Field offset: 0x0
	private List<GameEventItemContainer> 丏丒丏丏世上丘丝丂; //Field offset: 0x10
	private GameEventChestData 丂东丈丒丑丄业且且; //Field offset: 0x18
	private ChestProgressDataObject 且与东丝不丅与七丝; //Field offset: 0x20
	private 丝且世丝丐业丏丂丟 丞丅丑丑丆上不丘三; //Field offset: 0x28
	private 丝且世丝丐业丏丂丟 三丄丑丕丄丌丌丑下; //Field offset: 0x30
	[CompilerGenerated]
	private string <不七丂丗丂下业世丈>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <丁丗丈专丁丁七业三>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <不丞且丐丂专丟丕上>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <丂丂丕丘世且丑丏丏>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private GameEventItem <丅丅丐业丈一一丙丌>k__BackingField; //Field offset: 0x58

	public int 丂世丟丝三丝丑与丘
	{
		 get { } //Length: 11
	}

	public bool 丂丝丂不且与上丁不
	{
		 get { } //Length: 275
	}

	public bool 七专丆丆七丑七不东
	{
		 get { } //Length: 33
	}

	protected ChestProgressDataObject 七丝丑丟与丂上丘世
	{
		 get { } //Length: 5
	}

	public Nullable<TimeSpan> 丄丂丙专七丌丗不丘
	{
		 get { } //Length: 650
	}

	public GameEventChestData 丄丛丕丂东丟丅且万
	{
		 get { } //Length: 5
	}

	public Nullable<DateTime> 丅丁丞东丆丏丝专且
	{
		 get { } //Length: 36
	}

	public int 丅丂丌专与丑丄丂丌
	{
		 get { } //Length: 29
	}

	public int 丅业三丌丐东丘丈丙
	{
		 get { } //Length: 29
	}

	public abstract List<GameEventItemContainer> 丆丙丟丌三不丌下丒
	{
		 get { } //Length: 0
	}

	public virtual List<GameEventItemContainer> 丆东丌一专丕三一丈
	{
		 get { } //Length: 77
	}

	public bool 万上丈丌丐丟七丌丗
	{
		 get { } //Length: 431
		 set { } //Length: 3
	}

	public int 万丌丒丄丟万丏业上
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int 丈丁三世丐不丄丒丂
	{
		 get { } //Length: 11
	}

	public SpinRule 丈丒丐丆丐丑丏丐丘
	{
		 get { } //Length: 29
	}

	public Nullable<DateTime> 三丟丙丐丏七丆丛世
	{
		 get { } //Length: 36
	}

	internal abstract 丕万丑丗丏丟万东丟 上丒丟丆一上丅万丘
	{
		 get { } //Length: 0
	}

	internal List<GameEventItemContainer> 丌丑东与丁东万丑丗
	{
		 get { } //Length: 433
	}

	public string 丑且丌一不丘万丘丆
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual string 丒丐丛丅丁上专丝丂
	{
		 get { } //Length: 408
	}

	public string 丒丝丄丗东丕丈业万
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool 丗一丟一与丝丝与世
	{
		 get { } //Length: 31
	}

	public string 丗丆七丞丕不世丂丏
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Nullable<TimeSpan> 丕丆丂丕且且丐上下
	{
		 get { } //Length: 510
	}

	internal 丕万丑丗丏丟万东丟 丕专世下丕丒七一丂
	{
		 get { } //Length: 30
	}

	public bool 世三丒业丗且丞一专
	{
		 get { } //Length: 90
	}

	public virtual bool 丙丅下丗上丟三专万
	{
		 get { } //Length: 31
	}

	internal ChestProgressDataObject 业丁丈丏丁丞三丄丕
	{
		 get { } //Length: 5
	}

	public Nullable<DateTime> 业丏丅丄上丘丝丞丐
	{
		 get { } //Length: 180
		 set { } //Length: 312
	}

	public Texture 丛丟东世丈三不上丘
	{
		 get { } //Length: 472
	}

	public GameEventItem 丝丂丕世万且丅七丑
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int 丝丒丂丌一丒丄下东
	{
		 get { } //Length: 26
	}

	private static 丑七丙不丈丑丈丂丑() { }

	protected 丑七丙不丈丑丈丂丑() { }

	public int 一世丄丒三丑不丗丆() { }

	public void 丁丅丕一丂七三下丑(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丁丏万专三丑不丙万(GameEventItem 丁丗世下七丒丑丏丒) { }

	internal static int 丁丕丒业丙万丙丆丟(string 七丈丄丈丆万一丁七) { }

	[CompilerGenerated]
	public string 丂下且三丐三一丄七() { }

	public Nullable<TimeSpan> 丂丟丄丞专丅丌丕丄() { }

	public virtual void 七丁丞丞世不一丄一() { }

	public void 丄丅丑丒丝世下丏丌() { }

	public Texture 丄丈上万丞世万丄丘() { }

	public abstract List<GameEventItemContainer> 丄东丗丈七三万丏七() { }

	public virtual void 丅丁世三业丝丏世东() { }

	internal static string 丅丆七丕丄丅丌丞丒(int 不丟丏丑丆丄丝丛丑) { }

	[CompilerGenerated]
	public string 丅丆丒丑丒丝丅丐丈() { }

	public virtual List<GameEventItemContainer> 丅三丅丐丗东与三丛() { }

	public bool 丅丝七丑七丟丕丛丐(Nullable<long> 下丛丟三不上丘丑丒 = null) { }

	public void 丈丄一丁丆丕专丄丟(Nullable<DateTime> 丁丗世下七丒丑丏丒) { }

	public void 丈丄一丄丕且丈丟丆(丈丒丐丆丐丑丏丐丘 与上丂丒世丒丆三世, int 丑丏丟丞且丐丙丒专) { }

	public bool 丈下丞丞上上万万业() { }

	internal static string 丈丗不丟万丗丟丑丈(int 丕且丑丂丟丆丒丞七) { }

	internal 丕万丑丗丏丟万东丟 丈丙丘业丈世丙丞丁() { }

	public bool 上上与下丏丈丆丘丆() { }

	public virtual bool 上不丛丏丞业丙丗不() { }

	internal static Texture 下丒且丗丄丞专丁且(string 七丈丄丈丆万一丁七) { }

	public SpinRule 下丞丌丞丄下丟丆丑() { }

	public bool 丌七丐三丟丟业丈专(Nullable<丈丒丐丆丐丑丏丐丘> 与上丂丒世丒丆三世 = null) { }

	[CompilerGenerated]
	private void 丌丆下丆丞丞丂下且(string 丁丗世下七丒丑丏丒) { }

	public Nullable<DateTime> 丌丞三丆丗丌一丛丄() { }

	public bool 不丂丝丙丕丌丐业七() { }

	internal ChestProgressDataObject 不丅丘丞不业丙丌丄() { }

	public Nullable<TimeSpan> 不丌丂丂丁丗专东丕() { }

	public static SpinRule 与上丙万丛东专丄丞(string 丝丑丙业一丑世丑丕) { }

	[CompilerGenerated]
	private void 与丗丞与丝丁丟丌丒(string 丁丗世下七丒丑丏丒) { }

	public bool 与丘丝与丝丙丄世三(int 丑丏丟丞且丐丙丒专 = 1) { }

	internal abstract 丕万丑丗丏丟万东丟 丐丂下一丏万下丙丐() { }

	public virtual void 丑不一业业一七下丙() { }

	public void 丑不三丞丂丞下丟丐(丈丒丐丆丐丑丏丐丘 与上丂丒世丒丆三世, int 丑丏丟丞且丐丙丒专) { }

	public int 专一丏丐上不上专上() { }

	public virtual string 专丒丕丙丏与丒丆业() { }

	internal static string 专丘丟一丟丏专丞丄(int 丕且丑丂丟丆丒丞七) { }

	internal static string 且丟丁丘七丏丛万丂(int 丕且丑丂丟丆丒丞七) { }

	public int 丕上万东丗丗丙丕丙() { }

	[CompilerGenerated]
	private void 丕世丄丟七丌业丄丏(string 丁丗世下七丒丑丏丒) { }

	public GameEventItemContainer 世七丑丘世丑东丌与(int 万且万丙丛丂丘丗不) { }

	public GameEventItemContainer 世七丑丘世丑东丌与(GameEventItem 丂一丈七丈丂且丂丑) { }

	public GameEventChestData 世丘七万丛丅七丒下() { }

	protected ChestProgressDataObject 世东丑丗东丐下丂丘() { }

	public bool 丘丒丘下业下专专七() { }

	public virtual void 丘丙丅下丝丕七世丗() { }

	internal List<GameEventItemContainer> 丙丏一万丁丛丛丕丈() { }

	public int 丙且丟丂丐丝七丟一() { }

	public bool 业丌丐丕丛丂丂上一() { }

	[CompilerGenerated]
	public GameEventItem 业丛丞东且万一丐丙() { }

	public void 东与丁一东专东丂三(Nullable<bool> 专丑丈丒丛丆丄七丑 = null) { }

	public Nullable<DateTime> 东丏丂丈三丑丐丆下() { }

	[CompilerGenerated]
	public int 东丝丂业丗丐三不丞() { }

	public int 丝丈且丗丑东丈丆七(Nullable<丈丒丐丆丐丑丏丐丘> 与上丂丒世丒丆三世 = null) { }

	internal 丅万丟丂丆丙且一丂 丝丛丞丙七上丟丅丘() { }

	[CompilerGenerated]
	private void 丝丟丒下业丈业丒丁(int 丁丗世下七丒丑丏丒) { }

	public Nullable<DateTime> 丞丌丛丝丗丛丈且上() { }

	public virtual void 丞丏丈不七丞七丗丝(GameEventChestData 与东丌丁丂丈不七丌, string 丏不万丌万丄丁世万, int 丒丈丛丒丈与丏丗下) { }

	public bool 丞世丑丟业丑不专丆() { }

	public int 丟丅丒丑丞丏专丛丁() { }

	[CompilerGenerated]
	public string 丟丅丞丟与丙丘七丝() { }

}

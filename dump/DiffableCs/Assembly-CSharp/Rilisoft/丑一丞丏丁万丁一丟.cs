namespace Rilisoft;

public abstract class 丑一丞丏丁万丁一丟
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemContainer, Int32> <>9__100_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丐丁且下丝丁与丁丂(GameEventItemContainer c) { }

	}

	internal class ChestProgressDataObject : ISerializationCallbackReceiver
	{
		[SerializeField]
		private int _freeSpinTimerStart; //Field offset: 0x10
		[SerializeField]
		public List<Int32> ContainersPositions; //Field offset: 0x18
		[SerializeField]
		public int CurrentLap; //Field offset: 0x20
		[SerializeField]
		public List<Int32> DropContainersHistory; //Field offset: 0x28
		[SerializeField]
		public List<Int32> DroppedContainers; //Field offset: 0x30
		[SerializeField]
		public List<Int32> ExcludeContainers; //Field offset: 0x38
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

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		public void set_FreeSpinTimerStartAt(Nullable<DateTime> 丒丂丐丘丂三丅丐丕) { }

		internal Dictionary<String, Object> 丁丐丗丞下上丝丌且() { }

		internal Dictionary<String, Object> 丅丑丒丑与世丏丟丞() { }

		internal static ChestProgressDataObject 丈万一丏专丞丞丞丛(Dictionary<String, Object> 世丗丘业三丙丅丌丝) { }

		internal ChestProgressDataObject 上丁丑丏丐丂万丆世() { }

		internal ChestProgressDataObject 丗业丝三丝丌丈七丕() { }

		internal static Dictionary<String, Object> 丞上丑上不不丛一上(GameEventType 上丏七三丗世丗与丐, ChestProgressDataObject 丟丘东万丂上丙丂不, ChestProgressDataObject 万七丗丞丕丟七丘丘) { }

	}

	internal enum SpinRule : int
	{
		Default = 0,
		Dice = 1,
	}

	[CompilerGenerated]
	private sealed class 丈丘丄丐东且三丄丁
	{
		public int containerId; //Field offset: 0x10

		public 丈丘丄丐东且三丄丁() { }

		internal bool 世丑丄专丂丝丒丗丛(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丘不与丂丏丝丄丑与
	{
		public GameEventItemContainer container; //Field offset: 0x10

		public 丘不与丂丏丝丄丑与() { }

		internal bool 丂丏三业丂上丂与万(GameEventItemContainerData d) { }

	}

	internal const int 丙丞东丕专上丆与丕; //Field offset: 0x0
	internal const int 丐东丏且丕上三专不; //Field offset: 0x0
	internal const string 丆丅下丄丄丅丄七丞; //Field offset: 0x0
	internal const string 丅上丕丙专丐上丂丅; //Field offset: 0x0
	internal const string 丏世下丟丕且与专丙; //Field offset: 0x0
	private static readonly string 丟七与三丂丟丅业万; //Field offset: 0x0
	internal const int 丕丄与东丂丄上丈且; //Field offset: 0x0
	internal const int 世与丑丞丒三与丒东; //Field offset: 0x0
	internal const int 一不丟丈三丝丞丑丑; //Field offset: 0x0
	internal const string 丈丆丕万万丞丒业丑; //Field offset: 0x0
	private List<GameEventItemContainer> 丐万丐丒丌丌丗丛与; //Field offset: 0x10
	private GameEventChestData 且丈丈七一东丏一上; //Field offset: 0x18
	private ChestProgressDataObject 丝丝七丅东丆下丛丗; //Field offset: 0x20
	private 丅丂丈丄丆丟专丟万 业万七不专丐丅七丛; //Field offset: 0x28
	private 丅丂丈丄丆丟专丟万 丆丌丝世专下丌丁丄; //Field offset: 0x30
	[CompilerGenerated]
	private string <丟丘丄丛七与丄与丄>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <丘丝且丛丅专丈丟丗>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <丙万丘专三丄丌丁丏>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <东丏丝丕且丄丑丝丂>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private GameEventItem <丕丐丆世丑丟丒丑丘>k__BackingField; //Field offset: 0x58

	public override string 丁丙丛不丏三万丙业
	{
		 get { } //Length: 408
	}

	public int 丂且专丘丈丙丒专丒
	{
		 get { } //Length: 29
	}

	public bool 丄丁丕丁七丁丙丅丐
	{
		 get { } //Length: 431
		 set { } //Length: 3
	}

	internal ChestProgressDataObject 丅丐与下丟不丑且丏
	{
		internal get { } //Length: 5
	}

	public GameEventChestData 丅世丗丈东丌丏丑丛
	{
		 get { } //Length: 5
	}

	public Nullable<TimeSpan> 丅丝丒丙丙丄丏丒丞
	{
		 get { } //Length: 510
	}

	public private GameEventItem 丅丝丛丄丝下丘七丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string 万与三不丐丑丗上丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Nullable<DateTime> 万丕与丗三丛丝业东
	{
		 get { } //Length: 36
	}

	public bool 三专丄丅与专丗上丘
	{
		 get { } //Length: 426
	}

	public bool 上丏丟丛丒丌与丛丆
	{
		 get { } //Length: 33
	}

	public private int 上丒丕丙丝上且丄且
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Nullable<DateTime> 上丘万丂丐丗东上世
	{
		 get { } //Length: 36
	}

	public abstract List<GameEventItemContainer> 上丙丘丐丂不丞专丐
	{
		 get { } //Length: 0
	}

	public int 下丐丙丒丂丑丄丟丗
	{
		 get { } //Length: 26
	}

	protected ChestProgressDataObject 丌丑与丆不丄丂丕万
	{
		 get { } //Length: 5
	}

	public private string 丏丕且丞与丘丟三丕
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override List<GameEventItemContainer> 丒丂与下不丌丕丘万
	{
		 get { } //Length: 77
	}

	public SpinRule 丗七丘丈丞业丕世丏
	{
		 get { } //Length: 29
	}

	public Nullable<TimeSpan> 丗下七丑且下丕丙丗
	{
		 get { } //Length: 650
	}

	public override bool 且丏丒丟丞丂丑丞丅
	{
		 get { } //Length: 7
	}

	public int 且专丄三上世与下下
	{
		 get { } //Length: 29
	}

	internal abstract 丘东丏不丟七丌一一 丕丘丗丏丙丈下丒丌
	{
		internal get { } //Length: 0
	}

	public int 世万丅丒不丄丁丘七
	{
		 get { } //Length: 11
	}

	public Texture 世丕丁七丞丑丗丐丒
	{
		 get { } //Length: 474
	}

	public Nullable<DateTime> 丙丂上上丙丆丐丙丁
	{
		 get { } //Length: 180
		 set { } //Length: 312
	}

	public private string 业专丑丆丆丝上丐丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int 丛丟丆丏丈万丅万丕
	{
		 get { } //Length: 11
	}

	internal 丘东丏不丟七丌一一 东丙丘不东丄丟万东
	{
		internal get { } //Length: 30
	}

	public bool 东丛专丅业丑丅丑东
	{
		 get { } //Length: 275
	}

	public bool 丞丑丌丆下丆丆丅丏
	{
		 get { } //Length: 90
	}

	private static 丑一丞丏丁万丁一丟() { }

	protected 丑一丞丏丁万丁一丟() { }

	public void 丁丞三万丅丟丐丆与(Nullable<Boolean> 不丝丝丒专丆丞业一 = null) { }

	internal static string 丂与七不世丄丒丕丕(int 万上业丂丘下业丝专) { }

	[CompilerGenerated]
	private void 丄丂丅丌一业七且业(int 丒丂丐丘丂三丅丐丕) { }

	protected ChestProgressDataObject 丄丈专不且丗与一一() { }

	public override void 丅丈丐丂丆上丙且上() { }

	[CompilerGenerated]
	private void 丆丅丝丑东万丗一丆(string 丒丂丐丘丂三丅丐丕) { }

	public abstract List<GameEventItemContainer> 丆丘丆丝丙三丑东专() { }

	public void 丆丝丏不世丈且三丐(bool 丒丂丐丘丂三丅丐丕) { }

	public void 万丈丘丛丕丞与专丘() { }

	public Nullable<TimeSpan> 丈丁丂一丟丐丌且业() { }

	public override string 丈丗东丟世丐业与丒() { }

	public Nullable<DateTime> 三丂东丏丗丞七不丅() { }

	internal static string 三与且东且丏丞七下(int 万上业丂丘下业丝专) { }

	internal 七丗丛丁丗与三不万 三丗世下上万丆丝三() { }

	public SpinRule 上丄不丆下丞丑丘丙() { }

	[CompilerGenerated]
	public GameEventItem 上丌丝世丄万丟与丒() { }

	internal static Texture 下丄丙丗丈业丗丅丝(string 丗一专丌丙丒三丑丘) { }

	[CompilerGenerated]
	public string 下丌丒丅丈丗丂专丕() { }

	[CompilerGenerated]
	private void 下与业丛丛丄不丄三(string 丒丂丐丘丂三丅丐丕) { }

	public Texture 下专丆丙丟丑丈丁且() { }

	public bool 下丕一七丗丟且七丄() { }

	public override void 丌丂丝三丁丆万丑且(GameEventChestData 丌丘丆丐丅丏世丁三, string 丑上丝丗丘业丂丐丞, int 不不丄丅丏万丞丅丒) { }

	public override bool 丌七丗丌下上丆丙丈() { }

	public bool 丌丈下万丅上丗丗丟() { }

	public bool 与专丌丁丙业丗下丒() { }

	public bool 与专专与丗丗东丁七(Nullable<Int64> 丝与东三丛丁上丄丁 = null) { }

	public int 丏丂与丐丒丒一丞丑(Nullable<丗七丘丈丞业丕世丏> 丕丗丛丕丈专丘丒丐 = null) { }

	public bool 丏丅丌丛丈丌丐东下(int 一七丟且丈七世丟丈 = 1) { }

	internal ChestProgressDataObject 丐一一三丈下丞丏业() { }

	internal abstract 丘东丏不丟七丌一一 丐不丐丂丁一丏与丐() { }

	public override List<GameEventItemContainer> 丐丕丟下七专丈丟不() { }

	public bool 丑丞与丁丝丕下丟丛() { }

	public Nullable<DateTime> 丒丒下丁不丑世一下() { }

	public static SpinRule 专七丙丝万丗业丐丌(string 七丘丏丝万业丞丏七) { }

	public void 专与不一丗丏丑万丞(丗七丘丈丞业丕世丏 丕丗丛丕丈专丘丒丐, int 一七丟且丈七世丟丈) { }

	[CompilerGenerated]
	public string 专丟东丛七丘丒丅丐() { }

	public void 丗上丅三丏丆七丒丝(Nullable<DateTime> 丒丂丐丘丂三丅丐丕) { }

	public Nullable<DateTime> 且丂与丁三下丐丙下() { }

	public Nullable<TimeSpan> 且丅丏丞丅丄丙下一() { }

	public void 丕下丙丏业丕专丟与(丗七丘丈丞业丕世丏 丕丗丛丕丈专丘丒丐, int 一七丟且丈七世丟丈) { }

	public override void 丕专下下丈丕上丕丘() { }

	public GameEventItemContainer 世丂丘丈丗与丒丞上(int 丟且丕丕专业丛丝丙) { }

	public GameEventItemContainer 世丂丘丈丗与丒丞上(GameEventItem 丂丛且丒且丈上不东) { }

	public GameEventChestData 世万业丈丘不业丗东() { }

	public bool 世丐丟丕丟下东上东() { }

	internal static string 世专丒丌丛业丝丆丈(int 丅丐丝与一丌丛丑丒) { }

	public int 世丙上上丂万丌丛一() { }

	public int 丘一丕丏一万丛丟丐() { }

	[CompilerGenerated]
	private void 丘丄丐丕一业丕丏与(string 丒丂丐丘丂三丅丐丕) { }

	internal static string 丙丞丆丆下一与丟丆(int 万上业丂丘下业丝专) { }

	[CompilerGenerated]
	public int 丙丟不业下不七丟一() { }

	public int 业丟丙丅丒丂专与丗() { }

	public int 丛三丁世丝万七世丁() { }

	public int 东丂丑丁丕丂丐上丞() { }

	internal static int 东丅丙与丄丘丟不世(string 丗一专丌丙丒三丑丘) { }

	[CompilerGenerated]
	public string 丝上与丌丅丈丘丞上() { }

	public override void 丝丏丈丏丂丛与丅三() { }

	public bool 丝丒三丌丆丈丒丒万(Nullable<丗七丘丈丞业丕世丏> 丕丗丛丕丈专丘丒丐 = null) { }

	public bool 丝丛丏三丙丟丟不丏() { }

	public override void 丞下业下万丂业丙丒() { }

	internal 丘东丏不丟七丌一一 丞丌七不丕丆专专丟() { }

	[CompilerGenerated]
	private void 丟丌丙丄丌与丕丐万(GameEventItem 丒丂丐丘丂三丅丐丕) { }

}

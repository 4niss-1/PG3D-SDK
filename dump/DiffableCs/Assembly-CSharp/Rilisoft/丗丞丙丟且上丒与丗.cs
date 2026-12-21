namespace Rilisoft;

public class 丗丞丙丟且上丒与丗 : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<七丗丛丁丗与三不万, Boolean> <>9__114_0; //Field offset: 0x8
		public static Func<OfferItem, String> <>9__121_0; //Field offset: 0x10
		public static Func<String, String, String> <>9__121_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string 丅丛丂丂丄业丌丐丞(string current, string next) { }

		internal bool 丗丝丆三丏丗丁丏丒(七丗丛丁丗与三不万 ip) { }

		internal string 丙不三上业东专上丗(OfferItem i) { }

	}

	internal enum AdaptiveModuleType : int
	{
		None = 0,
		Weapons = 10,
		Details = 30,
		Royale = 40,
		Currency = 70,
		Pets = 80,
		Gadgets = 90,
	}

	internal enum OfferModule : int
	{
		None = 0,
		Tier = 10,
		EventStore = 40,
		Adaptive = 60,
		TryGun2 = 70,
		Modules = 80,
		DailyTier = 90,
		StarterPack = 100,
		Subscriptions = 110,
		Lobby = 120,
		Novice = 130,
		TierBundles = 140,
		Constructable = 150,
		Double = 160,
		Manual = 170,
		Piggy = 180,
		NoviceDouble = 190,
		Universal = 200,
	}

	internal enum TierContextType : int
	{
		None = 0,
		Looser = 10000,
		AfterTraining = 30000,
		Daily = 40000,
	}

	[CompilerGenerated]
	private sealed class 世不丗丒丕丘世专不
	{
		public string itemId; //Field offset: 0x10

		public 世不丗丒丕丘世专不() { }

		internal bool 丒丗丒丝丝七下上丄(OfferItem i) { }

	}

	[CompilerGenerated]
	private static Action<丗丞丙丟且上丒与丗> 丏丛与丟万丟丟一且; //Field offset: 0x0
	private const float 丟丅不丌丕丌专丝上; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<丗丞丙丟且上丒与丗> 业业万且万丐世七丐; //Field offset: 0x8
	private static readonly Dictionary<OfferModule, 丑丑世一丐丑不丙丆> 丆丅一专世一丝上上; //Field offset: 0x10
	private static Type 且丞丟丝丝丁不与上; //Field offset: 0x18
	private readonly Dictionary<Type, 万丝丐七丕东丞且专> 丈丛丙丙丙丄三丈三; //Field offset: 0x10
	private 丑丑世一丐丑不丙丆 丁丅三丞业世丌丝上; //Field offset: 0x18
	private 业世丘不丆且丂一丁 且丈丏丛丙下七丛丟; //Field offset: 0x20
	private float 丆丁万丞一丅丗与丈; //Field offset: 0x28
	private bool 丙专万丏万丁丘万业; //Field offset: 0x2C
	internal TierContextType 丈丑不三丝丘专且丝; //Field offset: 0x30
	[CompilerGenerated]
	private List<OfferItem> <丈丅与与丛不下丆丞>k__BackingField; //Field offset: 0x38
	private bool 丌上下丌一与丆丑丆; //Field offset: 0x40
	[CompilerGenerated]
	private OfferModule <且业丗丙与丐丒丌东>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private Nullable<AdaptiveModuleType> <与丗一一丙丈世丛且>k__BackingField; //Field offset: 0x48
	private string 三东业丅业丕丒一世; //Field offset: 0x50
	[CompilerGenerated]
	private OfferProgress <与丂丒丛世下不丝与>k__BackingField; //Field offset: 0x58
	private Coroutine 上丄丁丂丘业丕丙业; //Field offset: 0x60

	internal static event Action<丗丞丙丟且上丒与丗> 丏丛与丟万丟丟一且
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal static event Action<丗丞丙丟且上丒与丗> 业业万且万丐世七丐
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal int 一丐丁且丟丗且丕下
	{
		internal get { } //Length: 26
	}

	internal string 丁丈丒不东丟丗丏丄
	{
		internal get { } //Length: 5
		private set { } //Length: 35
	}

	internal bool 丂丐丁丈专丟丈一丁
	{
		internal get { } //Length: 300
	}

	private bool 七丙不丆三专七三丛
	{
		private get { } //Length: 77
	}

	internal 丘东丏不丟七丌一一 丅万丙丑一三丒丂丘
	{
		internal get { } //Length: 39
	}

	internal 业世丘不丆且丂一丁 丅世丗丈东丌丏丑丛
	{
		internal get { } //Length: 5
		private set { } //Length: 531
	}

	internal Nullable<TimeSpan> 丅丝丒丙丙丄丏丒丞
	{
		internal get { } //Length: 1081
	}

	internal OfferModule 丆丕业丘一丌一丄丄
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool 万丅丄上丝丟丂丅丆
	{
		internal get { } //Length: 164
	}

	internal long 万丏丈世丗下与上丙
	{
		internal get { } //Length: 369
	}

	internal int 万丕丑丄丈东丄丈上
	{
		internal get { } //Length: 112
	}

	internal Nullable<AdaptiveModuleType> 三与丌专丐七不业且
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	internal bool 三专丄丅与专丗上丘
	{
		internal get { } //Length: 498
	}

	internal bool 上三丏丌丙不七专丏
	{
		internal get { } //Length: 344
	}

	internal string 下丐丙丒丂丑丄丟丗
	{
		internal get { } //Length: 27
	}

	internal OfferProgress 丌丑与丆不丄丂丕万
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool 不丒不下七上丒丅东
	{
		internal get { } //Length: 30
	}

	internal bool 与三丁丛世丞丅丒丟
	{
		internal get { } //Length: 391
	}

	internal Nullable<DateTime> 与与丑业丙丛丞丂丞
	{
		internal get { } //Length: 260
	}

	private List<OfferItem> 丏与业丞丘东业业丏
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool 丏丟七丏丙万丝丌丁
	{
		internal get { } //Length: 57
	}

	internal 东与丛丞丆丌丄丅专 丐七万丟丞丕七丂丌
	{
		internal get { } //Length: 173
	}

	internal 丘东丏不丟七丌一一 丑丛且且三丁丒丛丏
	{
		internal get { } //Length: 41
	}

	internal bool 丒丆且丙业专丝丞丆
	{
		internal get { } //Length: 27
	}

	internal bool 且丏丒丟丞丂丑丞丅
	{
		internal get { } //Length: 100
	}

	internal List<OfferItem> 丙一上丛七丐丁且一
	{
		internal get { } //Length: 128
	}

	internal bool 丙且且丗丝丏丅丌与
	{
		internal get { } //Length: 223
	}

	internal int 业专丗且丑下七下丝
	{
		internal get { } //Length: 149
	}

	internal bool 丟万上专丄三丂丕丙
	{
		internal get { } //Length: 391
	}

	internal bool 丟上丈世不丘丂与世
	{
		internal get { } //Length: 40
	}

	private static 丗丞丙丟且上丒与丗() { }

	internal 丗丞丙丟且上丒与丗(OfferModule 丟丆丆丐丝丙万丑且, 业世丘不丆且丂一丁 业丑丞世丝丟丞丂丕, OfferProgress 丟丁丆丗丆丂丆与丐, Nullable<AdaptiveModuleType> 丘丗丈三下丒丆与业 = null, string 丏丟丈不下一丏三丘 = null) { }

	internal 丗丞丙丟且上丒与丗() { }

	public override void Dispose() { }

	public virtual string ToString() { }

	private void 一专丁业丁丁丏丌丐() { }

	internal long 一丟丂丞丛丄丙丟丄() { }

	internal bool 丁丘丕丘丙丟丙丟丆() { }

	internal Dictionary<String, Object> 丁丝业丛丂丆丝三业() { }

	private void 丂七丆丕丛丞且丘一(业世丘不丆且丂一丁 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal OfferModule 丂丆丌七业专与丏专() { }

	internal bool 丂三上丅专丙丂丞丙() { }

	internal bool 丂丑丟丌七下三丙世(bool 丑丆万上世丛丕丈万 = true) { }

	[CompilerGenerated]
	internal static void 丂业丗丟丑丙丁专丞(Action<丗丞丙丟且上丒与丗> 丒丂丐丘丂三丅丐丕) { }

	internal bool 丂丝专丘丕业世丘丟() { }

	internal ICollection<OfferItem> 丄一丆一业丆丂一丁() { }

	[CompilerGenerated]
	internal OfferProgress 丄丈专不且丗与一一() { }

	internal string 丄丒丑丙世不世丏不() { }

	private bool 丅七丄且万万专丁丕() { }

	internal int 丅丒丗丁万业丏丑丌() { }

	[CompilerGenerated]
	private void 丅业下丅上下丅丐丈(Nullable<AdaptiveModuleType> 丒丂丐丘丂三丅丐丕) { }

	internal 丘东丏不丟七丌一一 丆丗丝三丗丈丛一专() { }

	internal 丗丞丙丟且上丒与丗 万下丈丈丈丕丒七与(OfferModule 丆东丟丁丅丏丞下丄, 业世丘不丆且丂一丁 业丑丞世丝丟丞丂丕, OfferProgress 丟丁丆丗丆丂丆与丐, Nullable<AdaptiveModuleType> 丘丗丈三下丒丆与业 = null, string 丏丟丈不下一丏三丘 = null) { }

	private void 万丏丘丈丝丙丟万丄() { }

	internal Nullable<TimeSpan> 丈丁丂一丟丐丌且业() { }

	internal 丅丆三上世三丙丐丏 丈丂丟丈丈且丗丗丕() { }

	[CompilerGenerated]
	internal static void 三丅七丆业不丌丕丆(Action<丗丞丙丟且上丒与丗> 丒丂丐丘丂三丅丐丕) { }

	internal string 上丂丐丒万丏丞上丅() { }

	[CompilerGenerated]
	private void 上且三丏丈丛且且不(List<OfferItem> 丒丂丐丘丂三丅丐丕) { }

	internal bool 下下业专万丏与丐下() { }

	internal void 丌丂丝三丁丆万丑且(业世丘不丆且丂一丁 业丑丞世丝丟丞丂丕) { }

	internal bool 丌七丗丌下上丆丙丈() { }

	[CompilerGenerated]
	internal static void 丌丕丟丛丐世丞丒丝(Action<丗丞丙丟且上丒与丗> 丒丂丐丘丂三丅丐丕) { }

	internal bool 不丈丙与一不一与丏() { }

	internal Nullable<DateTime> 不丕专七业丑丐丆一() { }

	internal void 与不丛丗丐且丆万与() { }

	internal void 与与下丗丑丅丈万丘() { }

	internal decimal 丒丅丏丏业且专三上() { }

	internal 丏丕丞业丞丆丑丈万 丒丐一丄丏丁丞丒与() { }

	internal decimal 专丂丞不丝丞丛丂三(int 丄丘丞下业丟丄丐丗 = 1) { }

	internal List<OfferItem> 专丒万丑丌东世且丐() { }

	private void 丗一丈丝下下丛丂丝() { }

	internal int 且丐丕丙丌丝专丂七() { }

	[CompilerGenerated]
	private List<OfferItem> 且世世与七下丁专丙() { }

	private void 且东丂上丆不丛丄万(string 丒丂丐丘丂三丅丐丕) { }

	internal bool 丕丆世丄上丄与不丗(string 丅丅丈东三丈且东世) { }

	internal bool 丕丆世丄上丄与不丗(OfferItem 丂丛且丒且丈上不东) { }

	[CompilerGenerated]
	private void 丕与专三上丟丒七丄(OfferModule 丒丂丐丘丂三丅丐丕) { }

	internal bool 丕世丁上丐丕世丂丘() { }

	internal void 世丁丈世世丘丈上且() { }

	internal 业世丘不丆且丂一丁 世万业丈丘不业丗东() { }

	private void 世丕丏下东丒丟丑且() { }

	internal bool 世丘业丟丁专上丘丈() { }

	[CompilerGenerated]
	private void 丘七东丒丝丗一三丅(OfferProgress 丒丂丐丘丂三丅丐丕) { }

	internal string 丘丐上丑丛丏丛丅丛() { }

	internal static string 丘且东丌丕丛丂与一(decimal 业丑丞三丒丘丟业与, bool 丄丙丕丄一七丘丂丝 = true) { }

	internal string 丘且东丌丕丛丂与一() { }

	internal int 业丁东丘丑业丏下一() { }

	[CompilerGenerated]
	internal Nullable<AdaptiveModuleType> 业三丒东一丑万丂七() { }

	[CompilerGenerated]
	internal static void 业丙业丑下丈丗丘东(Action<丗丞丙丟且上丒与丗> 丒丂丐丘丂三丅丐丕) { }

	internal 丘东丏不丟七丌一一 丛丅与丅丕且丈且丈() { }

	internal T 丛丌丒丌丆丅丝万三() { }

	internal bool 丛丐世丞上丂丅丕与() { }

	private static 丑丑世一丐丑不丙丆 东丁不与丒丐三丌丟(OfferModule 丟三丁世三丞且丁丙, Type 丑不三东不丏与下丗) { }

	internal string 东丂丑丁丕丂丐上丞() { }

	internal decimal 东丄丛专丅丝七与一() { }

	internal bool 东丈下万上丑丞七丙() { }

	internal decimal 东丑丌不丈下七丆丟() { }

	internal bool 东世丟东丛丝丁世丅() { }

	internal bool 丝丛丏三丙丟丟不丏() { }

	internal 东与丛丞丆丌丄丅专 丞丛丟丁丝三丐丝业() { }

	internal List<OfferItem> 丟丙且东丐丗丆丆丈() { }

}

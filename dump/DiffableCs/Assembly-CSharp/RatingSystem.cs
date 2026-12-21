//Type is in global namespace

public sealed class RatingSystem : Singleton<RatingSystem>
{
	internal enum RatingLeague : int
	{
		none = -1,
		Wood = 0,
		Steel = 1,
		Gold = 2,
		Crystal = 3,
		Ruby = 4,
		Adamant = 5,
		Champion = 6,
		Pro = 7,
	}

	public struct 丄丙丅业丁东丟丕不
	{
		internal RatingLeague 丅专丈下丙万丞丈丐; //Field offset: 0x0
		internal RatingLeague 下与万丅且丏与一丗; //Field offset: 0x4
		private int 丒丝丏下且丘东丐丛; //Field offset: 0x8
		private int 丄丑三下丙上丝丒丑; //Field offset: 0xC
		internal int 丐东丑丟丗丌上丄丏; //Field offset: 0x10
		internal int 三业丗丌丆丞丘业与; //Field offset: 0x14

		internal int 三业丗丅东丂丏下丑
		{
			internal get { } //Length: 7
		}

		internal bool 丌丁丅专丁丐丏丒丈
		{
			internal get { } //Length: 17
		}

		internal bool 丛丑丁东丝丂不东丟
		{
			internal get { } //Length: 17
		}

		internal 丄丙丅业丁东丟丕不(RatingLeague 万丙业七丕丅丘丝业, int 且业丈丘与丕丑丂丒, int 丘丛丙一三三丂下一) { }

		internal 丄丙丅业丁东丟丕不(RatingLeague 丅专丈下丙万丞丈丐, RatingLeague 下与万丅且丏与一丗, int 丒丝丏下且丘东丐丛, int 丄丑三下丙上丝丒丑, int 丐东丑丟丗丌上丄丏, int 三业丗丌丆丞丘业与) { }

		private int 一丙丒丘七丆专世丆() { }

		internal bool 丏万丐丆七丟丈丘丞() { }

		internal int 丑丌上丑丑三丗丈七() { }

		private int 丑与丙业且丕世丘丑() { }

		internal 丄丙丅业丁东丟丕不 且丒不丁万丏丁丑丆(RatingLeague 业丒上丟丕丄丄一丂, int 世丗丐不业专丘万丒, int 七丘丕丌东丝丛丝万) { }

		internal bool 丘上与与丏丅七上丟() { }

	}

	public sealed class 丈下丅丄丏丁丗丝且 : IEqualityComparer<RatingLeague>
	{
		private static readonly 丈下丅丄丏丁丗丝且 丞世世丟丐下丛丒丌; //Field offset: 0x0

		internal static 丈下丅丄丏丁丗丝且 下专专丆丞下东丂万
		{
			internal get { } //Length: 78
		}

		private static 丈下丅丄丏丁丗丝且() { }

		private 丈下丅丄丏丁丗丝且() { }

		public override bool Equals(RatingLeague 且三业与丅一丐丒丝, RatingLeague 丞丘丞丒丅三三丞丅) { }

		public override int GetHashCode(RatingLeague 丅丆丏丄七丂丑世七) { }

		internal static 丈下丅丄丏丁丗丝且 专丅丈丅丗七一丕丛() { }

	}

	public struct 上丒丑丁东丛与丐三
	{
		internal int 三丞丆丘丒丆与世丕; //Field offset: 0x0
		internal int 丄丝丏丈丛丑丟丟且; //Field offset: 0x4
		internal List<Int32> 万丟且一丈丐丝不世; //Field offset: 0x8

	}

	public struct 丞三丙与丞且丝专丄
	{
		internal int 丅东下七世丛丞万七; //Field offset: 0x0
		internal int 三业丆且丘丝与业丟; //Field offset: 0x4
		internal bool 丅丂丏丑专丞与下东; //Field offset: 0x8
		internal bool 丕七三专丏丛丙东丟; //Field offset: 0x9

		internal static 丞三丙与丞且丝专丄 不与上丏七丙丘业一
		{
			internal get { } //Length: 18
		}

		internal 丞三丙与丞且丝专丄(int 丅东下七世丛丞万七, int 三业丆且丘丝与业丟, bool 丅丂丏丑专丞与下东, bool 丕七三专丏丛丙东丟) { }

		internal static 丞三丙与丞且丝专丄 东专丕丁丝专丝丙丁() { }

	}

	internal static readonly String[] 世丅丕丙丟丁丂丐丏; //Field offset: 0x0
	internal const string 不业专丈业丈世专丕; //Field offset: 0x0
	internal const string 七三丌与丕丏丘与丑; //Field offset: 0x0
	internal const string 且丘丈丙丘丏东三丄; //Field offset: 0x0
	internal const string 与丑丁业丕丂丄丆世; //Field offset: 0x0
	internal const string 东丛七东三世丌东丒; //Field offset: 0x0
	internal const string 万丛一万三丞丆专丘; //Field offset: 0x0
	internal const string 万丌业丑与丗丙下丟; //Field offset: 0x0
	internal static readonly String[] 业三丑上与丑专专丁; //Field offset: 0x8
	internal static string 丄丕专丄业丗不七丌; //Field offset: 0x10
	internal static string 世丕丈不丛丕丛下丈; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 丗丟丑丞丘丒丒丙丂; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<Int32> 丐丅一东丂七丒丆万; //Field offset: 0x28
	internal static bool 丙丅七丅丅下下下丆; //Field offset: 0x30
	internal static bool 三丛丟丟丑丘万丄丄; //Field offset: 0x31
	private static List<上丒丑丁东丛与丐三> 丌世丆不丂下专丑丛; //Field offset: 0x38
	internal static List<Int32> 丗业东丆下丙下丌与; //Field offset: 0x40
	internal static int 丆三七丁丑丑且丛丈; //Field offset: 0x48
	internal 丅丂丈丄丆丟专丟万 丒丒丌万与丕与丙丏; //Field offset: 0x20
	internal bool 东丘丐一世上与业丄; //Field offset: 0x28
	private int 丂上且丂丒丏丝丈一; //Field offset: 0x2C
	private long 丟丅丌丞丕丁丛上丏; //Field offset: 0x30
	[CompilerGenerated]
	private 丄丈丙上万且丗丌丘 <丆三丄丐丕丄丕丒且>k__BackingField; //Field offset: 0x38

	internal static event Action<Int32> 丐丅一东丂七丒丆万
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丗丟丑丞丘丒丒丙丂
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static RatingLeague 丁丌下三丟丒丂东上
	{
		internal get { } //Length: 6
	}

	internal static RatingLeague 丆与丛丌丆世丑上丙
	{
		internal get { } //Length: 3
	}

	internal RatingLeague 万丙业七丕丅丘丝业
	{
		internal get { } //Length: 78
	}

	internal int 丈丄丌上丆业丘丕丒
	{
		internal get { } //Length: 145
		internal set { } //Length: 104
	}

	internal 丄丈丙上万且丗丌丘 下与东专丐上丘万丁
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal 丄丙丅业丁东丟丕不 与丅丈世丂丆万东丏
	{
		internal get { } //Length: 178
	}

	internal int 且不且丆丅东丗丘丛
	{
		internal get { } //Length: 6
	}

	internal int 丘丛丙一三三丂下一
	{
		internal get { } //Length: 78
	}

	private static RatingSystem() { }

	public RatingSystem() { }

	private void Awake() { }

	internal int 一下东丙丞丁丑不上() { }

	internal RatingLeague 丁丈丟一丝丆不丗丆() { }

	internal int 丂丞下丌丗丘丈丘丘(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, RatingLeague 业丒上丟丕丄丄一丂, int 丅东下七世丛丞万七) { }

	private void 七丈下丂丝与上七丌(int 七丘丕丌东丝丛丝万, bool 丌丄业丒丏下丄丛丝, bool 丁丙与不丄丝下丒一) { }

	internal 丄丙丅业丁东丟丕不 丄丒七丟上丄与世丏(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, int 丅东下七世丛丞万七, bool 丟东丌丄一丕丂三丂, bool 丌丄业丒丏下丄丛丝 = false, bool 丅丂丏丑专丞与下东 = false, bool 丁丙与不丄丝下丒一 = false) { }

	internal void 丄丝丁丒万丐丞且丑() { }

	[CompilerGenerated]
	internal static void 丅丈丒丕丛丄专万丑(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	internal void 丅专世丙丙丏不丈七() { }

	internal static RatingLeague 万丟一丘上丑且丅七() { }

	internal static int 丈丈万丗不丑丙丏丞(RatingLeague 业丒上丟丕丄丄一丂) { }

	[CompilerGenerated]
	internal 丄丈丙上万且丗丌丘 上七上三世丗丕不不() { }

	internal int 不丟丗丘七三东丒业() { }

	internal 丄丙丅业丁东丟丕不 丏上万丁与三七丝丕() { }

	private void 丑上且与丛与丐业三(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	internal int 丑东丑丛上丗万丙丐() { }

	internal void 丑东丞丙丞且与丏丞() { }

	internal int 丑丟专丈丕专丛东一(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, RatingLeague 业丒上丟丕丄丄一丂) { }

	[CompilerGenerated]
	internal static void 专万丐丘丕丝丈下世(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 专与丅与丑且丛业业() { }

	internal static bool 且七丂丛且与丑业东() { }

	[CompilerGenerated]
	internal static void 且不一丅七三专丕万(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丕丐丂丗丈丝丘七三(丄丈丙上万且丗丌丘 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 世丏丒不丄丐专万专(Action 丒丂丐丘丂三丅丐丕) { }

	internal static void 丘一不不丛丑丁丂丈(int 且业且丌丐丄与不丞) { }

	internal static int 丘丗丞丑丛专丑丑丁(int 不一丁丘丁丆七丞丛) { }

	internal int 丘丘与丟专丕专一东() { }

	internal void 丙丕丂丟东三丌丑丌(int 丒丂丐丘丂三丅丐丕) { }

	internal void 业一丝丙丝上丑七丘() { }

	internal static RatingLeague 业下丛丑丆丂丅丐东() { }

	internal void 丛上丆丅丌不且丕业() { }

	internal int 丝丞丈丏丌万丐万丙() { }

	internal bool 丟丛东丛丘丏万一一() { }

}

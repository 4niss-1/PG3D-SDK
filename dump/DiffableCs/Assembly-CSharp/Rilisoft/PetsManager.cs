namespace Rilisoft;

internal sealed class PetsManager : Singleton<PetsManager>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__31_0; //Field offset: 0x8
		public static Func<Int32, String> <>9__31_1; //Field offset: 0x10
		public static Func<Int32, String> <>9__31_2; //Field offset: 0x18
		public static Func<String, Int32> <>9__31_3; //Field offset: 0x20
		public static Func<KeyValuePair`2<Int32, 丞丄下丗丙丕丕丟且>, Boolean> <>9__34_2; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool 丅丌丆丈丐丒丂东三(KeyValuePair<Int32, 丞丄下丗丙丕丕丟且> p) { }

		internal bool 丌丆万丘万一丁下不(int id) { }

		internal string 丐丞丌丘丗三业东丑(int petId) { }

		internal int 专下不上丟丌丐专七(string petId) { }

		internal string 丕东丘丕下丄丙与丌(int x) { }

	}

	[CompilerGenerated]
	private sealed class 丂丁专丌丈上丐丛丟
	{
		public List<String> uniquePets; //Field offset: 0x10
		public List<KeyValuePair`2<Int32, 丞丄下丗丙丕丕丟且>> existsPets; //Field offset: 0x18

		public 丂丁专丌丈上丐丛丟() { }

		internal int 一丒丘不丁丕丁丆丗(KeyValuePair<Int32, 丞丄下丗丙丕丕丟且> pp) { }

		internal bool 三丏东丘丞丗丛丌专(KeyValuePair<Int32, 丞丄下丗丙丕丕丟且> pp) { }

		internal bool 丐东东丝丘三丕丟东(string p) { }

	}

	[CompilerGenerated]
	private sealed class 三丅丝丆万丑丛丙丕
	{
		public string p; //Field offset: 0x10

		public 三丅丝丆万丑丛丙丕() { }

		internal bool 丁丟丐业丞丌业丑丝(KeyValuePair<Int32, 丞丄下丗丙丕丕丟且> pp) { }

	}

	[CompilerGenerated]
	private static Action<丗丑丝丗丕与下丒万, 七丗丛丁丗与三不万> 丅下三丝东与丁丁专; //Field offset: 0x0
	private const string 丆丟丟丏业丌丄不专; //Field offset: 0x0
	internal const string 丈东丕上丟丒三丑不; //Field offset: 0x0
	internal static readonly List<String> 丈丏丟丆丂丄七丗丆; //Field offset: 0x8
	internal static String[] 丄丆东万不不且业世; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 丆且丂丞与丕丘七丈; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<String, String> 七丄丘丂丄与丙上下; //Field offset: 0x20
	[CompilerGenerated]
	private static Action 丌一丛丌丟丌丕与丗; //Field offset: 0x28
	[CompilerGenerated]
	private static Action 丕丅丗与丕三丈一丄; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<String> 丌业丙丆丆丅丆三丅; //Field offset: 0x38

	internal static event Action<String, String> 七丄丘丂丄与丙上下
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<丗丑丝丗丕与下丒万, 七丗丛丁丗与三不万> 丅下三丝东与丁丁专
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal static event Action 丆且丂丞与丕丘七丈
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action 丌一丛丌丟丌丕与丗
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<String> 丌业丙丆丆丅丆三丅
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丕丅丗与丕三丈一丄
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static Dictionary<String, PetInfo> 丂一丛丝东业七丝丈
	{
		internal get { } //Length: 137
	}

	internal Dictionary<Int32, 丞丄下丗丙丕丕丟且> 丏丁业丄与丝七丕丘
	{
		internal get { } //Length: 84
	}

	private static PetsManager() { }

	public PetsManager() { }

	public static string GetPetIdByIndex(int 丁丂且丁业且三丂下) { }

	public static bool isMonitorDownloadedForPet(int 丁丂且丁业且三丂下) { }

	public static bool isMonitorDownloadedForPet(string 丘业丒下丁专丑三且) { }

	private void OnInstanceCreated() { }

	[CompilerGenerated]
	internal static void 一丐丞一丗丝业三丅(Action 丒丂丐丘丂三丅丐丕) { }

	internal bool 一丕东东世且丑丛丐(string 丘业丒下丁专丑三且) { }

	[CompilerGenerated]
	internal static void 丁丅丞丅丈丙丒丞丆(Action<String, String> 丒丂丐丘丂三丅丐丕) { }

	private static void 丁丕三且丄且业丅丐() { }

	[CompilerGenerated]
	internal static void 丁东丞不丒丗丄丏丘(Action<String> 丒丂丐丘丂三丅丐丕) { }

	internal PetInfo 七丈丝万丟丏丌丟丞(string 丘业丒下丁专丑三且) { }

	[CompilerGenerated]
	internal static void 丄东丁丝丂丗丅丕专(Action<丗丑丝丗丕与下丒万, 七丗丛丁丗与三不万> 丒丂丐丘丂三丅丐丕) { }

	internal static Dictionary<String, PetInfo> 丅且丒丗丆下丄丏丐() { }

	[CompilerGenerated]
	internal static void 丅业丏丐与且不不丛(Action<String> 丒丂丐丘丂三丅丐丕) { }

	internal IEnumerable<String> 丆专丂丅七丄与上丁() { }

	[CompilerGenerated]
	internal static void 丆专上与下丐丁丑丅(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丆丟一业丄丝丝且与(int 丄三东丂丘丅丅丄一, int 三丄丑三丄丑丄丈上, int 三丗丏上丘且丙三丝) { }

	[CompilerGenerated]
	internal static void 万丒下不丛丄丆不世(Action 丒丂丐丘丂三丅丐丕) { }

	internal 丞丄下丗丙丕丕丟且 万且丒丌丄丄丁丟丑(string 丘业丒下丁专丑三且, out int 丄三东丂丘丅丅丄一) { }

	internal 丞丄下丗丙丕丕丟且 万且丒丌丄丄丁丟丑(string 丘业丒下丁专丑三且) { }

	[CompilerGenerated]
	internal static void 丈丑丗丐丄丅丌三丏(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 三丄不丗丁业丗丞丅(Action 丒丂丐丘丂三丅丐丕) { }

	internal bool 三丟丒与东丘丄丂丁(string 丘业丒下丁专丑三且, int 丕丅丝不丑丘七丟丑, 东丆世丒丘丞丏东丝 上丂丟七丐且东丛且 = null) { }

	internal static bool 上丐三七专丅丆丟上(string 丘业丒下丁专丑三且) { }

	internal void 丌且下丁七一丐丟丕(string 丘业丒下丁专丑三且, string 丘业专东丕三丁丁三) { }

	internal void 与且丄业丄丁丂丆丄(EggIncubatorProgress 丙丂东丙丛专丟丗三, Dictionary<String, Int32> 专且上丞丑东丈上丒) { }

	internal bool 与东丞不不丝丂丕丕(string 丘业丒下丁专丑三且) { }

	internal Dictionary<Int32, 丞丄下丗丙丕丕丟且> 丏且东七丌且三丄丈() { }

	internal static bool 丏丙丏且丝专丗丙丄(string 丘业丒下丁专丑三且) { }

	internal static int 丏丝丞下丑世下丏下(string 丘业丒下丁专丑三且) { }

	internal string 丑丒丌丒丒三丑三且() { }

	internal int 专丈三不下丁丏且丅(string 丘业丒下丁专丑三且, int 丕丅丝不丑丘七丟丑) { }

	[CompilerGenerated]
	internal static void 专不七下不丈丝与不(Action<String, String> 丒丂丐丘丂三丅丐丕) { }

	private static void 丗万丈上丄丑业丐丏(string 丘业丒下丁专丑三且) { }

	internal static bool 且一世丗一丌三丞且(string 丘业丒下丁专丑三且) { }

	internal static bool 丕万上七东丌丅丒丘(string 丘业丒下丁专丑三且) { }

	internal static void 世专丑不丐不下专上() { }

	private static void 世丘丒与丁业丞下万() { }

	internal string 丘丕丐万丛一丁丆丕(List<String> 丑一丌丛且丝丛上丐) { }

	internal bool 丙丈丟丅丂一业丛万(string 丘业丒下丁专丑三且) { }

	internal void 业上丑丞丆丒专丘三(丗丑丝丗丕与下丒万 丌丏七七世丌丟丂丈, 七丗丛丁丗与三不万 丕业丕丄三丏丗七专) { }

	internal static string 业丕丝丈丒世丅丏世(string 丘业丒下丁专丑三且) { }

	[CompilerGenerated]
	internal static void 业丘丈丏万丙业丏丆(Action 丒丂丐丘丂三丅丐丕) { }

	internal bool 东专丏且万丛丄丘丌(string 丘业丒下丁专丑三且) { }

	[CompilerGenerated]
	internal static void 丝丙万丞与丙世丝丂(Action<丗丑丝丗丕与下丒万, 七丗丛丁丗与三不万> 丒丂丐丘丂三丅丐丕) { }

	private void 丞丅丞丘丝丅上丗与(丗丑丝丗丕与下丒万 丌丏七七世丌丟丂丈, 七丗丛丁丗与三不万 丕业丕丄三丏丗七专) { }

	internal string 丞丒丙丗丁业丄丘上(string 丘业丒下丁专丑三且) { }

	internal int 丞丗与丏丏东与丘丝(string 丘业丒下丁专丑三且) { }

	internal void 丞且丒万丅上世上丐(string 丘业丒下丁专丑三且, bool 三丅丏下世不丛丅丗 = true) { }

}

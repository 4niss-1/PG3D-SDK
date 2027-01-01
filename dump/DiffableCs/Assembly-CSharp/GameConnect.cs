//Type is in global namespace

internal class GameConnect : VTableHolder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<且丆与七丂丑专丅万, int> <>9__200_0; //Field offset: 0x8
		public static Func<SceneInfo, int> <>9__282_0; //Field offset: 0x10
		public static Func<SceneInfo, int> <>9__282_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void 丆丘三七与世丙世业(三丌业丏专七丘三丕 _) { }

		internal int 三丆丈丙且不丆丒丝(且丆与七丂丑专丅万 m) { }

		internal int 业业下业丟丒不世七(SceneInfo si) { }

		internal int 丛丂丂万丗丐丟世不(SceneInfo si) { }

	}

	internal enum 丂不丂丒三丟丆下丁
	{
		other = 0,
		user_choice = 1,
		random = 2,
		random_forced = 3,
	}

	internal struct 丈上七上丙丙丂丂世
	{
		private static readonly 丈上七上丙丙丂丂世 丞丕丝丅丄下丕丕丌; //Field offset: 0x0
		internal bool 且丏丌一丕一世专业; //Field offset: 0x0
		internal string 万丄万丐三丌丈丒丟; //Field offset: 0x8
		internal string 丘专一丁丆丑三且专; //Field offset: 0x10

		internal static 丈上七上丙丙丂丂世 丛丄丞丁丏丁丏东丂
		{
			 get { } //Length: 100
		}

		private static 丈上七上丙丙丂丂世() { }

		internal 丈上七上丙丙丂丂世(string 丁业三丗与丏与业丘) { }

		internal static 丈上七上丙丙丂丂世 丂丏丘丌丒丒三丟且() { }

	}

	internal enum 不万丟丗不丞三不下
	{
		connect_scene = 0,
		quick_match = 1,
	}

	[CompilerGenerated]
	private sealed class 与丌丗一丑丞下丂世
	{
		public 三丌业丏专七丘三丕 mode; //Field offset: 0x10

		public 与丌丗一丑丞下丂世() { }

		internal bool 三丛丆三下丄与一丆(SceneInfo map) { }

	}

	public enum 丒世丏丅丝丞上丅丁
	{
		Old = 1,
		Rating = 2,
		Buff = 3,
	}

	private enum 丒丛丅上七东丆丞丁
	{
		appVersion = 0,
		protocol = 1,
		myPlatformConnect = 2,
		gameVersion = 3,
		gameMode = 4,
		map = 5,
		roomProperty = 6,
		customRules = 7,
		inMatchmaking = 8,
		testServer = 9,
		rawPassword = 10,
	}

	[CompilerGenerated]
	private sealed class 丕世丗业七丛丛丙丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SceneInfo scInfo; //Field offset: 0x20
		public GameConnect <>4__this; //Field offset: 0x28
		private 七丂丕下三丈业丑丌 <monitor>5__2; //Field offset: 0x30
		private long <lastBytes>5__3; //Field offset: 0x38
		private float <lastProgressAt>5__4; //Field offset: 0x40
		private float <nextSampleAt>5__5; //Field offset: 0x44

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 丕世丗业七丛丛丙丒(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum 丘三丈丅不丕专丄丌
	{
		ios = 1,
		realios = 2,
		custom = 3,
	}

	public delegate 丟且万与丞上东丌丞
	{

		public 丟且万与丞上东丌丞(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(int 丞丅丞丞且丛东七丝, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(int 丞丅丞丞且丛东七丝) { }

	}

	internal static 三丌业丏专七丘三丕[] 丟业丞与且丑一丆一; //Field offset: 0x0
	internal const string 业丂世丅丕且丈专且; //Field offset: 0x0
	internal const string 丁丗丂一丂丗丙丟丙; //Field offset: 0x0
	internal const string 丝不丏丞东丄丘七丅; //Field offset: 0x0
	internal const string 丈丗丛丏世丟丙七不; //Field offset: 0x0
	internal const string 丘三七丏丏丆丘一专; //Field offset: 0x0
	internal const string 东丅世丐丗上丌丁丅; //Field offset: 0x0
	internal const string 丄东与丌丁东且三专; //Field offset: 0x0
	private const float 丙丘一丛七世丛且丆; //Field offset: 0x0
	private const float 三丑丒不丂不丝丞不; //Field offset: 0x0
	internal const string 丂七丏丄丘与丅不丌; //Field offset: 0x0
	internal const string 丌丅丝丌丟丘丑不三; //Field offset: 0x0
	internal const string 丟丑不丒丄丂万丆上; //Field offset: 0x0
	internal const int 不丛丒万下与丒丙一; //Field offset: 0x0
	internal static 三丌业丏专七丘三丕[] 丅专丅丄丌丅上丕丌; //Field offset: 0x8
	[CompilerGenerated]
	private static EventHandler 丛丐丕丆与下一丞业; //Field offset: 0x10
	internal static readonly string[] 七且专丄专不丌下丄; //Field offset: 0x18
	internal static 丂不丂丒三丟丆下丁 丆丙丙丝且不丘丙七; //Field offset: 0x20
	internal static 不万丟丗不丞三不下 三丅与丟东与业丅丑; //Field offset: 0x24
	private static readonly IDictionary<int, string> 丆不丂东丞世三万丘; //Field offset: 0x28
	private static readonly IDictionary<int, string> 上与丆丂丏万专不丏; //Field offset: 0x30
	internal static readonly IDictionary<int, string> 丈上业一丛世丌丈且; //Field offset: 0x38
	internal static readonly IDictionary<int, string> 丝丝上丗三丏专万不; //Field offset: 0x40
	private static 三丌业丏专七丘三丕 东且丘丗丑丆丕东东; //Field offset: 0x48
	public static Action<三丌业丏专七丘三丕> OnGameModeChanged; //Field offset: 0x50
	internal static bool 丂丈丒世丐丟丟且丗; //Field offset: 0x58
	internal static List<一丟下丝丑世万丂万> 丈一丅上丐丈丑丄丈; //Field offset: 0x60
	internal static bool 丆丒丕七丝丐丈丅丛; //Field offset: 0x68
	internal static bool 丕世丐上丅丕上丘丅; //Field offset: 0x69
	internal static bool 七丞丘丁业与丗不万; //Field offset: 0x6A
	internal static 下丌下丟一丘丗业丐 丟丕丙丘丏丈丈丒业; //Field offset: 0x6C
	internal static bool 七业丗丂专三丗丛丑; //Field offset: 0x70
	internal static 上丐东丑三上丞一丐 与丞丐丘业丁丌丟与; //Field offset: 0x78
	internal static readonly string 丌丄业丕丈丂丟七丕; //Field offset: 0x80
	internal static 丘三丈丅不丕专丄丌 东丅业丐三东东丅三; //Field offset: 0x88
	internal static int 七丁丛且专丑丈丁丝; //Field offset: 0x8C
	internal static string 丒丞丙七丅下丄万丝; //Field offset: 0x90
	internal static readonly string 一丌丁丅丘上三七丁; //Field offset: 0x98
	internal static readonly string 丗丅丏下且下丒丞丟; //Field offset: 0xA0
	internal static readonly string 丗且下三丛三丄下下; //Field offset: 0xA8
	internal static readonly string 丄三丝丂丆下丗与东; //Field offset: 0xB0
	internal static readonly string 不三一丆下丐且丐丂; //Field offset: 0xB8
	internal static readonly string 上丕世丅丞丙丛且东; //Field offset: 0xC0
	internal static readonly string 丈丝丛一上上三丕丗; //Field offset: 0xC8
	internal static readonly string 业上七丂业丒丕专丗; //Field offset: 0xD0
	internal static readonly string 丆上万丄专丛丛万东; //Field offset: 0xD8
	internal static readonly string 丗专丆丆专且丞丗东; //Field offset: 0xE0
	internal static readonly string 万丐丒丁丑丁三丈东; //Field offset: 0xE8
	internal static readonly string 上东丑丁丝丈七丒丄; //Field offset: 0xF0
	internal static readonly string 一丙丑丒东丙丄丞丘; //Field offset: 0xF8
	internal static readonly string 丙丆七七一业丏且丏; //Field offset: 0x100
	internal static readonly string 三下三万丌且丐世丑; //Field offset: 0x108
	internal static readonly string 丅丞丑丅丟上丈丒不; //Field offset: 0x110
	internal static readonly string 丞东不专丟东丌丒丐; //Field offset: 0x118
	internal static string 一丌丛一丆下丄丞万; //Field offset: 0x120
	internal static readonly string 丆丈丟且丑三丒三上; //Field offset: 0x128
	internal static readonly string 上丆丒世三业且丒丁; //Field offset: 0x130
	internal static readonly string 且丞世丑丞业丄丏丆; //Field offset: 0x138
	internal static double 上丗丁丆丕丆丛丙上; //Field offset: 0x140
	internal static readonly string 丝丑丁丘七丄三丂丟; //Field offset: 0x148
	internal static readonly string 丞世三东丈一丁丒万; //Field offset: 0x150
	internal static readonly string 世丙丈丒丗丄万万丒; //Field offset: 0x158
	internal static readonly string 专三业三丝丛丆丁丝; //Field offset: 0x160
	internal static readonly string 丑丆丈东上丙丘东东; //Field offset: 0x168
	internal static readonly string 丕丐丆丗业丞上丌丈; //Field offset: 0x170
	internal static readonly string 专上丐丏丒丞世丏上; //Field offset: 0x178
	internal static readonly string 且丞业丙一丛丘七丒; //Field offset: 0x180
	internal static readonly string 丁丆丒丑丐丝七丅丁; //Field offset: 0x188
	internal static readonly string 专专丄不丛丙三东丒; //Field offset: 0x190
	internal static readonly string 丕丘丈丏丟业丟丁丅; //Field offset: 0x198
	internal static readonly string 七七丈三丄三丞丝下; //Field offset: 0x1A0
	internal static readonly string 丈丏丈丌世不丄丝丑; //Field offset: 0x1A8
	internal static readonly string 丟下丘丑丒丌丞丂丘; //Field offset: 0x1B0
	internal static readonly string 丒下丁专不丛世丂丌; //Field offset: 0x1B8
	internal static readonly string 丛丝丙七万东丁丄万; //Field offset: 0x1C0
	internal static readonly string 下万万世丁丙丁世业; //Field offset: 0x1C8
	internal static readonly string 专业一丅下丑丏丗专; //Field offset: 0x1D0
	internal static readonly string 丄丞与丌丌丝丘丁专; //Field offset: 0x1D8
	internal static readonly string 且丁丗丟一且丏且丁; //Field offset: 0x1E0
	internal static readonly string 丒不丙丟世万上丘丕; //Field offset: 0x1E8
	internal static readonly string 丘丕丑丂丒丏丄丅丏; //Field offset: 0x1F0
	internal static readonly string 上丄丆丌丗上与三丂; //Field offset: 0x1F8
	internal static readonly string 丒世丘丐丕丂丈万丗; //Field offset: 0x200
	internal static readonly string 丄丒丁丛丂且丞万不; //Field offset: 0x208
	internal static readonly string 丝下丆丐丌不丙丟不; //Field offset: 0x210
	internal static readonly string 丙万丂不世丈丈丑东; //Field offset: 0x218
	internal static readonly string 七丝东七丕丐下丅丈; //Field offset: 0x220
	internal static readonly string 东丏丗丅三世丝丂东; //Field offset: 0x228
	internal static readonly string 丞下丛丕丂丙丁业三; //Field offset: 0x230
	internal static readonly string 丒七且丈不东下丄丕; //Field offset: 0x238
	internal static readonly string 三丄下丞丙丘一东丄; //Field offset: 0x240
	internal static readonly string 丕丏丆丐丑专业丑丘; //Field offset: 0x248
	internal static readonly string 丗专丑丑丌丌丘丐东; //Field offset: 0x250
	internal static readonly string 三丞三上丅丐不专丟; //Field offset: 0x258
	internal static readonly string 丘丘丄丛丗业丟下丟; //Field offset: 0x260
	internal static readonly string 丒丛专不丛世丌丏七; //Field offset: 0x268
	internal static readonly string 东丛丂丑世且丙世上; //Field offset: 0x270
	internal static readonly string 下丄丝丕且丄丟丟丘; //Field offset: 0x278
	internal static readonly string 七七丞丁丅丄丛万一; //Field offset: 0x280
	private static readonly string 丏下业且丐丒丆丆丟; //Field offset: 0x288
	internal static readonly string 丏丕丌丝七丅丂万丘; //Field offset: 0x290
	internal static readonly string 丈世丅丂丌丌且世丅; //Field offset: 0x298
	internal static readonly string 丙丏上丒丕丝丂丞丒; //Field offset: 0x2A0
	internal static readonly string 丛丁丅丛丆丂丘丒丏; //Field offset: 0x2A8
	internal static readonly string 丛世一丝且丁专世丛; //Field offset: 0x2B0
	internal static readonly string 丙东世丝丅丒丁丕丏; //Field offset: 0x2B8
	internal static readonly string 丙业下丒上丑丂丁与; //Field offset: 0x2C0
	internal static readonly string 丐丗一丌丙丁丌三丈; //Field offset: 0x2C8
	internal static readonly string 与丞丂上万且不丑东; //Field offset: 0x2D0
	internal static readonly string 七丅丏下丒东丅丛一; //Field offset: 0x2D8
	internal static readonly string 丘丞丆丏丟丂专世丙; //Field offset: 0x2E0
	internal static readonly string 丟丅世丙丘上丅专万; //Field offset: 0x2E8
	internal static readonly string 不下丈业上东丟丁七; //Field offset: 0x2F0
	internal static readonly string 丝世专与丁丅上丄不; //Field offset: 0x2F8
	internal static readonly string 上丄丑专丆丐丈丛丗; //Field offset: 0x300
	internal static readonly string 丆且上与丑三丁不丐; //Field offset: 0x308
	internal static readonly string 丛下丄丝丛且丛丟丁; //Field offset: 0x310
	internal static readonly string 丒丙丒丙业丏七东且; //Field offset: 0x318
	internal static readonly string 丕丕丛专世且丈丘丆; //Field offset: 0x320
	internal static readonly string 丆丏与丗上丕丌业丙; //Field offset: 0x328
	internal static readonly string 丗万不与丅丆专业丂; //Field offset: 0x330
	internal static readonly string 丘丛丌丟丁丙丏七世; //Field offset: 0x338
	internal static readonly string 丆下一丗丄丘丌世东; //Field offset: 0x340
	internal static readonly string 丛专丂万丕丌七丒丐; //Field offset: 0x348
	internal static readonly string 七三三丐专丄业三一; //Field offset: 0x350
	internal static readonly string 上七专丒丐丘业丈丁; //Field offset: 0x358
	internal static readonly string 丆丆丁丆丁丘丅上丑; //Field offset: 0x360
	internal static readonly string 丈丟丗丏万与丞丝丂; //Field offset: 0x368
	internal static readonly string 丅万万丁一丗一丆且; //Field offset: 0x370
	internal static readonly string 丗丑丛下丌万丈一丝; //Field offset: 0x378
	internal static readonly string 不丆专上上世丄上丟; //Field offset: 0x380
	internal static string 丑丞七丕一丐世不且; //Field offset: 0x388
	internal static readonly string 世丆丘丛丈与上七丈; //Field offset: 0x390
	internal static readonly string 丞丞丈下专世丕东世; //Field offset: 0x398
	internal static readonly string 且丐不丑不下与与丂; //Field offset: 0x3A0
	internal static string 丑丅丆丟丟丑丑专丘; //Field offset: 0x3A8
	internal static bool 一丌丛丅丁丟业万丌; //Field offset: 0x3B0
	internal static string 三丈丈丙丙丕丈丝丁; //Field offset: 0x3B8
	internal static string 下丝业丘丕丏世丟丝; //Field offset: 0x3C0
	internal static 丟且万与丞上东丌丞 万东丈上丅丁丛业丟; //Field offset: 0x3C8
	internal static 丟且万与丞上东丌丞 专万丐业业下东丄且; //Field offset: 0x3D0
	internal static Action 丏丄丕且上丐丂丛丒; //Field offset: 0x3D8
	internal static Action 一丈三丅三与世丏丕; //Field offset: 0x3E0
	internal static Action<string> 丘上东丑丁上业且一; //Field offset: 0x3E8
	internal static Action 丆丈丗且丕一丗丙丅; //Field offset: 0x3F0
	internal static Action 丝丈东专丟丌丗丝万; //Field offset: 0x3F8
	internal static Action<bool> 丙万上一一上世世丄; //Field offset: 0x400
	internal static Action 丈三世丕丁丕丈丒丏; //Field offset: 0x408
	internal static Action 丝下丛丐丑丅专丕与; //Field offset: 0x410
	internal static Action<东丌不丁万万万丒七> 丕丆一不丟丟丙且丝; //Field offset: 0x418
	internal static Action<东丌不丁万万万丒七> 丁丆不三丟丌丒丙丛; //Field offset: 0x420
	internal static Action<string> 专与不丗万丕不丌一; //Field offset: 0x428
	internal static Action<东丌不丁万万万丒七> 丌丛一丂丆一丕丗东; //Field offset: 0x430
	internal static Action<object[]> 丛专丈丄丄万丝丏丟; //Field offset: 0x438
	internal static Action<Hashtable> 丙七丁丏七业与丕丞; //Field offset: 0x440
	internal static Action 万丁下丌丁丂万七世; //Field offset: 0x448
	internal static Action 丈世丞万上东丟丂丗; //Field offset: 0x450
	private static GameConnect 丙丞三东丐丈下丛丝; //Field offset: 0x458
	[CompilerGenerated]
	private static bool <七丘丄丛不丌丆丌丞>k__BackingField; //Field offset: 0x460
	internal static int 丟丏丕且丟丌丗丐与; //Field offset: 0x464
	internal static string 与丄丏一上丏丗丞丑; //Field offset: 0x468
	private static readonly Version 一丘丌与业下丐下丁; //Field offset: 0x470
	internal static int 三万与丂丑与丘丐丈; //Field offset: 0x478
	private static bool 世丑一丈万不丗与丆; //Field offset: 0x47C
	private static 丝且世丝丐业丏丂丟 三丝七丈丅丑丙丆丕; //Field offset: 0x480
	internal static bool 丒丗三世东七上世丛; //Field offset: 0x488
	internal static bool 七丝丑丆丕专丑三七; //Field offset: 0x489
	private bool 下丘丁丝丞东丐万丝; //Field offset: 0x30
	private bool 下丅东三丁丂专七丕; //Field offset: 0x31
	private int 丘下与不丗七丆不丗; //Field offset: 0x34
	private SceneInfo 丅七业丄丅丂东下世; //Field offset: 0x38
	private 上丐东丑三上丞一丐 丒丒丙丕丙丟丝丐上; //Field offset: 0x40
	private bool 丑丄丙丒丝丏丆丅世; //Field offset: 0x48
	private string[] 不丏丁丆不丁七丆丙; //Field offset: 0x50
	private bool 丝东丝丅不丁丏万丐; //Field offset: 0x58
	private bool 丝世丆上丘丘丒七且; //Field offset: 0x59
	private bool 丙丌三丘万上七丆七; //Field offset: 0x5A
	private string 东丁与丙且丕且丑不; //Field offset: 0x60
	private int[] 丁丝丌丞丆一丌丏下; //Field offset: 0x68
	private Coroutine 专下专丗丈丂丁丁东; //Field offset: 0x70

	internal static event EventHandler 丛丐丕丆与下一丞业
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	internal static bool 一丁世丄丟专丙丗丗
	{
		 get { } //Length: 128
	}

	internal static bool 一丄丝七丗丆丗丄专
	{
		 get { } //Length: 128
	}

	internal static bool 一三丅七丗下丆一东
	{
		 get { } //Length: 128
	}

	internal static bool 一世丘丂丗丛丌丏丌
	{
		 get { } //Length: 128
	}

	internal static bool 一丙丒上丈一丒丒丒
	{
		 get { } //Length: 111
	}

	internal static bool 一丝丄丏七下丅世丁
	{
		 get { } //Length: 171
	}

	internal static IDictionary<int, string> 丁丈世万丘丗丒丂丙
	{
		 get { } //Length: 151
	}

	internal static bool 丁不丂东丑丌丕下丄
	{
		 get { } //Length: 230
	}

	internal static bool 丁丒七丘业七丟不丕
	{
		 get { } //Length: 128
	}

	internal static bool 丂与丆丄与业与三三
	{
		 get { } //Length: 128
	}

	internal static bool 七下万专丈丅丗丛下
	{
		 get { } //Length: 176
	}

	internal static bool 七业丟丙不三丏丘丛
	{
		 get { } //Length: 128
	}

	internal static bool 丄丑七且丗丙下丝丑
	{
		 get { } //Length: 225
	}

	internal static 三丌业丏专七丘三丕 丄东专丂下丁三丕三
	{
		 get { } //Length: 78
		 set { } //Length: 71
	}

	internal static bool 丅业丑丄丟与不万东
	{
		 get { } //Length: 176
	}

	internal static bool 丆一下丟三丆丑下丙
	{
		 get { } //Length: 128
	}

	internal static bool 丆丌丐一不东业一丄
	{
		 get { } //Length: 305
	}

	internal static bool 丆丐下丏丛一丙专一
	{
		 get { } //Length: 128
	}

	internal static GameConnect 丆丐丗丘与丒丟丛万
	{
		 get { } //Length: 533
	}

	internal static bool 万丟丄丆与万丘丟丂
	{
		 get { } //Length: 496
	}

	internal static 丂不丂丒三丟丆下丁 丈七下万不丅下丆一
	{
		 get { } //Length: 78
		 set { } //Length: 83
	}

	internal static bool 丈世丅与不东与专业
	{
		 get { } //Length: 398
	}

	internal static bool 丈丘丞丞不丏丘丄丟
	{
		 get { } //Length: 128
	}

	internal static bool 三丅丐丆上东丁丏东
	{
		 get { } //Length: 128
	}

	internal static bool 三三丈丁丟下东世七
	{
		 get { } //Length: 128
	}

	internal static bool 上丁丄丕与丘丅丈丕
	{
		 get { } //Length: 176
	}

	internal static bool 上丌丟万丛丕一丑丐
	{
		 get { } //Length: 48
	}

	internal static bool 丌与丒丆丌丞不丏丄
	{
		 get { } //Length: 128
	}

	internal static bool 丌丛丝丟东丑且七丁
	{
		 get { } //Length: 176
	}

	internal static bool 不丁丝丅世东丅丌丄
	{
		 get { } //Length: 176
	}

	internal static bool 不丅上丈不丟丄世三
	{
		 get { } //Length: 128
	}

	internal static bool 不丆丆丈丙丁上丌丙
	{
		 get { } //Length: 128
	}

	internal static bool 不丈丘丑三丁万丙丛
	{
		 get { } //Length: 1802
	}

	internal static bool 不丟万专三丙丙丙东
	{
		 get { } //Length: 128
	}

	internal static bool 与丙丞万丗丏丏世三
	{
		 get { } //Length: 471
	}

	internal static bool 与丛且丅丁丟与丌一
	{
		 get { } //Length: 128
	}

	internal static bool 丏一不三丗丂丅东丒
	{
		 get { } //Length: 128
	}

	internal static bool 丏丕丌丝丟与不丈与
	{
		 get { } //Length: 128
	}

	internal static bool 丐丁丘世丑世丛丝七
	{
		 get { } //Length: 131
	}

	private static bool 丐丈丟丂丏丑上东业
	{
		 get { } //Length: 325
	}

	internal static bool 丐丑七丈下丏丟一丞
	{
		 get { } //Length: 128
	}

	internal static bool 丐专丆三丟不业丒丘
	{
		 get { } //Length: 250
	}

	internal static bool 丒七不丌丐丙丈与与
	{
		 get { } //Length: 128
	}

	internal static bool 丒三丝不丟与与且丕
	{
		 get { } //Length: 176
	}

	internal static bool 丒与丙一且七上丏万
	{
		 get { } //Length: 128
	}

	internal static bool 丒丑丌专丏丘不丕丄
	{
		 get { } //Length: 176
	}

	internal static bool 专世丅丞丒丞丗七丈
	{
		 get { } //Length: 176
	}

	internal static bool 丗不丌专上丒下丘丒
	{
		 get { } //Length: 176
	}

	internal static bool 丕丁丄与丗丏上丌丅
	{
		 get { } //Length: 1257
	}

	internal static bool 丕丞丏上丞丙万丅丟
	{
		 get { } //Length: 176
	}

	internal static bool 世丑丗三万丂丂丒丒
	{
		 get { } //Length: 225
	}

	internal static bool 世丞丛上业丛不世丞
	{
		[CompilerGenerated]
		 get { } //Length: 82
		[CompilerGenerated]
		private set { } //Length: 87
	}

	internal static bool 丘丒丐丗不丄上丁丐
	{
		 get { } //Length: 176
		 set { } //Length: 128
	}

	internal static bool 丘丕丑丅丂上世三业
	{
		 get { } //Length: 118
	}

	internal static bool 丙一丙丑丝丌丅丅专
	{
		 get { } //Length: 128
	}

	internal static bool 丙丁下丛丗七不专丆
	{
		 get { } //Length: 109
	}

	internal static bool 丙丐专丅丘丂丌一丈
	{
		 get { } //Length: 128
	}

	internal static bool 业一丈世丄丏丌丒丑
	{
		 get { } //Length: 176
	}

	internal static bool 业丘丛一丂丞上丌丂
	{
		 get { } //Length: 128
	}

	internal static bool 丛下与世一丛一上东
	{
		 get { } //Length: 118
	}

	internal static bool 丛丛东丅丈丒丞一丑
	{
		 get { } //Length: 128
	}

	internal static bool 丝丈上丞东万丆丛丐
	{
		 get { } //Length: 564
	}

	internal static bool 丝世专丑上专丁丛丕
	{
		 get { } //Length: 223
	}

	internal static 不万丟丗不丞三不下 丝丟丂丛丛丂丅七丏
	{
		 get { } //Length: 78
		 set { } //Length: 83
	}

	internal static bool 丞丝丆丒丕丈丅丒丝
	{
		 get { } //Length: 128
	}

	private static bool 丟丏东丗丂丏丞丝丟
	{
		 get { } //Length: 3
	}

	internal static int 丟丛三丙丁下丙丙丏
	{
		 get { } //Length: 85
		 set { } //Length: 148
	}

	private static GameConnect() { }

	internal GameConnect() { }

	private void Awake() { }

	public void JoinToRandomRoom(三丌业丏专七丘三丕 万上专东丝上下丐丆, SceneInfo 丘业万丙丞与丐丂丏, string[] 一丐下三东丒丑世丕 = null, bool 下专丅丙三丄丂丅丝 = false, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null, bool 一且丄丆三不万且丆 = false) { }

	public void JoinToRandomSiegeRoom(string 业丗丅一丌且一丌丆, string[] 一丐下三东丒丑世丕 = null, bool 下专丅丙三丄丂丅丝 = false) { }

	private void OnConnectedToMaster() { }

	private void OnConnectedToPhoton() { }

	private void OnConnectionFail(DisconnectCause 丞丅丞丞且丛东七丝) { }

	private void OnCreatedRoom() { }

	private void OnCustomAuthenticationFailed(string 七丈丏丝一丅丕丑上) { }

	private void OnCustomAuthenticationResponse(Dictionary<string, object> 丁丂丈万且丂不丟丌) { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	private void OnFailedToConnectToPhoton(DisconnectCause 丞丅丞丞且丛东七丝) { }

	private void OnJoinedLobby() { }

	private void OnJoinedRoom() { }

	private void OnLeftRoom() { }

	public void OnMasterClientSwitched(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private void OnPhotonCreateRoomFailed(object[] 三丅丞丐丗丑丞丙丈) { }

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable 丛与丂丒丐丝专丅业) { }

	private void OnPhotonJoinRoomFailed(object[] 三丅丞丐丗丑丞丙丈) { }

	public void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void OnPhotonPlayerDisconnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void OnPhotonPlayerPropertiesChanged(object[] 丛世不丅丂丗与丁专) { }

	private void OnPhotonRandomJoinFailed(object[] 三丅丞丐丗丑丞丙丈) { }

	private void OnReceivedRoomListUpdate() { }

	public void SetGameConnectProperty(string 丞丘万专丏丏丐世上) { }

	internal static bool 一一丑丟七丐不且上() { }

	internal static void 一丂三丞丛丝万丂下(int 一丈丝丗与丌七丛丈, string 下上下东业三且与丗 = "", bool 丙不丝丘万丌丞丟上 = false) { }

	internal static bool 一丄丆丒丐不丗七不() { }

	internal static bool 一万丂丑丏且专丙丗() { }

	internal static 一丟下丝丑世万丂万 一下丅丕世业丆丞丟(ModificatorType 丝下专丂下与丛东丏) { }

	internal static bool 一丝上一不丛丛一丕(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	private static bool 一丞丝丕丗与丝与丛() { }

	internal static bool 丁丏一七上万丂丅世() { }

	internal static bool 丁业上专丈业丝丂丈(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	internal static bool 丂一一丆世丅上丒丗() { }

	internal static bool 丂丐丛与不且丝丂下() { }

	internal static bool 丂丑世丙专业丑丗丂() { }

	internal static SceneInfo 丂专丒业丒东丘丄一(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	internal static bool 丂丕丐且与丐丑专丒() { }

	internal static bool 丂东丐丙上丝丕丅上() { }

	internal static void 丂丝丘上丆丏丟丅丂(三丌业丏专七丘三丕 丁丗世下七丒丑丏丒) { }

	private static void 七丆丞丌不下七一东(int[] 丗丏丈丗与丄丆丂上, 三丌业丏专七丘三丕 丄东专丂下丁三丕三, int 一丑世丄东丝丛丒一, bool 丏丆丞丕丂丄丙丐万 = true, string[] 一丐下三东丒丑世丕 = null, bool 下专丅丙三丄丂丅丝 = false, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null, bool 一且丄丆三不万且丆 = false) { }

	internal static bool 七万不丛一丐专业丟(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	internal static bool 七下丘丝丘丒丒专丛() { }

	internal static bool 七且丌与世三万丘丅() { }

	internal static bool 丄七丝丈丛上丗丙与() { }

	internal static int 丄万丅世与丏一丙丒(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	internal static bool 丄丌且丈丛世丛丟业() { }

	internal static bool 丄丗丟丟且三丑不且() { }

	internal static 丂不丂丒三丟丆下丁 丄世丏东丂下丐丟上() { }

	internal static bool 丅丅专与丙丘一丌丂() { }

	internal static bool 丅上下万东丝丘丒下() { }

	internal static void 丅专万且丌丘且七丞(bool 丁丗世下七丒丑丏丒) { }

	private static int 丆丌丟与丒丄丆丌丑(int 丟丅丞丅业万丞万一) { }

	internal static void 丆且丏丅业万丁七丒(不万丟丗不丞三不下 丁丗世下七丒丑丏丒) { }

	internal static int 万丆丐业丁丕丕三丈(三丌业丏专七丘三丕 万上专东丝上下丐丆, int 丟丅丞丅业万丞万一 = -1) { }

	internal static bool 丈一七丝丞丘丝丟丈() { }

	internal static bool 丈上三世丙不丗世丏() { }

	internal static IDictionary<int, string> 丈丌丝丕世七丟丕丞() { }

	internal static int 丈丘东丞东丘丙丑万() { }

	internal static bool 丈丙丟下丟丝业上丐() { }

	internal static bool 三三东业丄万丒丙一(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	private static int 三上丛三丙丂丂七万(int 丟丅丞丅业万丞万一) { }

	internal static bool 三业且万丛丑世不丌() { }

	internal static bool 三丞丏三丙一丙丄丕() { }

	internal static bool 上丅丅丕东与丟丂丕() { }

	internal static bool 上丅东丂下丝丆上七() { }

	[CompilerGenerated]
	private static void 上丆丞与业丞世下丐(bool 丁丗世下七丒丑丏丒) { }

	internal static bool 上且丒丟上不丌专且() { }

	internal static int[] 下丆丅且丄且丙三专(三丌业丏专七丘三丕 丄东专丂下丁三丕三) { }

	internal static bool 下丆丟丄且东专丏丆() { }

	internal static bool 下丏七世丙业业业丘(bool 东丘丞丕上丒丈丐东, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞, bool 一且丄丆三不万且丆) { }

	internal static bool 下丏七世丙业业业丘(int 专东丘丙丂东一丄丘, bool 东丘丞丕上丒丈丐东, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞, bool 一且丄丆三不万且丆, bool 丈丘丒不世丒且丞丝 = false) { }

	internal static bool 下且丙且丟专万丐专() { }

	internal static bool 下丙丐丆丑业且与丞() { }

	[CompilerGenerated]
	internal static bool 下东丞与与世丘丘丟() { }

	internal static bool 下丞丙三丗上下东丅() { }

	internal static bool 丌丈丑丐三丆三丁丛() { }

	internal static bool 丌上丘七丘丁丘一万() { }

	internal static bool 丌丌丘与丐丗七三丁() { }

	internal static bool 丌丐丆丐丐丏丒丟丁() { }

	private static string 丌世丄丑上与丈丛丝(bool 一丟丄丑丘丙丞上上) { }

	internal static bool 丌东下丒丐丐丘丞丞() { }

	internal static bool 不丁丄丛万丌东三不() { }

	internal static void 不万专丕丅丄丟一东(SceneInfo 丘业万丙丞与丐丂丏 = null, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null) { }

	internal static bool 不丑丟丐丕丅且专丙(bool 一丟丄丑丘丙丞上上, bool 东丘丞丕上丒丈丐东) { }

	internal static SceneInfo 不丛不上东丅丗丁丘(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	internal static bool 与丆丏业不且丄世丘() { }

	internal static bool 与丈丈万世世丙专丒() { }

	internal static bool 与下丘专丒丈且专三() { }

	internal static void 与丑丞上丘丅丁东专(Dictionary<三丌业丏专七丘三丕, 且丆与七丂丑专丅万[]> 丌丞东东丅东丄丏与) { }

	internal static void 丏丆丕世丁不上世丙(丂不丂丒三丟丆下丁 丁丗世下七丒丑丏丒) { }

	internal static bool 丏上世丟且丛丂丗丆() { }

	[IteratorStateMachine(typeof(丕世丗业七丛丛丙丒))]
	private IEnumerator 丏丌且丁且丗不丄七(SceneInfo 丑一业丅丝丏七丄丈) { }

	internal static void 丏丛上专上丗丌丗丆(string 下上下东业三且与丗, bool 与下一丟丌下丂丆业, bool 丑丙丅专丒丆丅上丘, int 丂丈专上丞与丐丒丞, Hashtable 世丁丆东东七丛三丗, string[] 丛丒丆丑丗七丒丙且, bool 丙不丝丘万丌丞丟上, 丈上七上丙丙丂丂世 丁业三丗与丏与业丘, bool 丒与丂丈不三专业丙 = true, string[] 一丐下三东丒丑世丕 = null, bool 丄与丕七丑丄东不不 = false) { }

	internal static bool 丏东一丛丂七丐丑万() { }

	private static SceneInfo 丐丆一丏下丘丝业丄(三丌业丏专七丘三丕 万上专东丝上下丐丆, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞) { }

	internal static bool 丐专三丐一万业不丟() { }

	internal static int 丐专三丘丁一不上东() { }

	private static string 丑丄丒上丒丅丒丌专() { }

	internal static SceneInfo[] 丒丁东丄三丟丕专丘(三丌业丏专七丘三丕 丄东专丂下丁三丕三) { }

	internal static bool 专业三丁丂且上东丐() { }

	internal bool 专丞一丌上丝丆丕丅() { }

	private static string 丗下丐专丐下丕丕丙(七丂丕下三丈业丑丌 上专丅丆丈专丆丂丈) { }

	internal static int 丗丒丂丆丗丛一丝丘() { }

	private static int 丗丞不且与丏丘七丑(七丂丕下三丈业丑丌 上专丅丆丈专丆丂丈) { }

	internal static bool 且丁一丛丆丞丕丟丟(三丌业丏专七丘三丕 万上专东丝上下丐丆, SceneInfo 丘业万丙丞与丐丂丏 = null) { }

	internal static bool 且丁一丛丆丞丕丟丟(三丌业丏专七丘三丕 万上专东丝上下丐丆, int 三万丕一丗上下业世 = -1) { }

	internal static void 且丈专丝与东丂下专(int 丁丗世下七丒丑丏丒) { }

	internal static GameConnect 且三上东一与上丝丂() { }

	private static string 且下专丒丝丛丁丅与(int[] 丆与丘七万与丘业丒) { }

	internal static bool 且下丞七下丞丄东丝() { }

	internal static void 且丌丌丒丅业不丑丛(三丌业丏专七丘三丕 万丌世丘上上专专丛) { }

	internal static bool 且丑丁丂不业业丝丝() { }

	internal static void 丕丁不万丒一丁丗丈() { }

	internal static bool 丕上丄丕丟丌丛丒丌() { }

	private static void 世上丝丗丑丅丂七丒(string 业丗丅一丌且一丌丆, bool 世丄万丈丄丒七丙丒, bool 丅丞丏专丄丗世不丁, string[] 一丐下三东丒丑世丕 = null, bool 下专丅丙三丄丂丅丝 = false) { }

	internal static bool 世上丞且业丛上丂七() { }

	internal static int 世丕不丟丂丆丏与丝(三丌业丏专七丘三丕 万上专东丝上下丐丆, bool 丘丗丝上丈且与丘东 = false) { }

	internal static bool 丘丄专三丄世丛丗丂(float 丁七丂丈世丂丝丕丕, bool 丑丝三丙丒丘上丟上) { }

	internal static bool 丙丆丒丑丆丂三丑世() { }

	internal static bool 丙丈七丑丑丐丙不三() { }

	internal static bool 丙不世丅丞东丏丂丑() { }

	internal void 丙丏与丄丙且且丄丛() { }

	[CompilerGenerated]
	internal static void 丙丒三丒丟下丆东丗(EventHandler 丁丗世下七丒丑丏丒) { }

	internal static bool 丙丞丐丑与上与与丄() { }

	internal static bool 业一下丝丕丐丆下丞(三丌业丏专七丘三丕 丄东专丂下丁三丕三, ref List<SceneInfo> 下丛丏且丒丕丄丒丕, bool 三丁丌七丞丅丙丗丈 = false) { }

	private void 业丄丁业七丂丈丝业() { }

	internal static 不万丟丗不丞三不下 业丆丄专与丌丛丆丅() { }

	internal static bool 业丆万东一下与丅丅() { }

	internal static bool 业下丁一世万丘丞万() { }

	internal static 三丌业丏专七丘三丕 业下且丗丂上丐丂三() { }

	internal static bool 业丑丟丝不丑丆世业() { }

	[CompilerGenerated]
	internal static void 业丒丕专丌丒丆丁丝(EventHandler 丁丗世下七丒丑丏丒) { }

	internal static bool 丛丒丗丒丟丝丒丌丑() { }

	internal static void 丛丒丘与丙丙且丙丘() { }

	private static bool 丛专丗且专丆丛丑下() { }

	internal static int 丛丗丙丟丏丏七丗丘() { }

	internal static int 东三专东且三七丑丁(int 丟丅丞丅业万丞万一 = -1, bool 一丝丄丏七下丅世丁 = false) { }

	internal static bool 东丝丐不丁且丑一丛() { }

	internal static bool 丝丂东丐丞万丁丛丈() { }

	internal static bool 丝万万丐专丁丒丆丈() { }

	internal static bool 丝万万丐专丁丒丆丈(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	private static string 丝与丐丂七世三上丂(int[] 丗丏丈丗与丄丆丂上, 三丌业丏专七丘三丕 丄东专丂下丁三丕三, int 一丑世丄东丝丛丒一, bool 下专丅丙三丄丂丅丝 = false, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null, int 丞世专丅丟丒丛丁丞 = 0) { }

	private static void 丝丐丙丆丁业丗丟世() { }

	internal static bool 丝丛丝丄丕丘丒丁丌() { }

	internal static bool 丞丁丄专丝世丈下七() { }

	internal static bool 丞七丏上丂丑丏下丈(int 专东丘丙丂东一丄丘) { }

	internal static bool 丞丈丞丗丅不上专丙() { }

	internal static int 丞东丄丌丂丝丟业丁(int 丝专丗上丁丟丅丏丅) { }

	internal static bool 丟上丄丒丌丐丘丝东() { }

	internal static bool 丟丌丂丛丒一丙丄东() { }

	internal static bool 丟丌丞东丝丄不丑丒() { }

	internal static void 丟丒下三丑丂丁丘丙(string 下上下东业三且与丗, int 三丙丘不丁丑三丞丛, 三丌业丏专七丘三丕 丄东专丂下丁三丕三, bool 丙不丝丘万丌丞丟上 = false, bool 不丑丘丒丘丈丗丗丐 = true, int 丙丟丆丒东丁东丟一 = 0, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null, string[] 一丐下三东丒丑世丕 = null, int 丘与业丗万世东丙三 = 1, string 与丑丟丙三丕丛丒且 = "", string 下万丅丙且且一业专 = "") { }

	internal static void 丟丒下三丑丂丁丘丙(string 下上下东业三且与丗, int 一丈丝丗与丌七丛丈, int 三丙丘不丁丑三丞丛, int 丂丝不丙丙丅丏专三, 丈上七上丙丙丂丂世 丁业三丗与丏与业丘, 三丌业丏专七丘三丕 丄东专丂下丁三丕三, bool 丙不丝丘万丌丞丟上 = false, bool 不丑丘丒丘丈丗丗丐 = true, string[] 一丐下三东丒丑世丕 = null, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null, int 丙丟丆丒东丁东丟一 = 0, int 丘与业丗万世东丙三 = 1, string 与丑丟丙三丕丛丒且 = "", string 下万丅丙且且一业专 = "") { }

}

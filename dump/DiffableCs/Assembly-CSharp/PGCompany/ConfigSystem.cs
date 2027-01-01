namespace PGCompany;

internal sealed class ConfigSystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__120_0; //Field offset: 0x8
		public static Predicate<ConfigId> <>9__149_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 丐丆丒三七丘丙丈丏() { }

		internal bool 丝丆丑丑丐丅丝丝世(ConfigId id) { }

	}

	private enum 万下丅丐丝丟丛丕一
	{
		None = 0,
		Downloading = 1,
		AwaitingList = 2,
	}

	[CompilerGenerated]
	private sealed class 丈丝丙万且丕不丏世
	{
		public Dictionary<int, byte[]> data; //Field offset: 0x10
		public string pathToStorage; //Field offset: 0x18
		public ConfigSystem <>4__this; //Field offset: 0x20

		public 丈丝丙万且丕不丏世() { }

		internal void 丈丘且丏世丝丟丒丁(Task<ulong> task) { }

		internal ulong 丟丏丞世丑万丒丏丝() { }

	}

	[CompilerGenerated]
	private sealed class 三丝丑上下一丘丒丈
	{
		public string pathToStorage; //Field offset: 0x10
		public 下且丑丘业下三丑丕 extras; //Field offset: 0x18
		public string appVersion; //Field offset: 0x20

		public 三丝丑上下一丘丒丈() { }

		internal 业东七丂上世丘东丗 丈世丂七丘上下世万() { }

	}

	private static class 上一丆专丈丐东丘丆
	{
		private const string 丙丝专丙东七丞丞丗; //Field offset: 0x0
		private const string 七丟上丄丘丆丆丒丄; //Field offset: 0x0

		internal static void 丈丅专丛上丆三丆万() { }

		private static string 丈丒不丅东丈丌七丒(string 丈世七丘丝丘丅三三) { }

		private static string 丛丁丛丙专不上丅丁(string 丈世七丘丝丘丅三三) { }

	}

	[CompilerGenerated]
	private sealed class 丐丑丌丛丌丂丄丑万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public List<List<ConfigId>> groups; //Field offset: 0x20
		public ConfigSystem <>4__this; //Field offset: 0x28
		private Enumerator<List<ConfigId>> <>7__wrap1; //Field offset: 0x30
		private List<ConfigId> <group>5__3; //Field offset: 0x48
		private bool <retrieveImmidiatelly>5__4; //Field offset: 0x50
		private float <waitTimeCurrent>5__5; //Field offset: 0x54
		private float <bundleWaitTime>5__6; //Field offset: 0x58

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
		public 丐丑丌丛丌丂丄丑万(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	private sealed class 业东七丂上世丘东丗
	{
		internal Dictionary<string, object> 万丛与三且一丌丞丈; //Field offset: 0x10
		internal ulong 且一丙一七丐丁丈丛; //Field offset: 0x18
		internal long 丘丕东丂丛丁丌丌丅; //Field offset: 0x20

		public 业东七丂上世丘东丗() { }

	}

	[CompilerGenerated]
	private sealed class 丛万七丘丐丌丗下丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ConfigSystem <>4__this; //Field offset: 0x20
		private float <waitTime>5__2; //Field offset: 0x28
		private int <answersAtRequest>5__3; //Field offset: 0x2C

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
		public 丛万七丘丐丌丗下丈(int <>1__state) { }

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

	private static Dictionary<ConfigId, string> 丌丙丛丒上丘丕丑上; //Field offset: 0x0
	private const string 丂丌专上与丌丙三丗; //Field offset: 0x0
	private const 丕一下丌不专业丞丙 丌丟丁丄丗丏丄且丒; //Field offset: 0x0
	private const string 丒丝丒下丙专丆丏丂; //Field offset: 0x0
	public const string 上一丟七丄且丟丌万; //Field offset: 0x0
	public const string 业三万专丄丕业丏丄; //Field offset: 0x0
	public const string 丏七丌丒东丟业丌丑; //Field offset: 0x0
	public const string 丄丄丕与丞三丆东丒; //Field offset: 0x0
	public const string 丘丒丑丒万丕丙丂丁; //Field offset: 0x0
	public const string 丝世下丗丆丕丌与丆; //Field offset: 0x0
	public const string 七丅丅丟与丝丌世丁; //Field offset: 0x0
	internal const float 丄万丛业丈丙一一丄; //Field offset: 0x0
	private const float 业丙丒一一丗丁业三; //Field offset: 0x0
	private const float 且专上丑上三世世丄; //Field offset: 0x0
	private const int 丒丂丄丐一七且丐丈; //Field offset: 0x0
	private const string 丙上丆不丈一丛东丂; //Field offset: 0x0
	private const string 专丁世丞东下丒丟专; //Field offset: 0x0
	private const string 上丂丑丟丝世丛上且; //Field offset: 0x0
	private const string 不上丘万丑丟与丟丟; //Field offset: 0x0
	private static Task<业东七丂上世丘东丗> 专丂丛丆丂且不丆丅; //Field offset: 0x8
	private static readonly string 业七一丄与丌业万丘; //Field offset: 0x10
	private static ConfigSystem 丈专丑丂丝丘丕世丏; //Field offset: 0x18
	private static Dictionary<string, ConfigId> 丅丒七不丄与丘丗丈; //Field offset: 0x20
	internal static readonly HashSet<ConfigId> 上丕丅东丞业不丘丑; //Field offset: 0x28
	private static string 世丏丐丗东业丙丙丂; //Field offset: 0x30
	private static readonly byte[] 丕丑业业下七丕世且; //Field offset: 0x38
	private static readonly byte[] 三丏丄业与丟丙丟上; //Field offset: 0x40
	private Dictionary<string, object> 丙东丕七丕专丑丛丛; //Field offset: 0x10
	private 丕一下丌不专业丞丙 丒丙丞丙与且丄专世; //Field offset: 0x18
	private Coroutine 丆万业世丗不一丄东; //Field offset: 0x20
	private bool 丕丗与丄丈东东丟丑; //Field offset: 0x28
	private 东丛且丛丝丘丗东丗 丏三丄不三丑与万丄; //Field offset: 0x30
	private float 丏丄且丑专下专且丙; //Field offset: 0x38
	private bool 丛丗丒丝万丞丛丂七; //Field offset: 0x3C
	private 世业丝丝东丕与不丙 丅丟丘一东丕不丟丘; //Field offset: 0x40
	private 丘一一上丌且不丗万 丙丝丌丌丄万丙万七; //Field offset: 0x48
	private bool 世丏丝三一专丘东丙; //Field offset: 0x50
	private Dictionary<string, string> 专丈丅东丂丐丐万一; //Field offset: 0x58
	private readonly HashSet<string> 丑丌丂东丐不上丙万; //Field offset: 0x60
	private 万下丅丐丝丟丛丕一 丟七丗业丁丙业专不; //Field offset: 0x68
	private bool 丐丏丛丁丞专东丙丒; //Field offset: 0x6C
	private int 丑丒丏丂丝丝下七丁; //Field offset: 0x70
	private Coroutine 丂且丆专东丈下丗世; //Field offset: 0x78
	private Action 丑万上丗上丛丛业丛; //Field offset: 0x80
	private bool 丄世丒丘丏丘东丒丑; //Field offset: 0x88
	private string 下丄丞下丗丐业下丑; //Field offset: 0x90
	private string 丁丅下万丏世丆专丞; //Field offset: 0x98
	private string 丂世世专一专丕丒与; //Field offset: 0xA0
	private string 一丗丁丈丑专丑专世; //Field offset: 0xA8
	private bool 丝丑七丌丁与丐丛丘; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <丗丒丟丂上不丐丐丘>k__BackingField; //Field offset: 0xB1
	[CompilerGenerated]
	private EventHandler<丌专丂丟东丘丛丞丒> 丟专与丅且丒三丙万; //Field offset: 0xB8
	[CompilerGenerated]
	private EventHandler 丑丗丁丒丂丂七丂七; //Field offset: 0xC0
	[CompilerGenerated]
	private EventHandler 下东下且与东专丒上; //Field offset: 0xC8
	[CompilerGenerated]
	private EventHandler 丆丐丝丕东丗丆专三; //Field offset: 0xD0
	private 丏业世丞丆丗专丆专 七丄三世下丗丟丘丙; //Field offset: 0xD8
	private 下且丑丘业下三丑丕 丛不丕丌丟丁丕三丝; //Field offset: 0xE0
	private Task 丗东丒下万丟一丘东; //Field offset: 0xE8
	private Dictionary<int, byte[]> 丆上三丂不丈七万与; //Field offset: 0xF0

	internal event EventHandler 丆丐丝丕东丗丆专三
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event EventHandler 下东下且与东专丒上
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event EventHandler 丑丗丁丒丂丂七丂七
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event EventHandler<丌专丂丟东丘丛丞丒> 丟专与丅且丒三丙万
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal bool 丁丌世丗专世丕丏丛
	{
		 get { } //Length: 87
	}

	internal 丕一下丌不专业丞丙 丁丙七丕丞上一丄丆
	{
		 set { } //Length: 612
	}

	internal 下且丑丘业下三丑丕 七丂下丆丝下丙万与
	{
		 get { } //Length: 110
	}

	private static bool 万丆丅与业丌丁丘丛
	{
		 get { } //Length: 64
	}

	internal static Dictionary<string, ConfigId> 万丒丈丛丛丏丅丝丁
	{
		 get { } //Length: 161
	}

	internal bool 三万丑万东丅专不不
	{
		 get { } //Length: 8
	}

	private 世业丝丝东丕与不丙 下丐丛丛丈不丐丂丅
	{
		 get { } //Length: 257
	}

	private Dictionary<string, object> 丏丗丌业丈丗丘三丄
	{
		 get { } //Length: 528
	}

	internal string 专丌丄与三七不丌丑
	{
		 get { } //Length: 30
	}

	private 丏业世丞丆丗专丆专 丗上万且不专丂万丘
	{
		 get { } //Length: 171
	}

	internal bool 丗丐丁与丈丐丙丞万
	{
		 get { } //Length: 116
	}

	internal bool 丕丄七丅且丌且且丏
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal static bool 世丑丅下世不丞丞下
	{
		 get { } //Length: 83
	}

	internal string 世丙丘七丛东与一丕
	{
		 get { } //Length: 31
	}

	internal 丕一下丌不专业丞丙 丘丕丝且与丄丘一一
	{
		 get { } //Length: 83
	}

	private Task 丙丌丂丏丗世下丙丄
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	private 丘一一上丌且不丗万 丙丟丛丗丕丙且丙万
	{
		 get { } //Length: 337
	}

	internal bool 业丝三七丙业东专丒
	{
		 get { } //Length: 8
	}

	internal static int 东丁丟丆下世不丕七
	{
		 get { } //Length: 332
	}

	internal static ConfigSystem 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 729
	}

	private static ConfigSystem() { }

	private ConfigSystem() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void PrewarmStorageReadBeforeFirstScene() { }

	private void 一七丟与丄专专一丛(List<丞丅丏丐且万丒万不> 丈丌专丄一且丄万业, string 下不丂丁丄丐与丝上) { }

	private static ulong 一丙丄丗丛丁东丗丕(Stream 丘丕丏丛丈丏一与丞) { }

	internal 丕一下丌不专业丞丙 丁三下且上三不丝不() { }

	internal string 丂丁业丟下世丗丌丘() { }

	private Dictionary<string, string> 丂上丄三丄一一丌丙() { }

	internal static bool 丂丌不丈七丑专东丌(ulong 下下丙七丘且丕丐丝) { }

	internal bool 丂丒丑与丟世一丗丏() { }

	[CompilerGenerated]
	internal void 丂丟专丌专丕丞丞丟(EventHandler<丌专丂丟东丘丛丞丒> 丁丗世下七丒丑丏丒) { }

	internal static void 七专丟丈丒专丌丕不() { }

	private static void 七且七丂丟丏业丈丐() { }

	private string 丄丅不丑丝七丈丞万(ConfigId 丂丈丄不丘丅不丏东, string 丈世七丘丝丘丅三三) { }

	internal string 丄丅不丑丝七丈丞万(ConfigId 丂丈丄不丘丅不丏东) { }

	private static ConfigId 丄丑上万丝不七东万(string 丟丞万且万丁丏不不) { }

	internal static void 丄丑上丘上丙丅丛丝() { }

	[CompilerGenerated]
	private void 丄世下丒三丒东丑丒(Dictionary<int, byte[]> 七上业丄丙七三丏下) { }

	private void 丄丟丁丅丆丒丌与上() { }

	private string 丅丆丂丏丙世丞丝丏() { }

	private void 丅世丌丈上丑一不丗() { }

	private byte[] 丆丂丑丆丝丒丘丁业(ConfigId 丂丈丄不丘丅不丏东) { }

	private static 下且丑丘业下三丑丕 丆万丆丒上七一丅丐() { }

	private static Dictionary<string, object> 丆丛丕丑丅丅一丞上(业东七丂上世丘东丗 万丁丘三丅三丛丙世, long 丌丘丙丑丛不万不下) { }

	private static string 丆东丟丝丘丏上一三() { }

	private 丏业世丞丆丗专丆专 万一丝且丒丈下丗丐() { }

	private void 万丅丅丑丛丘丙七丛() { }

	[CompilerGenerated]
	internal void 万万丕专业且专丒与(EventHandler 丁丗世下七丒丑丏丒) { }

	private void 万丗丒世丙丄丙三丕(string 下不丂丁丄丐与丝上, string 丞丁丐世丅丛丕丈丝, Dictionary<string, string> 下丘万丗丛丕丂丞与) { }

	private static bool 万丙丝丞丂三丁丛且(object 丕丟三万丘丕与三丒, out int 丁丗世下七丒丑丏丒, out Exception 七丝丙丌丈丏丄世下) { }

	private 丘一一上丌且不丗万 丈丌丛丙三丈且丒丈() { }

	private static string 三丁与专丝丙丕丄与() { }

	private static Dictionary<int, byte[]> 三不丐七万丁万丕丘(Dictionary<int, object> 丌丟丝上丘丒丟东万) { }

	private static bool 三丒丕丆丙世丗东且() { }

	private static void 三丝丈不丌东丆业丄(Dictionary<object, object> 七上业丄丙七三丏下, Dictionary<string, object> 丄丝丆东丘上丞丒世) { }

	private void 上丐丗丒万丁丈丙一() { }

	private static Dictionary<string, ConfigId> 上丕丏三专丗丞丁专() { }

	internal static bool 上丘与世丆且专丝丂(string 丛一且丝丈三七丂丂, ulong 下下丙七丘且丕丐丝) { }

	internal static bool 上业上丆丛丈万东业(string 专丈丞丙专丂丟丗丕) { }

	internal static string 下业万下丆万丒丘万() { }

	private 世业丝丝东丕与不丙 下业上丐且丑丗不丁() { }

	private void 丌丘丁丗下一下丝丑(List<ConfigId> 丗丘一丈丛丁丝三与) { }

	[CompilerGenerated]
	internal void 丌丘丒丒世丆专七丞(EventHandler 丁丗世下七丒丑丏丒) { }

	internal static Version 不上丙丄丆丝丙世一() { }

	[CompilerGenerated]
	internal void 与丁丘专丁丁丑三丕(EventHandler 丁丗世下七丒丑丏丒) { }

	private Dictionary<string, object> 与不上丝丂丝上丅丙() { }

	internal static int 与丒不丝丘丈东丙一() { }

	private static bool 与专且丁丄丐丞丙丙(Dictionary<string, object> 东丙丏丄三上丘丕丙) { }

	internal static Dictionary<string, ConfigId> 与业丙丞丘丂丘三丕() { }

	internal static ConfigSystem 与丟丏丏丌丛丟专丝() { }

	internal bool 丏一三不不专丞丑丞() { }

	internal static string 丐一一丞丒丕上丐丏(ConfigId 丂丈丄不丘丅不丏东) { }

	private void 丐七丏丘上丈丟丌丛(string 丈世七丘丝丘丅三三, string 丁丟世丏三丛万丌丝, byte[] 丟丑丁专万丄不丈丅) { }

	private static 业东七丂上世丘东丗 丐丏丌丒丗丐万丁上(string 丐万万丝三专不丆且, 下且丑丘业下三丑丕 专丘万丗丒丁一丛丌, string 丙丝业丌世业下一东) { }

	private static void 丐专万丂下丆丆丝丅() { }

	private bool 丑与专与丗一丁丄丛(Dictionary<string, object> 东丙丏丄三上丘丕丙) { }

	[IteratorStateMachine(typeof(丐丑丌丛丌丂丄丑万))]
	private IEnumerator 丒丁丟丐丝东丝丒不(List<List<ConfigId>> 丙丐丛丒丆丅且丏丌) { }

	private static 业东七丂上世丘东丗 丒丌丅丙业丐丗与丂(out long 丌丘丙丑丛不万不下) { }

	[NotNull]
	private static List<ConfigId> 丒丛且丙丗七丅丕丟() { }

	private static void 专丂三且东丑丂丐七(string 丟丞万且万丁丏不不) { }

	private static void 专三世丑丅世丏丁七(ulong 丙与下七专丏且万上) { }

	internal void 专上丞丕丌一东丈不(Dictionary<int, object> 丌丟丝上丘丒丟东万) { }

	private Dictionary<string, object> 专下丒一与丒且不丐(Dictionary<int, byte[]> 丏丄七丕专七丒万丐) { }

	internal void 专且丞且丑丘业丈丌(丕一下丌不专业丞丙 丁丗世下七丒丑丏丒) { }

	private static 丕一下丌不专业丞丙 专东丛丟丕万丄丐下(丕一下丌不专业丞丙 丒丂与一丟丅丅丟业) { }

	private void 丗一丂不丌丂丛上不(Dictionary<string, object> 东丙丏丄三上丘丕丙, Dictionary<object, object> 丐丌丕丟丘专丒丐万, List<byte[]> 七丘丟专丙丗丒丛丕) { }

	[CompilerGenerated]
	private void 丗丗七丂世丕丙丅丏(bool 丁丗世下七丒丑丏丒) { }

	internal bool 丗丘不丕丗丛丅且丛() { }

	private void 丗丛万三丏业一丛丅(List<丞丅丏丐且万丒万不> 丈丌专丄一且丄万业) { }

	private void 丗丝丕专丈丐专业丌(Task 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丗丝业一丑世东丌丞(EventHandler 丁丗世下七丒丑丏丒) { }

	private static string 且且丙东丗丅丈丄丛() { }

	private static EmbeddedConfig 且东丗上丅丏世三万() { }

	internal string 且东丗专丝东丕东与() { }

	private void 丕丂东三一丛专丌万() { }

	internal byte[] 丕丆丆且东丙与丕与(ConfigId 丂丈丄不丘丅不丏东) { }

	private List<东丁上世世上丄丘上> 丕万丘丈丈且丌且专(Dictionary<string, object> 东丙丏丄三上丘丕丙, List<byte[]> 七丘丟专丙丗丒丛丕, List<丌专丂丟东丘丛丞丒> 业丂丟业丕丗上丑丂, string 且丕丝丘世丈三世且) { }

	private void 丕下丗专丒与七丞丒() { }

	internal byte[] 丕丙业丟丁丄丑丆且(ConfigId 丂丈丄不丘丅不丏东) { }

	[CompilerGenerated]
	internal void 世七丐丛丝丙丝丌丕(EventHandler<丌专丂丟东丘丛丞丒> 丁丗世下七丒丑丏丒) { }

	private void 世丑世丁丞丏丐七丆(List<string> 上丂丄丑东丕丝东一) { }

	internal string 世丛丆不丌丙丌万丈(ConfigId 丂丈丄不丘丅不丏东) { }

	private string 世丛丆不丌丙丌万丈(string 丈世七丘丝丘丅三三) { }

	internal void 丘丛不丅丘与不上丆(Dictionary<string, object> 业丌丘世三丘丂不万) { }

	[CompilerGenerated]
	private void 丙丁丌与丟业丂业丌() { }

	internal static List<ConfigId> 丙丆丄丌丅不丗丆三() { }

	private static bool 丙万东丝丕丅丏下丒() { }

	private static void 丙丌丁丏丑丆丒丒丛() { }

	private void 丙丌世丏专丑东丘且(bool 丌下下丕东业丑丐丑, bool 不三上丅丙丝下丄上) { }

	private Task 丙丗丝下且丏丏且丙() { }

	private void 丙丞丗丂丘万丝丑丅(List<丌专丂丟东丘丛丞丒> 业丂丟业丕丗上丑丂, string 且丕丝丘世丈三世且) { }

	internal static bool 业丑丗丑丙业七丕万() { }

	private bool 业丘丐万万且丛丑丌() { }

	[CompilerGenerated]
	internal void 业业三业丁丛丆丛丑(EventHandler 丁丗世下七丒丑丏丒) { }

	[NotNull]
	private List<List<ConfigId>> 丛丂丛丅七东丞丌业() { }

	[IteratorStateMachine(typeof(丛万七丘丐丌丗下丈))]
	private IEnumerator 丛丂丝丅万丙丆业丌() { }

	internal Dictionary<string, object> 丛丟丐不丄丝丆丆丙() { }

	internal static string 东上丛丟丈且与丏丁(ConfigId 不丟丏丑丆丄丝丛丑) { }

	internal bool 东丗丛丈丟丗丑丑丌() { }

	internal void 东世丅丝丁与丁丘丙(Action 丒丘丅丘丂丗丕丆上) { }

	internal 下且丑丘业下三丑丕 丝丆不丝丌业丙七下() { }

	[CompilerGenerated]
	internal void 丝丌丘东丏丟丘丞丆(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal bool 丝丙丝丈丒下且七丟() { }

	private void 丝业不万一上且丄丗(bool 东丗丄丒专丂业丄不) { }

	internal static bool 丞上丛七丂丄七丆丅(Dictionary<int, byte[]> 丏丄七丕专七丒万丐, 下且丑丘业下三丑丕 专丘万丗丒丁一丛丌, string 丙丝业丌世业下一东, out Dictionary<string, object> 丁丑丏丄世丐业丏丗) { }

	private bool 丞丏丌丗上丒上且与(List<ConfigId> 丘东丆丐丐与三业丗) { }

	[CompilerGenerated]
	private void 丞丑丂丆丄丘东丛丙(Dictionary<int, byte[]> 丅七丑丙丝丙与万东) { }

	internal void 丟丐丁东丟三万丘丈(ConfigId 不丟丏丑丆丄丝丛丑) { }

	internal void 丟丐丁东丟三万丘丈(ConfigId 万七丅东丙丆丝一一, string 丛丐丄万丞与丑七上) { }

}

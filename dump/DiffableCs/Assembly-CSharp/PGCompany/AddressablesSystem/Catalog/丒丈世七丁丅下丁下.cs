namespace PGCompany.AddressablesSystem.Catalog;

internal static class 丒丈世七丁丅下丁下
{
	internal delegate 丂丞且丗一丐丆东丘
	{

		public 丂丞且丗一丐丆东丘(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(string 丗丟且丆丑丆东丒不, out 与丅三丏不丈丙丞三 三丁丅一丆丘与丝丂, out string 万丙丘专丑专丌专丞, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual bool EndInvoke(out 与丅三丏不丈丙丞三 三丁丅一丆丘与丝丂, out string 万丙丘专丑专丌专丞, IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual bool Invoke(string 丗丟且丆丑丆东丒不, out 与丅三丏不丈丙丞三 三丁丅一丆丘与丝丂, out string 万丙丘专丑专丌专丞) { }

	}

	[CompilerGenerated]
	private sealed class 丈丗东专丟不丐一丝
	{
		public List<string> errors; //Field offset: 0x10
		public List<string> catalogIds; //Field offset: 0x18
		public int index; //Field offset: 0x20
		public int saved; //Field offset: 0x24
		public int generation; //Field offset: 0x28
		public Stopwatch stopwatch; //Field offset: 0x30
		public Action<bool> onDone; //Field offset: 0x38
		public Action<string> skip; //Field offset: 0x40
		public 与丅三丏不丈丙丞三 files; //Field offset: 0x48
		public string catalogId; //Field offset: 0x50

		public 丈丗东专丟不丐一丝() { }

		internal void 与丑丙东一与丅丐世(string error) { }

		internal void 专丒一丏丟三丙丛三(bool hashOk, string hashText, string hashError) { }

	}

	[CompilerGenerated]
	private sealed class 三丏丑世丂丅业与专
	{
		public int generation; //Field offset: 0x10
		public Stopwatch stopwatch; //Field offset: 0x18
		public Action<int> onDone; //Field offset: 0x20
		public AsyncOperationHandle<List<string>> handle; //Field offset: 0x28

		public 三丏丑世丂丅业与专() { }

		internal void 丛万丏丕丘丙下丙丏(AsyncOperationHandle<List<string>> operation) { }

	}

	internal sealed class 与丅三丏不丈丙丞三
	{
		internal string 丆丈不丒丑万丗丝丟; //Field offset: 0x10
		internal string 一东一丟丙丙丆丝一; //Field offset: 0x18
		internal string 丕丝七丈丘不丐与丅; //Field offset: 0x20

		public 与丅三丏不丈丙丞三() { }

	}

	[CompilerGenerated]
	private sealed class 丏丂三丙专丛万万丘
	{
		public string remoteHash; //Field offset: 0x10
		public 丈丗东专丟不丐一丝 CS$<>8__locals1; //Field offset: 0x18

		public 丏丂三丙专丛万万丘() { }

		internal void 专不下丅丆与丗丞丂(bool ok, string json, string error) { }

	}

	[CompilerGenerated]
	private sealed class 丐丂丌丒丐丑且丌丄
	{
		public List<string> found; //Field offset: 0x10
		public 三丏丑世丂丅业与专 CS$<>8__locals1; //Field offset: 0x18

		public 丐丂丌丒丐丑且丌丄() { }

		internal void 上丄丄东丗丗丂丒丌(bool compatible, string reason) { }

	}

	[CompilerGenerated]
	private sealed class 丘丂丛丛丗下丄丁丈
	{
		public UnityWebRequest request; //Field offset: 0x10
		public string url; //Field offset: 0x18
		public Action<bool, string, string> done; //Field offset: 0x20

		public 丘丂丛丛丗下丄丁丈() { }

		internal void 与专世丁丄专丒下丘(AsyncOperation _) { }

	}

	[CompilerGenerated]
	private sealed class 丞丛专丑丒丈丘丈丗
	{
		public string json; //Field offset: 0x10
		public 丏丂三丙专丛万万丘 CS$<>8__locals2; //Field offset: 0x18

		public 丞丛专丑丒丈丘丈丗() { }

		internal void 丂丛丂东丂丌丝丆丁(bool compatible, string reason) { }

	}

	internal const int 丞不三不丁丞丌三丄; //Field offset: 0x0
	internal const int 丈丞业三上业丛丞上; //Field offset: 0x0
	internal const double 丒丈丝下不丁丂丆丙; //Field offset: 0x0
	internal const double 三丅丁丆万东三丝不; //Field offset: 0x0
	private const string 与上七丗丐且世丞七; //Field offset: 0x0
	private const string 丂不丌丆下丌上下专; //Field offset: 0x0
	internal const double 丙丙下丐与丒三丌万; //Field offset: 0x0
	private static 一丆丗上万东上丞丑 世世丆丛且丘丛丗丄; //Field offset: 0x0
	private static readonly ProfilerMarker 丛丈丝业万丕万丑丏; //Field offset: 0x8
	private static readonly 丆丝七且丙一丗丙专 且丒丝专丂丐丕丌与; //Field offset: 0x10
	private static bool 业丂丌专丄业丈丈业; //Field offset: 0x18
	private static bool 丄万丆且丄三丛丞三; //Field offset: 0x19
	private static bool 丈丞上一丕东专丐丄; //Field offset: 0x1A
	private static int 丗与丈丏且一业丘三; //Field offset: 0x1C
	private static int 丙万丄一上且不七一; //Field offset: 0x20
	private static DateTime 七丛丏丙不丂丙丟不; //Field offset: 0x28
	private static DateTime 上世丂丘丏丏丘丛七; //Field offset: 0x30
	private static 丂丞且丗一丐丆东丘 丗丁七三丐丅丞丞丏; //Field offset: 0x38
	private static Action<string, int, Action<bool, string, string>> 丕万丈丐业丙丂丘丌; //Field offset: 0x40
	private static Action<string, string, Action<bool, string>> 丐专丐丁丕丛不丏丈; //Field offset: 0x48
	private static readonly List<string> 丆东万丝丕业丘七丒; //Field offset: 0x50
	private static readonly HashSet<string> 丝丅丏丆且丅与东七; //Field offset: 0x58

	internal static int 丌丘七丅专一丅丄世
	{
		 get { } //Length: 164
	}

	internal static bool 世世丄丂丄丑世丛与
	{
		 get { } //Length: 108
	}

	internal static bool 丙丑万丒丏丑丝丐万
	{
		 get { } //Length: 22
	}

	internal static bool 丟丄不丂丛丑丄丐万
	{
		 get { } //Length: 418
	}

	private static 丒丈世七丁丅下丁下() { }

	private static void 丁丁上丘专丄丕丁丂(int 且三下丁丆丌下丑丞, Stopwatch 一丘丝专万七上丞丛, List<string> 丐丈丞丛丞丂丌丄丟, int 丘丙丝与专丆东丞丘, string 万丙丘专丑专丌专丞, Action<int> 丒丘丅丘丂丗丕丆上) { }

	internal static bool 七七丕丙丈东丘丘世(int 丛丞丈丗丄丈丞丒丄, string 万丙丘专丑专丌专丞) { }

	internal static bool 七万丄丈丆丏丕与与(string 丈丟丐与三丕丈万七) { }

	private static bool 丄下丅丆一丅丛丄三(int 且三下丁丆丌下丑丞, int 丐与丆丟三七专丘东, string 一下丅且三丄丘丆丐) { }

	internal static void 丅丁世三业丝丏世东() { }

	internal static List<string> 丅丒丐丘丂东丝丂丒(string 丛不丆丗丟丅丅丐七) { }

	internal static bool 丅丕三下万丗万丛丘() { }

	private static void 丈丛一七下丏与丙一(List<string> 万丒业丐丞万丌丕丒, int 丒丐丑万丝丗七丕丑, int 丛丞丈丗丄丈丞丒丄, List<string> 丕专丙丞丘丗上七丘, int 且三下丁丆丌下丑丞, Stopwatch 一丘丝专万七上丞丛, Action<bool> 丒丘丅丘丂丗丕丆上) { }

	private static void 三三丑一上下丞丛丛(Action<T> 丈七丅丌业丏丒丑不, T 丁丗世下七丒丑丏丒) { }

	internal static void 三不世丅下丆丌丒七(Action<bool> 丒丘丅丘丂丗丕丆上) { }

	internal static int 三业三丗上丝丙丁丙() { }

	internal static bool 上丁丑世丗丄且业世() { }

	private static void 下丄东丙丑丅丅丏东(int 且三下丁丆丌下丑丞, Stopwatch 一丘丝专万七上丞丛, int 丛丞丈丗丄丈丞丒丄, List<string> 丕专丙丞丘丗上七丘, Action<bool> 丒丘丅丘丂丗丕丆上) { }

	private static bool 下丌一七下且丌丁业(int 且三下丁丆丌下丑丞, Stopwatch 一丘丝专万七上丞丛, int 丛丞丈丗丄丈丞丒丄, List<string> 丕专丙丞丘丗上七丘, Action<bool> 丒丘丅丘丂丗丕丆上) { }

	internal static bool 下丑不丞七东丛丘丅() { }

	internal static bool 不与丅丘丆丕七三东(string 丈丟丐与三丕丈万七, out string 且下丘丟三丘七丄七) { }

	private static bool 与一丏丐丕业世丂丕(string 一下丅且三丄丘丆丐, DateTime 丘不世下世世丙丌万, double 丝丗东丒世丌丗丏丅) { }

	private static string 丏世丄丞丕丆丁业一(string 丁丗世下七丒丑丏丒, int 丞世丕丄丁世丌不丄) { }

	internal static void 丒丅七丟丏与丆三丛(Action<int> 丒丘丅丘丂丗丕丆上) { }

	internal static void 丕上丙丙且丆不丄丂(一丆丗上万东上丞丑 三专三三丆丗丞丄丆, Action 丟丑丁专万丄不丈丅) { }

	private static string 丙丝丐丛七且丆丕下(bool 万丄与丁丟丟丆丒上, DateTime 丘不世下世世丙丌万) { }

	private static bool 业丄丛东与丅东与丛(string 丗丟且丆丑丆东丒不, out 与丅三丏不丈丙丞三 三丁丅一丆丘与丝丂, out string 万丙丘专丑专丌专丞) { }

	internal static string 丛丆万丗世业丅丌丄() { }

	private static string 丛丆万丗世业丅丌丄(Exception 上丙丈下丆丞丕世丒) { }

	private static void 丛丈一丙丙丁丒丌丕(string 丑丟丐三丟下丟丐丒, int 丝丆不丛一东东下丄, Action<bool, string, string> 丙丑丟丈三丗一上丆) { }

	private static void 丝与丑上丗丕丅东丕(Action<bool, string, string> 丙丑丟丈三丗一上丆, bool 丛丏丆丘丅七丈丐丝, string 丄七丏丝万万丈三且, string 万丙丘专丑专丌专丞) { }

	internal static void 丞丞与丄下丝丆丗万() { }

}

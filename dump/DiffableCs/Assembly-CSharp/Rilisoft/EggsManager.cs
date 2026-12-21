namespace Rilisoft;

public class EggsManager : Singleton<EggsManager>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EggIncubatorProgress, Int32> <>9__33_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丙丁丏丕丝业丆丌丞(EggIncubatorProgress e) { }

	}

	[CompilerGenerated]
	private sealed class 一丌丁且丟专且且世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public EggsManager <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <wait>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 一丌丁且丟专且且世(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 与万上且丆丒丕丌丄
	{
		public EggsManager <>4__this; //Field offset: 0x10
		public bool ready; //Field offset: 0x18

		public 与万上且丆丒丕丌丄() { }

		internal bool 丌丂且上三与丂丗一(EggIncubatorProgress e) { }

	}

	[CompilerGenerated]
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public EggsManager <>4__this; //Field offset: 0x10
		public EggIncubatorProgress egg; //Field offset: 0x18
		public Action<List`1<七丗丛丁丗与三不万>> onHatched; //Field offset: 0x20
		public bool shouldEquip; //Field offset: 0x28
		public 丘七上丌下丄丄世丒 hatchEggParams; //Field offset: 0x30

		public 丘东上丄丘丄丆丞丐() { }

		internal void 丟丁丘丘世下上世不(丑丗丘专丏丕世丛丝 rollResult) { }

	}

	internal static readonly int 上东三丛丏不世丅上; //Field offset: 0x0
	private const float 七三丝丙与丘且丙丒; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 不与丅丑丙专不丏东; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 丘丛世世丒丅丕万丕; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<EggIncubatorProgress> 丗丐万丞且丌丅且丞; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丘七上丌下丄丄世丒> 一且丞丕丞一东丅丌; //Field offset: 0x20
	private static String[] 七上七丕不三丞丒丏; //Field offset: 0x28
	private static List<String> 与丙丟万一专专丁下; //Field offset: 0x30
	private readonly HashSet<Int32> 业丄东丞丛丑丞一丟; //Field offset: 0x20

	internal static event Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丘七上丌下丄丄世丒> 一且丞丕丞一东丅丌
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 不与丅丑丙专不丏东
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 丗丐万丞且丌丅且丞
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<EggIncubatorProgress> 丘丛世世丒丅丕万丕
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static long 丁专下丌下万丝丕丂
	{
		internal get { } //Length: 64
	}

	internal static IReadOnlyList<String> 七丗丈丐丒东丝七丁
	{
		internal get { } //Length: 79
	}

	private static EggsManager() { }

	public EggsManager() { }

	private void OnEnable() { }

	private void OnInstanceCreated() { }

	internal bool 丁丗万丛丌丈丛丁丗(EggIncubatorProgress 丟丁丆丗丆丂丆与丐) { }

	internal bool 丁丗万丛丌丈丛丁丗(不三不丑丐丕与万世 丛专丝丝且丕七东丞) { }

	internal int 丂万丏丐丘丐丘且丑() { }

	[CompilerGenerated]
	internal static void 丂丛业丁丟上丌丛业(Action<EggIncubatorProgress> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丄丅丗丄丐丐业丂丅(Action<EggIncubatorProgress> 丒丂丐丘丂三丅丐丕) { }

	internal EggIncubatorProgress 丅一丕丐丆世丝丄七(int 丛丛丈丂且丗东且世) { }

	private static int 丅万丄丄三丁丐丌丙(丑丌七丛丘丅丛丏丌 丂专丌丂丂丙丈与东) { }

	internal static 丕东丏专丂七东且丟 丅不专业丝丛丙一且(string 丝丅不丝丂下丕丐丛) { }

	internal void 丆丈丄丙丟丞丑万下(不三不丑丐丕与万世 丛专丝丝且丕七东丞, int 丒与丕不与丏丅丌上) { }

	internal EggIncubatorProgress 丆丌丑东丆丈丞三丌(string 丝丅不丝丂下丕丐丛) { }

	internal EggIncubatorProgress 丆丌丑东丆丈丞三丌(丕东丏专丂七东且丟 业丑丞世丝丟丞丂丕) { }

	[CompilerGenerated]
	internal static void 万且丕一丑上上东丒(Action<EggIncubatorProgress> 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(一丌丁且丟专且且世))]
	private IEnumerator 丈七丁万丐丕丅丏丆() { }

	internal void 丈七三丐丐丒不且丒(不三不丑丐丕与万世 丛专丝丝且丕七东丞, 七丗丛丁丗与三不万 丕业丕丄三丏丗七专, Action 万丒丕丙丂丘一丆丂, Action 七丘丗七世丛丌丝不) { }

	[CompilerGenerated]
	internal static void 三七业世不丐丝万万(Action<EggIncubatorProgress> 丒丂丐丘丂三丅丐丕) { }

	internal static string 三专丁世七丕业丒下(int 丛丛丈丂且丗东且世) { }

	[CompilerGenerated]
	internal static void 上丁专丐丕丟丅丒丈(Action<EggIncubatorProgress> 丒丂丐丘丂三丅丐丕) { }

	private void 下丄业丒业丁且丑丟(EggIncubatorProgress 丟丁丆丗丆丂丆与丐) { }

	internal List<EggIncubatorProgress> 下丑丆丏丁丛专丙丌() { }

	private void 丌不丏上丄丘丅丐丟(EggIncubatorProgress 丙丂东丙丛专丟丗三) { }

	internal static 丁专且七专丙丐丛丘 不与世丕丂丕七丝丑(EggIncubatorProgress 丟丁丆丗丆丂丆与丐) { }

	internal bool 与上丂丏万丐不丟专(string 丝丅不丝丂下丕丐丛) { }

	internal bool 与丌一丁一丈专丙与(EggIncubatorProgress 丟丁丆丗丆丂丆与丐) { }

	internal static long 丏三丈丘丞丘丏丒丟() { }

	[CompilerGenerated]
	internal static void 丏丐丘丞丘丕不丄专(Action<EggIncubatorProgress> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丏丙丄丞七丐丑丂业(Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丘七上丌下丄丄世丒> 丒丂丐丘丂三丅丐丕) { }

	internal static IReadOnlyList<String> 丑下与丁下东万丑三() { }

	[CompilerGenerated]
	internal static void 丑丒丏业上且丝下七(Action<EggIncubatorProgress, Dictionary`2<String, Int32>, 丘七上丌下丄丄世丒> 丒丂丐丘丂三丅丐丕) { }

	internal EggIncubatorProgress 丑专丛下下丁不专丂() { }

	internal Dictionary<String, Int32> 丑东丘丌丟丄丅丈与(EggIncubatorProgress 丘丌丂丌七七丆丟下) { }

	private static bool 丒丄一丑万七丆丑万(PetInfo 丗一丙丛丐东丄丛丞, bool 七东与一三丁丐丛丛, ItemRarity 丕丆丐专丅一专上专) { }

	private void 专丌丟且丒下丑丘三(EggIncubatorProgress 丙丂东丙丛专丟丗三) { }

	internal int 专丛不下丈万万上三(EggIncubatorProgress 丟丁丆丗丆丂丆与丐, out bool 业丝丝丟丏丄三丒丞) { }

	internal int 专丛不下丈万万上三(EggIncubatorProgress 丟丁丆丗丆丂丆与丐) { }

	internal List<EggIncubatorProgress> 丕万丑东上东丙丂世() { }

	internal static string 世丄丌一下丁东下丑(EggIncubatorProgress 丙丂东丙丛专丟丗三) { }

	internal List<EggIncubatorProgress> 世丏不业业丆三丝下(bool 与东丒下丈且丐丕上) { }

	internal bool 丘丁丐丑丐下丄丌万(不三不丑丐丕与万世 丛专丝丝且丕七东丞, 丘七上丌下丄丄世丒 世东且丐丕丝丏丙东, Action<List`1<七丗丛丁丗与三不万>> 丛与丑三丘丆下丝东) { }

	internal bool 丘丁丐丑丐下丄丌万(EggIncubatorProgress 丙丂东丙丛专丟丗三, 丘七上丌下丄丄世丒 世东且丐丕丝丏丙东, Action<List`1<七丗丛丁丗与三不万>> 丛与丑三丘丆下丝东) { }

	internal 不三不丑丐丕与万世 业丙丌万丁丅丌丂专() { }

	[CompilerGenerated]
	private bool 丛且丘丑下丛丕丂丄(EggIncubatorProgress 世与丄不丕上世丄丆) { }

	internal void 东万三丟东与丏万丙(不三不丑丐丕与万世 丛专丝丝且丕七东丞, 七丗丛丁丗与三不万 丕业丕丄三丏丗七专, Action 万丒丕丙丂丘一丆丂, Action 七丘丗七世丛丌丝不) { }

	internal EggIncubatorProgress 丝上丞万丟与丅丒丒(string 丅丐丝与一丌丛丑丒) { }

	private static Dictionary<String, Int32> 丞丐三专丁世丄且一(丑丗丘专丏丕世丛丝 上丁丏专丘丘丝丗丑) { }

	internal void 丟丐万下丞三下丘与(string 丝丅不丝丂下丕丐丛) { }

	internal void 丟丐万下丞三下丘与(不三不丑丐丕与万世 丛专丝丝且丕七东丞) { }

}

namespace PuppeteerSharp;

internal class ChromiumLauncher : LauncherBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, bool> <>9__6_0; //Field offset: 0x8
		public static Func<string, bool> <>9__7_0; //Field offset: 0x10
		public static Func<string, bool> <>9__7_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <GetDefaultArgs>b__6_0(string arg) { }

		internal bool <PrepareChromiumArgs>b__7_0(string argument) { }

		internal bool <PrepareChromiumArgs>b__7_1(string i) { }

	}

	[CompilerGenerated]
	private static readonly string[] <DefaultArgs>k__BackingField; //Field offset: 0x0

	internal static string[] DefaultArgs
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static ChromiumLauncher() { }

	public ChromiumLauncher(string executable, LaunchOptions options) { }

	[CompilerGenerated]
	internal static string[] get_DefaultArgs() { }

	internal static string[] GetDefaultArgs(LaunchOptions options) { }

	private static ValueTuple<List<string>, TempDirectory> PrepareChromiumArgs(LaunchOptions options) { }

	public override string ToString() { }

}

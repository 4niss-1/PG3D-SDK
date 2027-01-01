namespace PuppeteerSharp;

internal class FirefoxLauncher : LauncherBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, bool> <>9__3_0; //Field offset: 0x8
		public static Func<string, bool> <>9__4_0; //Field offset: 0x10
		public static Func<KeyValuePair<string, object>, string> <>9__5_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string <CreateProfile>b__5_0(KeyValuePair<string, object> i) { }

		internal bool <GetDefaultArgs>b__3_0(string arg) { }

		internal bool <PrepareFirefoxArgs>b__4_0(string a) { }

	}

	internal static readonly string[] _defaultArgs; //Field offset: 0x0

	private static FirefoxLauncher() { }

	public FirefoxLauncher(string executable, LaunchOptions options) { }

	private static void CreateProfile(TempDirectory tempUserDataDirectory) { }

	internal static string[] GetDefaultArgs(LaunchOptions options) { }

	private static ValueTuple<List<string>, TempDirectory> PrepareFirefoxArgs(LaunchOptions options) { }

	public override string ToString() { }

}

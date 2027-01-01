namespace Firebase.Platform;

internal static class PlatformInformation
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string> <>9__6_0; //Field offset: 0x8
		public static Func<string> <>9__18_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <get_DefaultConfigLocation>b__6_0() { }

		internal string <get_RuntimeVersion>b__18_0() { }

	}

	private static string runtimeVersion; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static float <RealtimeSinceStartupSafe>k__BackingField; //Field offset: 0x8

	internal static string DefaultConfigLocation
	{
		 get { } //Length: 287
	}

	internal static bool IsAndroid
	{
		 get { } //Length: 71
	}

	internal static bool IsIOS
	{
		 get { } //Length: 114
	}

	internal static float RealtimeSinceStartup
	{
		 get { } //Length: 9
	}

	internal static float RealtimeSinceStartupSafe
	{
		[CompilerGenerated]
		 set { } //Length: 69
	}

	internal static string RuntimeName
	{
		 get { } //Length: 44
	}

	internal static string RuntimeVersion
	{
		 get { } //Length: 387
	}

	internal static string get_DefaultConfigLocation() { }

	internal static bool get_IsAndroid() { }

	internal static bool get_IsIOS() { }

	internal static float get_RealtimeSinceStartup() { }

	internal static string get_RuntimeName() { }

	internal static string get_RuntimeVersion() { }

	[CompilerGenerated]
	internal static void set_RealtimeSinceStartupSafe(float value) { }

}

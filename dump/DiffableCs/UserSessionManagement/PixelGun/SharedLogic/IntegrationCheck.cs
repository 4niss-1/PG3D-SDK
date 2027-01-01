namespace PixelGun.SharedLogic;

[Nullable(0)]
[NullableContext(1)]
internal sealed class IntegrationCheck : IIntegrationCheck
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<AssemblyFileVersionAttribute, string> <>9__13_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<string, bool> <>9__13_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetVersionSlow>b__13_0(AssemblyFileVersionAttribute it) { }

		[NullableContext(0)]
		internal bool <GetVersionSlow>b__13_1(string it) { }

	}

	[Nullable(2)]
	private static Version s_version; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly IntegrationCheck <Instance>k__BackingField; //Field offset: 0x8
	private ILogger _logger; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <PixelGun.SharedLogic.IIntegrationCheck.Environment>k__BackingField; //Field offset: 0x18

	internal static IntegrationCheck Instance
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private string PixelGun.SharedLogic.IIntegrationCheck.Environment
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private Version PixelGun.SharedLogic.IIntegrationCheck.Version
	{
		 get { } //Length: 155
	}

	private static IntegrationCheck() { }

	private IntegrationCheck() { }

	[CompilerGenerated]
	internal static IntegrationCheck get_Instance() { }

	private static Version GetVersionSlow() { }

	private void PixelGun.SharedLogic.IIntegrationCheck.CheckLogging(string message) { }

	[CompilerGenerated]
	private string PixelGun.SharedLogic.IIntegrationCheck.get_Environment() { }

	private Version PixelGun.SharedLogic.IIntegrationCheck.get_Version() { }

	private void PixelGun.SharedLogic.IIntegrationCheck.SetLogger(ILogger logger) { }

}

namespace Unity.Services.Core.Internal;

internal class CoreDiagnostics
{
	[CompilerGenerated]
	private static CoreDiagnostics <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IDictionary<string, string> <CoreTags>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IDiagnosticsComponentProvider <DiagnosticsComponentProvider>k__BackingField; //Field offset: 0x18

	internal IDiagnosticsComponentProvider DiagnosticsComponentProvider
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public static CoreDiagnostics Instance
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		internal set { } //Length: 81
	}

	public CoreDiagnostics() { }

	[CompilerGenerated]
	public static CoreDiagnostics get_Instance() { }

	internal static void ResetStaticsOnLoad() { }

	[CompilerGenerated]
	internal void set_DiagnosticsComponentProvider(IDiagnosticsComponentProvider value) { }

	[CompilerGenerated]
	internal static void set_Instance(CoreDiagnostics value) { }

}

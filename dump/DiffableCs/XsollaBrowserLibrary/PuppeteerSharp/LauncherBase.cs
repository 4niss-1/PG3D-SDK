namespace PuppeteerSharp;

internal class LauncherBase : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static DataReceivedEventHandler <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__1_0(object _, DataReceivedEventArgs e) { }

	}

	private readonly StateManager _stateManager; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Process <Process>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TaskCompletionSource<bool> <ExitCompletionSource>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TaskCompletionSource<string> <StartCompletionSource>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LaunchOptions <Options>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private TempDirectory <TempUserDataDir>k__BackingField; //Field offset: 0x38

	internal State CurrentState
	{
		 get { } //Length: 27
	}

	public string EndPoint
	{
		 get { } //Length: 126
	}

	internal TaskCompletionSource<bool> ExitCompletionSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal LaunchOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Process Process
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal TaskCompletionSource<string> StartCompletionSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal TempDirectory TempUserDataDir
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LauncherBase(string executable, LaunchOptions options) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public Task EnsureExitAsync(Nullable<TimeSpan> timeout) { }

	protected override void Finalize() { }

	internal State get_CurrentState() { }

	public string get_EndPoint() { }

	[CompilerGenerated]
	internal TaskCompletionSource<bool> get_ExitCompletionSource() { }

	[CompilerGenerated]
	internal LaunchOptions get_Options() { }

	[CompilerGenerated]
	public Process get_Process() { }

	[CompilerGenerated]
	internal TaskCompletionSource<string> get_StartCompletionSource() { }

	[CompilerGenerated]
	internal TempDirectory get_TempUserDataDir() { }

	public Task KillAsync() { }

	[CompilerGenerated]
	internal void set_TempUserDataDir(TempDirectory value) { }

	protected static void SetEnvVariables(IDictionary<string, string> environment, IDictionary<string, string> customEnv, IDictionary realEnv) { }

	public Task StartAsync() { }

}

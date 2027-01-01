namespace PuppeteerSharp;

internal class BrowserFetcher : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		public string folderPath; //Field offset: 0x10
		public TaskCompletionSource<bool> mountAndCopyTcs; //Field offset: 0x18

		public <>c__DisplayClass51_0() { }

		internal void <InstallDMGAsync>b__0(object sender, DataReceivedEventArgs e) { }

	}

	[CompilerGenerated]
	private struct <DownloadAsync>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<RevisionInfo> <>t__builder; //Field offset: 0x8
		public BrowserFetcher <>4__this; //Field offset: 0x20
		public string revision; //Field offset: 0x28
		private string <filePath>5__2; //Field offset: 0x30
		private string <folderPath>5__3; //Field offset: 0x38
		private string <archiveName>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetDefaultFirefoxRevisionAsync>d__50 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<string> <>t__builder; //Field offset: 0x8
		public BrowserFetcher <>4__this; //Field offset: 0x20
		private HttpClient <client>5__2; //Field offset: 0x28
		private ConfiguredTaskAwaiter<string> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetRevisionInfoAsync>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<RevisionInfo> <>t__builder; //Field offset: 0x8
		public BrowserFetcher <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<string> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Dictionary<Product, string> _hosts; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Product", "Platform"})]
	private static readonly Dictionary<ValueTuple<Product, Platform>, string> _downloadUrls; //Field offset: 0x8
	private readonly WebClient _webClient; //Field offset: 0x10
	private readonly CustomFileDownloadAction _customFileDownload; //Field offset: 0x18
	private bool _isDisposed; //Field offset: 0x20
	[CompilerGenerated]
	private DownloadProgressChangedEventHandler DownloadProgressChanged; //Field offset: 0x28
	[CompilerGenerated]
	private string <DefaultFirefoxRevision>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <DownloadsFolder>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <DownloadHost>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Platform <Platform>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Product <Product>k__BackingField; //Field offset: 0x4C

	public event DownloadProgressChangedEventHandler DownloadProgressChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public string DefaultFirefoxRevision
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string DownloadHost
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string DownloadsFolder
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Platform Platform
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Product Product
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	private static BrowserFetcher() { }

	public BrowserFetcher(Product product) { }

	public BrowserFetcher(BrowserFetcherOptions options) { }

	[CompilerGenerated]
	public void add_DownloadProgressChanged(DownloadProgressChangedEventHandler value) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	[AsyncStateMachine(typeof(<DownloadAsync>d__38))]
	public Task<RevisionInfo> DownloadAsync(string revision) { }

	private static void ExtractTar(string zipPath, string folderPath) { }

	[CompilerGenerated]
	public string get_DefaultFirefoxRevision() { }

	[CompilerGenerated]
	public string get_DownloadHost() { }

	[CompilerGenerated]
	public string get_DownloadsFolder() { }

	[CompilerGenerated]
	public Platform get_Platform() { }

	[CompilerGenerated]
	public Product get_Product() { }

	private static string GetArchiveName(Product product, Platform platform, string revision) { }

	internal static Platform GetCurrentPlatform() { }

	[AsyncStateMachine(typeof(<GetDefaultFirefoxRevisionAsync>d__50))]
	private Task<string> GetDefaultFirefoxRevisionAsync() { }

	private static string GetDownloadURL(Product product, Platform platform, string host, string revision) { }

	public string GetExecutablePath(string revision) { }

	internal static string GetExecutablePath() { }

	public static string GetExecutablePath(Product product, Platform platform, string revision, string folderPath) { }

	private string GetFolderPath(string revision) { }

	[AsyncStateMachine(typeof(<GetRevisionInfoAsync>d__35))]
	public Task<RevisionInfo> GetRevisionInfoAsync() { }

	private Task InstallDMGAsync(string dmgPath, string folderPath) { }

	private void NativeExtractToDirectory(string zipPath, string folderPath) { }

	[CompilerGenerated]
	public void remove_DownloadProgressChanged(DownloadProgressChangedEventHandler value) { }

	public RevisionInfo RevisionInfo(string revision) { }

	[CompilerGenerated]
	private void set_DefaultFirefoxRevision(string value) { }

	private void UnmountDmg(string dmgPath) { }

}

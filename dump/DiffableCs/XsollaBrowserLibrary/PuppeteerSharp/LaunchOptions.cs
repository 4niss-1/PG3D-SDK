namespace PuppeteerSharp;

internal class LaunchOptions : IConnectionOptions
{
	private string[] _ignoredDefaultArgs; //Field offset: 0x10
	private bool _devtools; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IgnoreHTTPSErrors>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private bool <Headless>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private string <ExecutablePath>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <SlowMo>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string[] <Args>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <Timeout>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <DumpIO>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private string <UserDataDir>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IDictionary<string, string> <Env>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <LogProcess>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IgnoreDefaultArgs>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private WebSocketFactory <WebSocketFactory>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IConnectionTransport <Transport>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private TransportFactory <TransportFactory>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private ViewPortOptions <DefaultViewport>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <EnqueueTransportMessages>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Product <Product>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private bool <EnqueueAsyncMessages>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Func<TargetInfo, bool> <TargetFilter>k__BackingField; //Field offset: 0x88

	public string[] Args
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ViewPortOptions DefaultViewport
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool Devtools
	{
		 get { } //Length: 5
	}

	public bool DumpIO
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool EnqueueAsyncMessages
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool EnqueueTransportMessages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IDictionary<string, string> Env
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ExecutablePath
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool Headless
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string[] IgnoredDefaultArgs
	{
		 get { } //Length: 5
	}

	public bool IgnoreDefaultArgs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IgnoreHTTPSErrors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool LogProcess
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Product Product
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SlowMo
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Func<TargetInfo, bool> TargetFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Timeout
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[Obsolete("Use TransportFactory instead")]
	public IConnectionTransport Transport
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TransportFactory TransportFactory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string UserDataDir
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WebSocketFactory WebSocketFactory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LaunchOptions() { }

	[CompilerGenerated]
	public string[] get_Args() { }

	[CompilerGenerated]
	public ViewPortOptions get_DefaultViewport() { }

	public bool get_Devtools() { }

	[CompilerGenerated]
	public bool get_DumpIO() { }

	[CompilerGenerated]
	public bool get_EnqueueAsyncMessages() { }

	[CompilerGenerated]
	public bool get_EnqueueTransportMessages() { }

	[CompilerGenerated]
	public IDictionary<string, string> get_Env() { }

	[CompilerGenerated]
	public string get_ExecutablePath() { }

	[CompilerGenerated]
	public bool get_Headless() { }

	public string[] get_IgnoredDefaultArgs() { }

	[CompilerGenerated]
	public bool get_IgnoreDefaultArgs() { }

	[CompilerGenerated]
	public bool get_IgnoreHTTPSErrors() { }

	[CompilerGenerated]
	public Product get_Product() { }

	[CompilerGenerated]
	public int get_SlowMo() { }

	[CompilerGenerated]
	public Func<TargetInfo, bool> get_TargetFilter() { }

	[CompilerGenerated]
	public int get_Timeout() { }

	[CompilerGenerated]
	public IConnectionTransport get_Transport() { }

	[CompilerGenerated]
	public TransportFactory get_TransportFactory() { }

	[CompilerGenerated]
	public string get_UserDataDir() { }

	[CompilerGenerated]
	public WebSocketFactory get_WebSocketFactory() { }

	[CompilerGenerated]
	public void set_Args(string[] value) { }

	[CompilerGenerated]
	public void set_DefaultViewport(ViewPortOptions value) { }

	[CompilerGenerated]
	public void set_ExecutablePath(string value) { }

	[CompilerGenerated]
	public void set_Headless(bool value) { }

	[CompilerGenerated]
	public void set_LogProcess(bool value) { }

}

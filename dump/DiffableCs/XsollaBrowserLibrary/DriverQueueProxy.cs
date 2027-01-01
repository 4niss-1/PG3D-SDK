//Type is in global namespace

internal class DriverQueueProxy : IBrowserDriver, IDisposable
{
	[CompilerGenerated]
	private IBrowserRender <Render>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IBrowserNavigation <Navigate>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IBrowserInput <Input>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IBrowserQuery <Query>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ConcurrentQueue<IBrowserCommand> <Queue>k__BackingField; //Field offset: 0x30
	private IBrowserDriver driver; //Field offset: 0x38

	public IBrowserInput Input
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IBrowserNavigation Navigate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IBrowserQuery Query
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ConcurrentQueue<IBrowserCommand> Queue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IBrowserRender Render
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DriverQueueProxy(IBrowserDriver browserDriver) { }

	public void Dispose() { }

	[CompilerGenerated]
	public IBrowserInput get_Input() { }

	[CompilerGenerated]
	public IBrowserNavigation get_Navigate() { }

	[CompilerGenerated]
	public IBrowserQuery get_Query() { }

	[CompilerGenerated]
	public ConcurrentQueue<IBrowserCommand> get_Queue() { }

	[CompilerGenerated]
	public IBrowserRender get_Render() { }

	[CompilerGenerated]
	private void set_Input(IBrowserInput value) { }

	[CompilerGenerated]
	private void set_Navigate(IBrowserNavigation value) { }

	[CompilerGenerated]
	private void set_Query(IBrowserQuery value) { }

	[CompilerGenerated]
	private void set_Queue(ConcurrentQueue<IBrowserCommand> value) { }

	[CompilerGenerated]
	private void set_Render(IBrowserRender value) { }

}

//Type is in global namespace

internal class CommandFactory : IBrowserDriver, IDisposable
{
	private readonly RenderCommands render; //Field offset: 0x10
	private readonly NavigationCommands navigation; //Field offset: 0x18
	private readonly InputCommands input; //Field offset: 0x20
	private readonly QueryCommands query; //Field offset: 0x28

	private IBrowserInput IBrowserDriver.Input
	{
		 get { } //Length: 5
	}

	private IBrowserNavigation IBrowserDriver.Navigate
	{
		 get { } //Length: 5
	}

	private IBrowserQuery IBrowserDriver.Query
	{
		 get { } //Length: 5
	}

	private IBrowserRender IBrowserDriver.Render
	{
		 get { } //Length: 5
	}

	public CommandFactory() { }

	private IBrowserInput IBrowserDriver.get_Input() { }

	private IBrowserNavigation IBrowserDriver.get_Navigate() { }

	private IBrowserQuery IBrowserDriver.get_Query() { }

	private IBrowserRender IBrowserDriver.get_Render() { }

	private void System.IDisposable.Dispose() { }

}

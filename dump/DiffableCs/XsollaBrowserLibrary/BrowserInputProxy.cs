//Type is in global namespace

internal class BrowserInputProxy : BaseQueueProxy, IBrowserInput
{
	private readonly IBrowserInput driver; //Field offset: 0x18

	public IBrowserKeyboardInput Keyboard
	{
		 get { } //Length: 173
	}

	public IBrowserMouseInput Mouse
	{
		 get { } //Length: 170
	}

	public BrowserInputProxy(IBrowserInput driver, ConcurrentQueue<IBrowserCommand> commands) { }

	public IBrowserKeyboardInput get_Keyboard() { }

	public IBrowserMouseInput get_Mouse() { }

}

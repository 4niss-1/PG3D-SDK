//Type is in global namespace

internal class BrowserKeyboardProxy : BaseQueueProxy, IBrowserKeyboardInput
{
	private readonly IBrowserKeyboardInput driver; //Field offset: 0x18

	public BrowserKeyboardProxy(IBrowserKeyboardInput driver, ConcurrentQueue<IBrowserCommand> commands) { }

	public IBrowserCommand KeyDown(string key, Action<string> callback = null) { }

	public IBrowserCommand KeyUp(string key, Action<string> callback = null) { }

	public IBrowserCommand PressKey(string key, Action<string> callback = null) { }

}

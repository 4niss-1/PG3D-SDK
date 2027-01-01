//Type is in global namespace

internal class BrowserNavigationProxy : BaseQueueProxy, IBrowserNavigation
{
	private readonly IBrowserNavigation driver; //Field offset: 0x18

	public BrowserNavigationProxy(IBrowserNavigation driver, ConcurrentQueue<IBrowserCommand> commands) { }

	public IBrowserCommand Back(Action<string> callback = null) { }

	public IBrowserCommand Forward(Action<string> callback = null) { }

	private IBrowserCommand IBrowserNavigation.GetUrl(Action<string> callback) { }

	private IBrowserCommand IBrowserNavigation.To(string url, Action<string> callback) { }

	public IBrowserCommand SetOnAlertListener(Action<Dialog> callback) { }

	public IBrowserCommand SetOnPopupListener(Action<string> callback) { }

}

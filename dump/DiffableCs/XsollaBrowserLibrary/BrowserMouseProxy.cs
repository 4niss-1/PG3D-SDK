//Type is in global namespace

internal class BrowserMouseProxy : BaseQueueProxy, IBrowserMouseInput
{
	private readonly IBrowserMouseInput driver; //Field offset: 0x18

	public BrowserMouseProxy(IBrowserMouseInput driver, ConcurrentQueue<IBrowserCommand> commands) { }

	private IBrowserCommand IBrowserMouseInput.Click(decimal x, decimal y, Action<decimal, decimal> callback) { }

	private IBrowserCommand IBrowserMouseInput.MoveTo(decimal x, decimal y, Action<decimal, decimal> callback) { }

}

//Type is in global namespace

internal class BrowserRenderProxy : BaseQueueProxy, IBrowserRender
{
	private readonly IBrowserRender driver; //Field offset: 0x18

	public BrowserRenderProxy(IBrowserRender driver, ConcurrentQueue<IBrowserCommand> commands) { }

	private IBrowserCommand IBrowserRender.GetScreenshot(Action<byte[]> callback) { }

	public IBrowserCommand SetViewport(int width, int height, Action<int, int> callback) { }

}

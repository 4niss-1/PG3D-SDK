//Type is in global namespace

internal interface IBrowserRender
{

	public IBrowserCommand GetScreenshot(Action<byte[]> callback = null) { }

	public IBrowserCommand SetViewport(int Width, int Height, Action<int, int> callback = null) { }

}

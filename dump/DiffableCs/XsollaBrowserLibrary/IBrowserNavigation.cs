//Type is in global namespace

internal interface IBrowserNavigation
{

	public IBrowserCommand Back(Action<string> callback = null) { }

	public IBrowserCommand Forward(Action<string> callback = null) { }

	public IBrowserCommand GetUrl(Action<string> callback) { }

	public IBrowserCommand SetOnAlertListener(Action<Dialog> callback) { }

	public IBrowserCommand SetOnPopupListener(Action<string> callback) { }

	public IBrowserCommand To(string url, Action<string> callback = null) { }

}

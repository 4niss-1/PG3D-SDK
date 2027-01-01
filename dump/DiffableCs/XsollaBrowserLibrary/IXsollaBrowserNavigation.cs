//Type is in global namespace

public interface IXsollaBrowserNavigation
{

	public event Action<IXsollaBrowser, string> UrlChangedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_UrlChangedEvent(Action<IXsollaBrowser, string> value) { }

	public void Back(Action<string> callback = null) { }

	public void GetUrl(Action<string> callback) { }

	[CompilerGenerated]
	public void remove_UrlChangedEvent(Action<IXsollaBrowser, string> value) { }

	public void SetOnAlertListener(Action<Dialog> callback) { }

	public void SetOnPopupListener(Action<string> callback) { }

	public void To(string url, Action<string> callback = null) { }

}

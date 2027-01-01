namespace Xsolla.Core.Browser;

internal class XsollaInAppBrowser : MonoBehaviour, IInAppBrowser
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal void <AddCloseHandler>b__0(BrowserCloseInfo _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public Action<string> callback; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal void <AddUrlChangeHandler>b__0(IXsollaBrowser browser, string url) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public Action callback; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal void <AddInitHandler>b__0(IXsollaBrowser browser) { }

	}

	[SerializeField]
	private GameObject BrowserPrefab; //Field offset: 0x20
	[SerializeField]
	private bool IsDontDestroyOnLoad; //Field offset: 0x28
	private GameObject BrowserObject; //Field offset: 0x30
	private SinglePageBrowser2D SinglePageBrowser; //Field offset: 0x38
	private XsollaBrowser XsollaBrowser; //Field offset: 0x40
	[CompilerGenerated]
	private Action OpenEvent; //Field offset: 0x48
	[CompilerGenerated]
	private Action<BrowserCloseInfo> CloseEvent; //Field offset: 0x50
	[CompilerGenerated]
	private Action<string> UrlChangeEvent; //Field offset: 0x58
	[CompilerGenerated]
	private Action<string, Action> AlertDialogEvent; //Field offset: 0x60
	[CompilerGenerated]
	private Action<string, Action, Action> ConfirmDialogEvent; //Field offset: 0x68

	public event Action<string, Action> AlertDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<BrowserCloseInfo> CloseEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<string, Action, Action> ConfirmDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action OpenEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<string> UrlChangeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public bool IsOpened
	{
		 get { } //Length: 77
	}

	public XsollaInAppBrowser() { }

	[CompilerGenerated]
	public void add_AlertDialogEvent(Action<string, Action> value) { }

	[CompilerGenerated]
	public void add_CloseEvent(Action<BrowserCloseInfo> value) { }

	[CompilerGenerated]
	public void add_ConfirmDialogEvent(Action<string, Action, Action> value) { }

	[CompilerGenerated]
	public void add_OpenEvent(Action value) { }

	[CompilerGenerated]
	public void add_UrlChangeEvent(Action<string> value) { }

	public void AddCloseHandler(Action action) { }

	public void AddInitHandler(Action callback) { }

	public void AddUrlChangeHandler(Action<string> callback) { }

	public void Close(float delay = 0, bool isManually = false) { }

	private void CreateBrowser() { }

	public bool get_IsOpened() { }

	private void OnAlertDialogEvent(string message, Action acceptAction) { }

	private void OnBrowserCloseRequest() { }

	private void OnConfirmDialogEvent(string message, Action acceptAction, Action cancelAction) { }

	private void OnUrlChanged(IXsollaBrowser browser, string url) { }

	public void Open(string url) { }

	[CompilerGenerated]
	public void remove_AlertDialogEvent(Action<string, Action> value) { }

	[CompilerGenerated]
	public void remove_CloseEvent(Action<BrowserCloseInfo> value) { }

	[CompilerGenerated]
	public void remove_ConfirmDialogEvent(Action<string, Action, Action> value) { }

	[CompilerGenerated]
	public void remove_OpenEvent(Action value) { }

	[CompilerGenerated]
	public void remove_UrlChangeEvent(Action<string> value) { }

	public void UpdateSize(int width, int height) { }

}

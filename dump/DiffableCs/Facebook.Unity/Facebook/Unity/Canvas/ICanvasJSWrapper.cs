namespace Facebook.Unity.Canvas;

internal interface ICanvasJSWrapper
{

	public void ActivateApp() { }

	public void DisableFullScreen() { }

	public string GetSDKVersion() { }

	public void Init(string connectFacebookUrl, string locale, int debug, string initParams, int status) { }

	public void InitScreenPosition() { }

	public void LogAppEvent(string eventName, Nullable<float> valueToSum, string parameters) { }

	public void Login(IEnumerable<string> scope, string callback_id) { }

	public void Logout() { }

	public void LogPurchase(float purchaseAmount, string currency, string parameters) { }

	public void Ui(string x, string uid, string callbackMethodName) { }

}

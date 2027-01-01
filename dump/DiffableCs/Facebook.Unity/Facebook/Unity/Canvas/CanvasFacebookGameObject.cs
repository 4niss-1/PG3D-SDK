namespace Facebook.Unity.Canvas;

internal class CanvasFacebookGameObject : FacebookGameObject, ICanvasFacebookCallbackHandler, IFacebookCallbackHandler
{

	protected ICanvasFacebookImplementation CanvasFacebookImpl
	{
		 get { } //Length: 97
	}

	public CanvasFacebookGameObject() { }

	protected ICanvasFacebookImplementation get_CanvasFacebookImpl() { }

	protected override void OnAwake() { }

	public void OnFacebookAuthResponseChange(string message) { }

	public void OnHideUnity(bool hide) { }

	public void OnPayComplete(string result) { }

	public void OnUrlResponse(string message) { }

}

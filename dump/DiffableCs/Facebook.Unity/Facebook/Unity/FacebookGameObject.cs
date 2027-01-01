namespace Facebook.Unity;

internal abstract class FacebookGameObject : MonoBehaviour, IFacebookCallbackHandler
{
	[CompilerGenerated]
	private IFacebookImplementation <Facebook>k__BackingField; //Field offset: 0x20

	public IFacebookImplementation Facebook
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected FacebookGameObject() { }

	public void Awake() { }

	[CompilerGenerated]
	public IFacebookImplementation get_Facebook() { }

	public void OnAppRequestsComplete(string message) { }

	protected virtual void OnAwake() { }

	public void OnGetAppLinkComplete(string message) { }

	public void OnInitComplete(string message) { }

	public void OnLoginComplete(string message) { }

	public void OnLogoutComplete(string message) { }

	public void OnShareLinkComplete(string message) { }

	[CompilerGenerated]
	public void set_Facebook(IFacebookImplementation value) { }

}

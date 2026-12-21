//Type is in global namespace

internal sealed class RedLightNotificationsSystem : PGBehaviour
{
	[SerializeField]
	private GameObject messagePreStart; //Field offset: 0x50
	[SerializeField]
	private GameObject stopRunContainer; //Field offset: 0x58
	[SerializeField]
	private GameObject messageStop; //Field offset: 0x60
	[SerializeField]
	private GameObject messageRun; //Field offset: 0x68
	[SerializeField]
	private GameObject messageNowYouDied; //Field offset: 0x70
	[SerializeField]
	private GameObject labelYouMoved; //Field offset: 0x78
	[SerializeField]
	private GameObject labelTimeOut; //Field offset: 0x80
	[SerializeField]
	private GameObject labelYouDied; //Field offset: 0x88
	[SerializeField]
	private GameObject labelYouDiedCentered; //Field offset: 0x90
	[SerializeField]
	private GameObject messageYouScored; //Field offset: 0x98
	[SerializeField]
	private UILabel[] placeLabels; //Field offset: 0xA0
	private double 丟七丈丅丕丘丈世丘; //Field offset: 0xA8

	public RedLightNotificationsSystem() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void HideMessagePreStart() { }

	public void HideMessageRun() { }

	public void HideMessageStop() { }

	private void OnEnable() { }

	public void SetStatusMessageContainer(bool 丒丝丌丈丞丗专上专) { }

	public void ShowMessageNowYouDied(丁丏丈万丅与丝万丞 万丟丏与丅世丛丑丛) { }

	public void ShowMessagePreStart() { }

	public void ShowMessageRun() { }

	public void ShowMessageStop() { }

	public void ShowMessageYouScored(int 丅丛丛丈丝丗丛丏专) { }

	private void Update() { }

}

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
	private double 业丞丁丘丑丌丒丑丗; //Field offset: 0xA8

	public RedLightNotificationsSystem() { }

	private void Awake() { }

	public void HideAllMessages() { }

	public void HideMessagePreStart() { }

	public void HideMessageRun() { }

	public void HideMessageStop() { }

	private void OnEnable() { }

	public void SetStatusMessageContainer(bool 丑三丐业丁上丞丌丛) { }

	public void ShowMessageNowYouDied(丝专丙专丑丂丝丒东 丈丁丞丘与三丛丐丛) { }

	public void ShowMessagePreStart() { }

	public void ShowMessageRun() { }

	public void ShowMessageStop() { }

	public void ShowMessageYouScored(int 丕丂丙丝下东上与丒) { }

	private void Update() { }

}

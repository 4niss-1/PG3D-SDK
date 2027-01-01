//Type is in global namespace

internal sealed class ClanWarV2StartView : PGBehaviour
{
	public enum 丒丙上丌且丄丁一丆
	{
		None = 0,
		RegistrationsClosed = 1,
		WaitingWar = 2,
		WarIsStarted = 3,
	}

	[CompilerGenerated]
	private Action 丂丆丁上一丝下丄丌; //Field offset: 0x50
	[SerializeField]
	private List<GameObject> notificationButtons; //Field offset: 0x58
	[SerializeField]
	private List<TimerUI> timerUntilRegistrationsStart; //Field offset: 0x60
	[SerializeField]
	private List<TimerUI> timerUntilWarStart; //Field offset: 0x68
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0x70
	[SerializeField]
	private GameObject state_RegistrationsClosed; //Field offset: 0x78
	[SerializeField]
	private GameObject state_WaitingWar; //Field offset: 0x80
	[SerializeField]
	private GameObject state_WarIsStarted; //Field offset: 0x88
	private 丒丙上丌且丄丁一丆 丁丟丝世丁丈丟丛丗; //Field offset: 0x90

	internal event Action 丂丆丁上一丝下丄丌
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public ClanWarV2StartView() { }

	public void U_GetNotifiedButton() { }

	public void U_GoToWar() { }

	public void U_Hide() { }

	internal void 丆一专丝丒丗丄世一() { }

	[CompilerGenerated]
	internal void 与世万丁丞世一丐三(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 专万丒东业丐丙丘一(Action 丁丗世下七丒丑丏丒) { }

	internal void 丛丅丅下丆丐丆业丆(丒丙上丌且丄丁一丆 下上丞丐专三丁三丕) { }

}

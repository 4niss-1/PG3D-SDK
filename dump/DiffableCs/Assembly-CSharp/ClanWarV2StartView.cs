//Type is in global namespace

internal sealed class ClanWarV2StartView : PGBehaviour
{
	internal enum 丝世丁丌丘下丙丁丈 : int
	{
		None = 0,
		RegistrationsClosed = 1,
		WaitingWar = 2,
		WarIsStarted = 3,
	}

	[CompilerGenerated]
	private Action 下七丕业东丁丆丕专; //Field offset: 0x50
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
	private 丝世丁丌丘下丙丁丈 丞下东丅丈丅丈不丘; //Field offset: 0x90

	internal event Action 下七丕业东丁丆丕专
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public ClanWarV2StartView() { }

	public void U_GetNotifiedButton() { }

	public void U_GoToWar() { }

	public void U_Hide() { }

	internal void 下丘丕万丕丒丁丏三(丝世丁丌丘下丙丁丈 且专丆丑与丂丟不与) { }

	[CompilerGenerated]
	internal void 不业三丐丙一丏三万(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	internal void 丘业丒专万丛丟丆丒(Action 丒丂丐丘丂三丅丐丕) { }

}

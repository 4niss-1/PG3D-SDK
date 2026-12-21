namespace PGCompany;

internal sealed class ConfrontationEventV2NotificationBanner : BannerWindowWithBack
{
	[Header("Presentation")]
	[SerializeField]
	private GameObject _state_Presentation; //Field offset: 0x1A8
	[SerializeField]
	private TimerUI presentationTimer; //Field offset: 0x1B0
	[Header("Start")]
	[SerializeField]
	private GameObject _state_Start; //Field offset: 0x1B8
	[SerializeField]
	private TimerUI startTimer; //Field offset: 0x1C0
	[Header("About To End")]
	[SerializeField]
	private GameObject _state_AboutEnd; //Field offset: 0x1C8
	[SerializeField]
	private TimerUI aboutToEndTimer; //Field offset: 0x1D0
	[Header("End")]
	[SerializeField]
	private GameObject _state_End; //Field offset: 0x1D8
	[SerializeField]
	private ConfrontationEventV2WinnerTeamView _state_End_WinnerTeamView; //Field offset: 0x1E0
	[Header("End Progress")]
	[SerializeField]
	private GameObject _state_EndProgress; //Field offset: 0x1E8
	[SerializeField]
	private ConfrontationEventV2WinnerTeamView _state_EndProgress_WinnerTeamView; //Field offset: 0x1F0
	[Header("Collect Rewards")]
	[SerializeField]
	private GameObject _state_CollectRewards; //Field offset: 0x1F8
	protected IDisposable 丁丙专丙三丛丞丟丕; //Field offset: 0x200

	public ConfrontationEventV2NotificationBanner() { }

	public virtual void Back() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_GoToEvent() { }

	private void 七七不丈三丆专丗下(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	private void 七丕不七丝丘丒万丝(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	private void 丈丗丕与业七世丙丕(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	[CompilerGenerated]
	private void 丈丟丁丛不丝专丂丞() { }

	private bool 下丘丕万丕丒丁丏三(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	private void 下丝丗七丕且一七丄(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	private void 丌丈丈丕丟丛业专丞(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	private void 丗世丂丁三丄丒丆且(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	private void 丘不丕一三与丙丅丝(下七丙丝不一与丁上 丐丏丈上丑丌丟丐专) { }

	[CompilerGenerated]
	private void 丝丟丛专东丟七丁东() { }

	[CompilerGenerated]
	private void 丞丐丄丙业丄丝丝三() { }

}

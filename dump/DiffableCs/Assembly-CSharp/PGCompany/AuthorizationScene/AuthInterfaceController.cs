namespace PGCompany.AuthorizationScene;

internal class AuthInterfaceController : MonoBehaviour
{
	public enum 丂丝且与东业丐且丟 : int
	{
		None = 0,
		NoNetworkConnection = 1,
		NoSocketConnection = 2,
	}

	[CompilerGenerated]
	private AuthSceneState <丐与丏三丟一东丌丅>k__BackingField; //Field offset: 0x20
	[SerializeField]
	internal Transform UpdateBannerPoint; //Field offset: 0x28
	[SerializeField]
	private AccountBlockedWindow _bannedGO; //Field offset: 0x30
	[SerializeField]
	private AccountDeletedWindow _deletedGO; //Field offset: 0x38
	[Header("Окно при подключении такого же ID")]
	[SerializeField]
	private GameObject _reconnectWindow; //Field offset: 0x40
	[Header("Окно при отсутствии интернета")]
	[SerializeField]
	private GameObject _reconnectOrOfflineWindow; //Field offset: 0x48
	[Header("Окно при плоблемами с нашим сервером")]
	[SerializeField]
	private GameObject _reconnectOrOfflineWindowSocket; //Field offset: 0x50
	[Header("Окно ожидания в очереди")]
	[SerializeField]
	private GameObject _queueWindow; //Field offset: 0x58
	[SerializeField]
	private UILabel _queueWindowPlaceLabel; //Field offset: 0x60
	[SerializeField]
	private TimerUI _queueWindowRetryTimer; //Field offset: 0x68
	[Header("Кнопки офлайна. См. подсказку")]
	[SerializeField]
	[Tooltip("Эти кнопки становятся неактивными через код.")]
	private List<GameObject> _offlineButtonsForRealtimeDisabling; //Field offset: 0x70
	[SerializeField]
	private string _inactiveButtonSpriteName; //Field offset: 0x78
	private List<String> 丙且丌上丘下丂世七; //Field offset: 0x80
	[CompilerGenerated]
	private Action 丐丙丗下丗丅丄丌丈; //Field offset: 0x88
	[CompilerGenerated]
	private Action 丌丄丗丝丟上丞丛丐; //Field offset: 0x90
	[CompilerGenerated]
	private Action 丌上七三专丈丑七与; //Field offset: 0x98
	[CompilerGenerated]
	private Action 丄丞东丕万丘丁丟丕; //Field offset: 0xA0
	[CompilerGenerated]
	private Action 丝专丗下丙丄丑专丁; //Field offset: 0xA8

	internal event Action 丄丞东丕万丘丁丟丕
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丌丄丗丝丟上丞丛丐
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丌上七三专丈丑七与
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丐丙丗下丗丅丄丌丈
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丝专丗下丙丄丑专丁
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal AuthSceneState 丝世丁丌丘下丙丁丈
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AuthInterfaceController() { }

	public void OnGoOfflineClick() { }

	public void OnReconnectClick() { }

	public void U_ExitApp() { }

	[CompilerGenerated]
	internal void 丂丅丆丒丑东丂上与(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丄且丅专上丑丘丈丞() { }

	[CompilerGenerated]
	internal AuthSceneState 丄且丏世丞丛丗一丒() { }

	private void 丅丆万且三丘丝丞下() { }

	internal void 丅万下丐上世东下丂(AuthSceneState 且专丆丑与丂丟不与) { }

	private void 丅丑下专丂丟丁七三() { }

	[CompilerGenerated]
	internal void 丅且上丛下丙与丆丂(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 万丆丅丕丑丒丁丙丛(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 万丕业丁丝东丟东东(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 上丁丏且丁东专丌东(bool 与东丒下丈且丐丕上) { }

	private void 上丒丂丅丄丅且丟与() { }

	[CompilerGenerated]
	internal void 下且丟一专七丗丅业(Action 丒丂丐丘丂三丅丐丕) { }

	private void 不丑丅丌三丌丂下丅() { }

	internal void 丏丗一业丟业丝丂世(丂丝且与东业丐且丟 世三专丘万下丕丝世) { }

	[CompilerGenerated]
	internal void 丏业东下丟且丙丛丝(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丑丑丄丁丝世世下丕() { }

	private void 丑丑丏丝丞丒三丁一() { }

	[CompilerGenerated]
	internal void 丕丑丁东与丕丑丗丏(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丕世专丑丅丙上三丌(Action 丒丂丐丘丂三丅丐丕) { }

	private void 世丟丘与丈不丛丕丕(bool 丑丑丗业业丗丏丞丑) { }

	internal void 丙丟东丕丏上丟与东(int 不丙丘丞三丑丑万丐) { }

	[CompilerGenerated]
	internal void 业丅且丟丌丗丑丅丈(Action 丒丂丐丘丂三丅丐丕) { }

	private void 业丈丂下世且业东丕() { }

	[CompilerGenerated]
	private void 业东丗下不专上丟丕(AuthSceneState 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丝丕丈世一丆丟丞丞(Action 丒丂丐丘丂三丅丐丕) { }

}

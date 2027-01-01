namespace PGCompany.AuthorizationScene;

internal class AuthInterfaceController : MonoBehaviour
{
	internal enum 丝丕丐丗丞丆丕业丗
	{
		None = 0,
		NoNetworkConnection = 1,
		NoSocketConnection = 2,
	}

	[CompilerGenerated]
	private AuthSceneState <一丐丛一丏丘三丞七>k__BackingField; //Field offset: 0x20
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
	private List<string> 丑丝丟下且专与丑上; //Field offset: 0x80
	[CompilerGenerated]
	private Action 一丘丄丄丘不丟丗丕; //Field offset: 0x88
	[CompilerGenerated]
	private Action 丒丈丙丌丏七丆丟丛; //Field offset: 0x90
	[CompilerGenerated]
	private Action 丑丘七丅丄丝丞丒丂; //Field offset: 0x98
	[CompilerGenerated]
	private Action 不丗不不东业且丂丒; //Field offset: 0xA0
	[CompilerGenerated]
	private Action 丂丞丁丅丏专与丆不; //Field offset: 0xA8

	internal event Action 一丘丄丄丘不丟丗丕
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action 丂丞丁丅丏专与丆不
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action 不丗不不东业且丂丒
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action 丑丘七丅丄丝丞丒丂
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action 丒丈丙丌丏七丆丟丛
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal AuthSceneState 丒丙上丌且丄丁一丆
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AuthInterfaceController() { }

	public void OnGoOfflineClick() { }

	public void OnReconnectClick() { }

	public void U_ExitApp() { }

	[CompilerGenerated]
	internal AuthSceneState 丂业丅七丗丏丐与丕() { }

	[CompilerGenerated]
	internal void 七一丅上东丁丂丌上(Action 丁丗世下七丒丑丏丒) { }

	internal void 七下三万丗丂三一丗(AuthSceneState 下上丞丐专三丁三丕) { }

	[CompilerGenerated]
	internal void 丅七丂业丘丟下丐万(Action 丁丗世下七丒丑丏丒) { }

	internal void 丅万与一丈东丞七丌(int 与丗丌丙世与丞一专) { }

	private void 丅东丁东丒丙万不与() { }

	private void 三丞且丗东与丛业丌() { }

	[CompilerGenerated]
	internal void 上丂一丗丞丗丈丆下(Action 丁丗世下七丒丑丏丒) { }

	private void 下丘专丑与万东丝万() { }

	[CompilerGenerated]
	internal void 下丛专丗丄丏丕丈丐(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 不万不丝丄丈丆丄丈(Action 丁丗世下七丒丑丏丒) { }

	private void 丏不丒丁丛业丗万下() { }

	[CompilerGenerated]
	internal void 丐丝上不丄丅丗业丆(Action 丁丗世下七丒丑丏丒) { }

	private void 丑丕业丅丈丆丑丟丄(bool 业与丝丙丁东丝世万) { }

	internal void 丒丙丟上七丆丈下丂(丝丕丐丗丞丆丕业丗 丞丅丞丞且丛东七丝) { }

	internal void 丗不七丄丌一且下丄() { }

	private void 且丆三丂丈丅三不丏() { }

	[CompilerGenerated]
	private void 丕丗业丕与万丗世丅(bool 三丞下丏业东丈一不) { }

	[CompilerGenerated]
	private void 世丆丂丝丅丌丏丘且(AuthSceneState 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丘丁与万丈丝丏业不(Action 丁丗世下七丒丑丏丒) { }

	private void 丘东丟专丏丕丝丗七() { }

	[CompilerGenerated]
	internal void 业业丑不业上丒丝丏(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丛丌丗丈丈且丆丅丆(Action 丁丗世下七丒丑丏丒) { }

	private void 丟丙丌丛丝丛且丘下() { }

	[CompilerGenerated]
	internal void 丟丞丘世七丄丏丆丞(Action 丁丗世下七丒丑丏丒) { }

}

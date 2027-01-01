//Type is in global namespace

public class PrivateGamesPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 上丝丘丆丟一专丗丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateGamesPanel <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 上丝丘丆丟一专丗丟(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static PrivateGamesPanel 丙丞三东丐丈下丛丝; //Field offset: 0x0
	[Header("Custom panel")]
	public GameObject customPanel; //Field offset: 0x20
	public SetHeadLabelText headCustomPanel; //Field offset: 0x28
	public UIScrollView scrollGames; //Field offset: 0x30
	public UIGrid gridGames; //Field offset: 0x38
	public UISprite fonGames; //Field offset: 0x40
	public Transform gridGamesTransform; //Field offset: 0x48
	public DisableObjectFromTimer gameIsfullLabel; //Field offset: 0x50
	public DisableObjectFromTimer incorrectPasswordLabel; //Field offset: 0x58
	public GameObject gameInfoItemPrefab; //Field offset: 0x60
	public GameObject showSearchPanelBtn; //Field offset: 0x68
	public GameObject chooseMapLabelSmall; //Field offset: 0x70
	public GameObject connectToWiFIInCustomLabel; //Field offset: 0x78
	public GameObject createRoomBtn; //Field offset: 0x80
	public UIButton createRoomUIBtn; //Field offset: 0x88
	public GameObject customizeBtn; //Field offset: 0x90
	public UIButton customizeUIBtn; //Field offset: 0x98
	public GameObject createCustomRoomBtn; //Field offset: 0xA0
	public UIButton createCustomRoomUIBtn; //Field offset: 0xA8
	public GameObject sharedBackButton; //Field offset: 0xB0
	[Header("Create panel")]
	public GameObject createPanel; //Field offset: 0xB8
	public UIInput nameServerInput; //Field offset: 0xC0
	public UIInput setPasswordInput; //Field offset: 0xC8
	public DisableObjectFromTimer nameAlreadyUsedLabel; //Field offset: 0xD0
	public GameObject goToCreateRoomBtn; //Field offset: 0xD8
	public GameObject connectToWiFIInCreateLabel; //Field offset: 0xE0
	public GameObject tryCreateRoomAgain; //Field offset: 0xE8
	[Header("Search panel")]
	public GameObject searchPanel; //Field offset: 0xF0
	public UIInput searchInput; //Field offset: 0xF8
	public GameObject searchBtn; //Field offset: 0x100
	[Header("Enter password")]
	public GameObject enterPasswordPanel; //Field offset: 0x108
	public UIInput enterPasswordInput; //Field offset: 0x110
	public GameObject joinRoomFromEnterPasswordBtn; //Field offset: 0x118
	[Header("Enter password custom room")]
	public GameObject enterPasswordCustomPanel; //Field offset: 0x120
	public UIInput enterPasswordCustomInput; //Field offset: 0x128
	public GameObject joinCustomRoomFromEnterPasswordBtn; //Field offset: 0x130
	[Header("Customize panel")]
	public GameObject customizePanel; //Field offset: 0x138
	private bool 丆丕丛丐丏丝丄丏万; //Field offset: 0x140
	private Vector3 不丏丛与丁东丆不丝; //Field offset: 0x144
	private string 丁业三丗与丏与业丘; //Field offset: 0x150
	private string 与丆业丞丁东丛东不; //Field offset: 0x158
	private 丞东丒丁丛丛丕七丌 丞丛丐业丅上七万下; //Field offset: 0x160
	private readonly List<丞东丒丁丛丛丕七丌> 丗丞丌丞与不丅丄丁; //Field offset: 0x168
	public List<GameObject> gamesInfo; //Field offset: 0x170
	private string 丝业一丌专丏丟丛一; //Field offset: 0x178
	private MapPreviewController 丆且丂与丞与丗丛专; //Field offset: 0x180
	private IDisposable 下丟七丑丄丁丑丟丁; //Field offset: 0x188
	[SerializeField]
	private GameObject btnJoin; //Field offset: 0x190
	[SerializeField]
	private GameObject btnDownload; //Field offset: 0x198
	private int 且不丐东丙丗上丗东; //Field offset: 0x1A0
	private int 丆不丗上上丁丂七万; //Field offset: 0x1A4
	private float 世与丟丆丌专丙丁三; //Field offset: 0x1A8
	private float 七丏丄业丐不一丅下; //Field offset: 0x1AC
	private float 业一丅业丕丅丞三丅; //Field offset: 0x1B0
	private bool 丒东上丁丂三丌丑丈; //Field offset: 0x1B4
	private float 丅丝丌丞上丑与业下; //Field offset: 0x1B8
	private Vector3 世丘丆上万丄丌不七; //Field offset: 0x1BC

	private ConnectSceneSelectMap 且丈三世丆丑丕专一
	{
		 get { } //Length: 7
	}

	internal static PrivateGamesPanel 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 1168
	}

	public PrivateGamesPanel() { }

	public void BackButton() { }

	public void CopyRoomNameAndPassword() { }

	private void EnterPassInput() { }

	public void HandleCreateRoomBtnClicked(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void HandleDownloadBtn() { }

	public void HandleJoinRoomFromEnterPasswordBtnClicked(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void HandleSearchBtnClicked(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void JoinToRoomPhoton(丞东丒丁丛丛丕七丌 丗丒丞不丛丆世丗丛) { }

	public void JoinToRoomPhotonAfterCheck() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnReceivedRoomListUpdate() { }

	public void SetRandomRoomName() { }

	private void Update() { }

	internal void UpdateFilteredRoomListInvoke() { }

	private void 丂丑上业世丛丐七丆(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 七丒且业七丁且丑丗() { }

	private void 丄一丂一上一东丂丌() { }

	private void 丅万且三七丑丌三丕(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	private void 丆与与丘七丙丐丄丕() { }

	internal void 丈丁且丘丒丈丄世丏(MapPreviewController 丟丅丞丅业万丞万一) { }

	private void 上丐丝万世丛丑丈丒() { }

	private bool 上丕世丄丕丂丗业丄() { }

	private ConnectSceneSelectMap 下丏三丟丛丟世丄丞() { }

	internal void 丌且丝丐上丝下东上() { }

	private void 丌丝丂丁丝万丑世三() { }

	internal static PrivateGamesPanel 与丟丏丏丌丛丟专丝() { }

	private void 丐业业专丁东丅丁丆(GameInfo 丞三丁且丘丐丗丞下, int 丒丐丑万丝丗七丕丑) { }

	internal void 丒丈业不专且丈专丙(bool 丁丗世下七丒丑丏丒) { }

	internal void 丒丙万不上世上丌专() { }

	private void 专丄丞不一丆丑三与(三丌业丏专七丘三丕 世一业七丒丏丈丘东, int 世丘丂且丄丗一七世, SceneInfo 丑一业丅丝丏七丄丈, bool 世丘丐东丕丄且丅丞, 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞 = null) { }

	internal void 专丗丄东丌万丅丛世() { }

	[IteratorStateMachine(typeof(上丝丘丆丟一专丗丟))]
	private IEnumerator 丗丘丆与丏丒七丝丒() { }

	private bool 且丙丐万丝专三丈丄(int 丝下丌丏七丞三不丝, bool 丗不丌专上丒下丘丒 = false, bool 七下万专丈丅丗丛下 = false) { }

	private void 且丝一丛三丑万东丁() { }

	internal static bool 丕且一丟丆且一丕与(丞东丒丁丛丛丕七丌 一业一丆丗丂丗世东) { }

	private void 丙丐丝丈丑丗丄东丙(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丛丅丅下丆丐丆业丆() { }

	private void 东丟丛丑下业与丁业(string 七丈丟丁三丂业东东) { }

	private void 丞丕丑丕下业丈万七() { }

	private void 丞丝三专专丐丁丗丁() { }

	private void 丟丅丄丈丕丟丂丞丗(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

}

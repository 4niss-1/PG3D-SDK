//Type is in global namespace

public class PrivateGamesPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 万七上不三丅丕丏不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PrivateGamesPanel <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 万七上不三丅丕丏不(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static PrivateGamesPanel 丏世丑丌且丂业丒世; //Field offset: 0x0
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
	private bool 丛世丐丂丕丘丅一丌; //Field offset: 0x140
	private Vector3 丘丅丕不丁丆丘丐丝; //Field offset: 0x144
	private string 丟丂丌东且业业丒业; //Field offset: 0x150
	private string 丏丆三丕一丅丞三一; //Field offset: 0x158
	private 丗丕与专上丝东丈且 丒专丟丁丗专专一丈; //Field offset: 0x160
	private readonly List<丗丕与专上丝东丈且> 丆丑丌万丐丛丏七丆; //Field offset: 0x168
	public List<GameObject> gamesInfo; //Field offset: 0x170
	private string 丝丐丅业万丗丝丒万; //Field offset: 0x178
	private MapPreviewController 丐不下与东三世丝且; //Field offset: 0x180
	private IDisposable 丙丟丄丗丕丌丟业丈; //Field offset: 0x188
	[SerializeField]
	private GameObject btnJoin; //Field offset: 0x190
	[SerializeField]
	private GameObject btnDownload; //Field offset: 0x198
	private int 丕世丗东丟三丄下与; //Field offset: 0x1A0
	private int 丆丈业丛下丏丅丝丅; //Field offset: 0x1A4
	private float 东与丅万丂且丛丂丗; //Field offset: 0x1A8
	private float 与丁下丝三丐东丄丂; //Field offset: 0x1AC
	private float 一世三丝丐东三下丝; //Field offset: 0x1B0
	private bool 上业丕丗丑丆与丘与; //Field offset: 0x1B4
	private float 丘一丒丁丙与丒东丌; //Field offset: 0x1B8
	private Vector3 丄丂丈万丄丟丙丌下; //Field offset: 0x1BC

	private ConnectSceneSelectMap 丈丁丈丒上上丗与七
	{
		private get { } //Length: 7
	}

	internal static PrivateGamesPanel 下专专丆丞下东丂万
	{
		internal get { } //Length: 1168
	}

	public PrivateGamesPanel() { }

	public void BackButton() { }

	public void CopyRoomNameAndPassword() { }

	private void EnterPassInput() { }

	public void HandleCreateRoomBtnClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleDownloadBtn() { }

	public void HandleJoinRoomFromEnterPasswordBtnClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleSearchBtnClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void JoinToRoomPhoton(丗丕与专上丝东丈且 丕与丒丌与一下丂丄) { }

	public void JoinToRoomPhotonAfterCheck() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnReceivedRoomListUpdate() { }

	public void SetRandomRoomName() { }

	private void Update() { }

	internal void UpdateFilteredRoomListInvoke() { }

	[IteratorStateMachine(typeof(万七上不三丅丕丏不))]
	private IEnumerator 一丒丟丞丐七与丌丆() { }

	private void 丂丏丆丂丈丐丅与万(丅丐不丈丐下丒丝丈 丌三丐丂下万丕丂东, int 世上丑丅丛七丏七丂, SceneInfo 丕丁丕丏丒丏下业丒, bool 丒丐一一丘万丞上七, 一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞 = null) { }

	internal void 七丄丂丅下丟专上与() { }

	private void 丆丏世七下丐不不万() { }

	private bool 万万万世世上丂丄丙(int 三丑且且丈丄丝业丒, bool 丐与丘三丙丝一丝丗 = false, bool 丏丝丂丈丄专丐东丑 = false) { }

	private void 下丘丕万丕丒丁丏三() { }

	private void 丌专且丐丅东丙下丙(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private ConnectSceneSelectMap 与一丞丆七丝丁丏丙() { }

	internal void 丐丝丅专万丑丑丌丆() { }

	internal void 丑业丝丐丝丂与不丙(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丑东丆丙与不东丑丟(GameInfo 丙下丌专丝丁丞七丗, int 丄三东丂丘丅丅丄一) { }

	private void 丒上上上万下丁丛丘() { }

	internal static PrivateGamesPanel 专丅丈丅丗七一丕丛() { }

	internal void 丗万丄丛专丗丒丏且(MapPreviewController 业上业一丝不丞万且) { }

	private void 丕丗业丁丌与上下万() { }

	private void 世丈一三丒丏丛一世(string 不丟丈丞丂业丘不丈) { }

	private void 世下三丆丟下丌丝丆() { }

	internal static bool 世业专丕丙丈丐丛丕(丗丕与专上丝东丈且 丟下世下丐丐丝丙专) { }

	private void 丘丙业业丆丄丕丁丐() { }

	private bool 丘东丞丞专丄业丘丏() { }

	private void 丙东世七丑丛且丄丗(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 业与丙万丝上东世丌() { }

	[CompilerGenerated]
	private void 业丞与丞丐丕丕丕丑() { }

	private void 丛丁丂丈丗万丆不丛(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal void 丛不丕丑丝丅一七下() { }

	private void 丛专三世丘专丈丕丈(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 东丒丅丗且丈丘丌业() { }

}

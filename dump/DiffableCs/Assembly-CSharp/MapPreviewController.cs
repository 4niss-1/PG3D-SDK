//Type is in global namespace

public sealed class MapPreviewController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HashSet`1<丅丐不丈丐下丒丝丈>> <>9__85_0; //Field offset: 0x8
		public static Func<UILabel, GameObject> <>9__90_0; //Field offset: 0x10
		public static Func<HintObject, HintItem> <>9__95_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal HashSet<丅丐不丈丐下丒丝丈> 丈丞下七丅丛东东三() { }

		internal GameObject 不世业丅丗丘丝丗丗(UILabel x) { }

		internal HintItem 丛丈丌丅三专一世丝(HintObject x) { }

	}

	[CompilerGenerated]
	private sealed class 专世与且丒丕专丌东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float tm; //Field offset: 0x20
		private float <startTime>5__2; //Field offset: 0x24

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
		public 专世与且丒丕专丌东(int <>1__state) { }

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

	private readonly String[] 七丑七丆丟丛丒丞丄; //Field offset: 0x20
	public SceneInfo curSceneInfo; //Field offset: 0x28
	public UILabel NameMapLbl; //Field offset: 0x30
	public UILabel GameModeLabel; //Field offset: 0x38
	public UILabel DescriptionLabel; //Field offset: 0x40
	public UILabel SizeMapLabel; //Field offset: 0x48
	public UILabel popularityLabel; //Field offset: 0x50
	public UISprite popularitySprite; //Field offset: 0x58
	public GameObject premium; //Field offset: 0x60
	public GameObject milee; //Field offset: 0x68
	public GameObject dater; //Field offset: 0x70
	public GameObject arcade; //Field offset: 0x78
	public GameObject single; //Field offset: 0x80
	public GameObject team; //Field offset: 0x88
	public GameObject newMap; //Field offset: 0x90
	public int mapID; //Field offset: 0x98
	public string sceneMapName; //Field offset: 0xA0
	public UITexture mapPreviewTexture; //Field offset: 0xA8
	public GameObject bottomPanel; //Field offset: 0xB0
	[Header("Brawl event container")]
	public GameObject eventContainerDefault; //Field offset: 0xB8
	public GameObject eventContainerRating; //Field offset: 0xC0
	public UILabel eventTime; //Field offset: 0xC8
	public UITable eventTimeTable; //Field offset: 0xD0
	public UILabel eventTimeForRating; //Field offset: 0xD8
	public GameObject eventDarkMask; //Field offset: 0xE0
	[Header("Tourment event container")]
	[SerializeField]
	internal GameObject eventContainerTournament; //Field offset: 0xE8
	[SerializeField]
	internal UILabel tournamentEventTime; //Field offset: 0xF0
	[SerializeField]
	internal GameObject eventTournamentDarkMask; //Field offset: 0xF8
	public GameObject topTimerContainer; //Field offset: 0x100
	public UILabel topTimer; //Field offset: 0x108
	public GameObject minigamesContainer; //Field offset: 0x110
	public UITexture[] minigamesRatingStars; //Field offset: 0x118
	public GameObject flagCaptureIcon; //Field offset: 0x120
	public GameObject capturePointsIcon; //Field offset: 0x128
	public GameObject teamDuelIcon; //Field offset: 0x130
	public GameObject duelIcon; //Field offset: 0x138
	public GameObject deathmatchIcon; //Field offset: 0x140
	public GameObject teamFightIcon; //Field offset: 0x148
	public GameObject siegeIcon; //Field offset: 0x150
	public Transform captureIconEventPosition; //Field offset: 0x158
	public Transform captureIconNormalPosition; //Field offset: 0x160
	public GameObject clanWarIconObject; //Field offset: 0x168
	public Transform hintPointLeft; //Field offset: 0x170
	public Transform hintPointCenter; //Field offset: 0x178
	public Transform hintPointRight; //Field offset: 0x180
	internal int 丄不丄丝丘丆丙丂丆; //Field offset: 0x188
	private MyCenterOnChild 丆不上七丏丑丏世专; //Field offset: 0x190
	public bool squadMode; //Field offset: 0x198
	internal 一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞; //Field offset: 0x1A0
	public LockerSquadButton Locker; //Field offset: 0x1A8
	internal bool 丂丌丂丛丏丐丕丌丙; //Field offset: 0x1B0
	private bool 丑丞丆东丄丏丅丂与; //Field offset: 0x1B1
	internal 丅丐不丈丐下丒丝丈 丕世下三丑丌丝业丒; //Field offset: 0x1B4
	internal 丅丐不丈丐下丒丝丈 丌三丐丂下万丕丂东; //Field offset: 0x1B8
	[SerializeField]
	private GameObject sizeMapContainer; //Field offset: 0x1C0
	[SerializeField]
	[丟世世三下一七丆丄]
	private int _ratingVal; //Field offset: 0x1C8
	internal 万丏不世丌三三丐且 与且丕丐丈丏世丄丂; //Field offset: 0x1D0
	public SetHeadLabelText timeLeftLabel; //Field offset: 0x1D8
	[SerializeField]
	internal GameObject rotationGameModeContainer; //Field offset: 0x1E0
	[SerializeField]
	internal GameObject rotationGameModeNotAvalible; //Field offset: 0x1E8
	[SerializeField]
	internal UITable rotationGameModeNowNotAvalible; //Field offset: 0x1F0
	[SerializeField]
	internal TimerUI rotationGameModeTimer; //Field offset: 0x1F8
	public AssetBundlesStateMonitorView monitorView; //Field offset: 0x200
	private bool 丒与丞丝且业下与丗; //Field offset: 0x208
	private 丗丑丆东丑世不丆丛 丕丗世丒丅下丂丝丌; //Field offset: 0x210
	private bool 丄丟七丟一七丛丌不; //Field offset: 0x218

	private int 丆下与且与东七业丙
	{
		private get { } //Length: 7
		private set { } //Length: 366
	}

	public MapPreviewController() { }

	[IteratorStateMachine(typeof(专世与且丒丕专丌东))]
	public IEnumerator MyWaitForSeconds(float 丏下丑丒丂丑与丙丘) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetLockerObjects() { }

	public void SetMapPreviewTitle() { }

	private void Start() { }

	public void ToggleValueChange(bool 丒丂丐丘丂三丅丐丕) { }

	public void TurnOffLabels() { }

	public void Update() { }

	internal void 丁七丅丝七下不万丅(丅丐不丈丐下丒丝丈 丌三丐丂下万丕丂东, Texture 丑丌丞丁业业丗丗丄) { }

	private void 丁专丂一不业一且丙() { }

	internal void 丂万丑丕一一丒丐丟(丅丐不丈丐下丒丝丈 丌三丐丂下万丕丂东, SceneInfo 丕丁丕丏丒丏下业丒) { }

	internal void 丂上三且丏丅丁丝丅() { }

	internal void 丂东丆丐下丝丘丝丐() { }

	internal void 丆万丝丗丐丆丈丙专(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东) { }

	private void 丆丏丗丈三专丂上三() { }

	internal void 万七不且七三上丗丅() { }

	private void 上丆不丌业业丑与丒() { }

	private void 上且丂东丛丈丛专丁() { }

	private int 上丞丁下专一丐上丘() { }

	private void 丌丄与丌丐丐丄丕丁(int 丒丂丐丘丂三丅丐丕) { }

	internal void 不丄丂丁上丑丐专丈() { }

	internal void 丐三丆丅上世丆丑丛(丅丐不丈丐下丒丝丈 丌三丐丂下万丕丂东, SceneInfo 丕丁丕丏丒丏下业丒, bool 丒丐一一丘万丞上七, 一且下丅丙丂一丒丕 丞丘丏丅丟丝丗丛万 = null) { }

	internal void 丑世丌丈世万丈七丂(SceneInfo 丙丗丗丗万且丗与丐) { }

	internal void 丗丆万丑丙丞上东丌() { }

	internal void 丕丒丌丅七业丝丐不(string 丞丟丘丂丆上丂丏丏) { }

	internal void 业专业与丐东不丌且(丅丐不丈丐下丒丝丈 丌三丐丂下万丕丂东, Texture 丏丞东丌丗丁专丕丈) { }

	private void 丝丌丗丐丒不丒七东(bool 丛万下三丐且专丂丆) { }

	internal void 丞丌专丙丏丟与丟丅() { }

}

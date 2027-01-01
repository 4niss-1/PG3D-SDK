//Type is in global namespace

public sealed class MapPreviewController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HashSet<三丌业丏专七丘三丕>> <>9__85_0; //Field offset: 0x8
		public static Func<UILabel, GameObject> <>9__90_0; //Field offset: 0x10
		public static Func<HintObject, HintItem> <>9__95_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal HashSet<三丌业丏专七丘三丕> 丐三丘丟丏丑丂丕下() { }

		internal GameObject 丘业下丐不丆丘丑下(UILabel x) { }

		internal HintItem 丛丄丆一七丅丞丞专(HintObject x) { }

	}

	[CompilerGenerated]
	private sealed class 丁东下丘丝丒一丝丗 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float tm; //Field offset: 0x20
		private float <startTime>5__2; //Field offset: 0x24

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
		public 丁东下丘丝丒一丝丗(int <>1__state) { }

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

	private readonly string[] 丘丞丅丁丗丙丘不与; //Field offset: 0x20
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
	internal int 下丅下丒丂世世丐七; //Field offset: 0x188
	private MyCenterOnChild 丆丂东世七不丆丙丆; //Field offset: 0x190
	public bool squadMode; //Field offset: 0x198
	internal 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞; //Field offset: 0x1A0
	public LockerSquadButton Locker; //Field offset: 0x1A8
	internal bool 不一三下丁丒丞丐上; //Field offset: 0x1B0
	private bool 丒丗丙丐七丛丘七丅; //Field offset: 0x1B1
	internal 三丌业丏专七丘三丕 七丞丏三丙丝丁上丗; //Field offset: 0x1B4
	internal 三丌业丏专七丘三丕 世一业七丒丏丈丘东; //Field offset: 0x1B8
	[SerializeField]
	private GameObject sizeMapContainer; //Field offset: 0x1C0
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private int _ratingVal; //Field offset: 0x1C8
	internal 丝丟与丝丝且丂世丕 下丝与且业丂三丁丒; //Field offset: 0x1D0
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
	private bool 丌丟三丅丄丛丙丗下; //Field offset: 0x208
	private 七丂丕下三丈业丑丌 丗上不丄且丄丘一丝; //Field offset: 0x210
	private bool 且下世万万丟与专丘; //Field offset: 0x218

	private int 丅上丝丞丕丐丙丟上
	{
		 get { } //Length: 7
		 set { } //Length: 366
	}

	public MapPreviewController() { }

	[IteratorStateMachine(typeof(丁东下丘丝丒一丝丗))]
	public IEnumerator MyWaitForSeconds(float 丛丞不一一世丞丗丗) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetLockerObjects() { }

	public void SetMapPreviewTitle() { }

	private void Start() { }

	public void ToggleValueChange(bool 丁丗世下七丒丑丏丒) { }

	public void TurnOffLabels() { }

	public void Update() { }

	internal void 丂丙一丑七下丑丟丕() { }

	internal void 丅丞丆丐丟与丈丏丈() { }

	private void 三丌丑专世丏丕丌丝(int 丁丗世下七丒丑丏丒) { }

	private void 三丗丛且丑丐丁丕三(bool 世丙丂丟丂丂丌七专) { }

	internal void 三丙丁丟七丘不世丆(三丌业丏专七丘三丕 世一业七丒丏丈丘东, SceneInfo 丑一业丅丝丏七丄丈, bool 世丘丐东丕丄且丅丞, 上丐东丑三上丞一丐 东且丘丅丆丛丞三丙 = null) { }

	private void 三业万丝下上不丐丙() { }

	internal void 三丞不丄世上丗不丈(三丌业丏专七丘三丕 世一业七丒丏丈丘东, SceneInfo 丑一业丅丝丏七丄丈) { }

	internal void 丌七丙丈丒专丗专丘(三丌业丏专七丘三丕 世一业七丒丏丈丘东, Texture 丂业丏且丌与丕不下) { }

	internal void 与业专丟下下丕七丕(string 丗不万丏一丄丄丛丁) { }

	internal void 丏丒丏不丐专丂七丗() { }

	internal void 丑丌丄丐丁丘上丁东(三丌业丏专七丘三丕 万上专东丝上下丐丆) { }

	private void 丒丁东万丄万丑且丆() { }

	internal void 专一业七万丕东且下() { }

	private void 丕三万丟万丈业丝与() { }

	internal void 丙一丆下丆七不丌丞(SceneInfo 丐下丘丄丗丝丑下丄) { }

	internal void 丙丆丂万三丅丌丛丗(三丌业丏专七丘三丕 世一业七丒丏丈丘东, Texture 一丆且丌世且丒丈一) { }

	private int 丛丐丁丘丏丐丅丕丒() { }

	internal void 丛丟丅不丐世丙丕丁() { }

	internal void 丞丒七丛丞万丁且丌() { }

	private void 丞东丗丁万上丕专丙() { }

}

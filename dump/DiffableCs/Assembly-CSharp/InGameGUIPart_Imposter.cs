//Type is in global namespace

public class InGameGUIPart_Imposter : InGameGUIPartContainer
{
	public struct 上丁丅丟丂丏丄丂丅
	{
		public float 丐丅丑丂丒丟一万丁; //Field offset: 0x0
		public float 七丕东丏丏丁丒三丗; //Field offset: 0x4
		public int 丗三丁丛丐丛丒丛万; //Field offset: 0x8
		public bool 丙丗东丝下七万丑世; //Field offset: 0xC
		public bool 丅七丟丘丛丆世丐世; //Field offset: 0xD

		public 上丁丅丟丂丏丄丂丅(int 丟七丟丞丞业丕丏丒 = 0, bool 丛世专丈七丗丗丝丒 = false, float 丛且世丌东上三业丕 = 0, float 丒七丄丏世丕丟丁丂 = 0, bool 与丟丑上丏上丙丘丝 = false) { }

	}

	[CompilerGenerated]
	private sealed class 与丆一东丐业专丞丙 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameGUIPart_Imposter <>4__this; //Field offset: 0x20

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
		public 与丆一东丐业专丞丙(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丙东丒丆与丙世丞专
	{
		public NetworkStartTable myPlayer; //Field offset: 0x10
		public NetworkStartTable killer; //Field offset: 0x18

		public 丙东丒丆与丙世丞专() { }

		internal bool 万丈丂丝下丈丄丙丂(ValueTuple<string, Color32> x) { }

		internal bool 丕丁丅丞丒丛且丏与(ValueTuple<string, Color32> x) { }

	}

	private const float 丞丁丁三丑丘丛不丒; //Field offset: 0x0
	public static InGameGUIPart_Imposter instance; //Field offset: 0x0
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x28
	public AudioSource myAudio; //Field offset: 0x30
	public AudioClip notificationKillSfx; //Field offset: 0x38
	public MiniMapController miniMap; //Field offset: 0x40
	[Header("Прогресс бар одного задания")]
	public GameObject pointCaptureBar; //Field offset: 0x48
	public UISprite captureBarSprite; //Field offset: 0x50
	public UILabel pointCaptureName; //Field offset: 0x58
	[Header("Общий прогресс бар всех заданий")]
	public GameObject mainTaskBar; //Field offset: 0x60
	public UISprite mainTaskBarSprite; //Field offset: 0x68
	[Header("Прогресс бар оставшегося времени матча для монстра и команды")]
	public GameObject monsterTimeLeftBar; //Field offset: 0x70
	public UISprite monsterTimeLeftBarSprite; //Field offset: 0x78
	public UILabel monsterTimeLeftBarLabel; //Field offset: 0x80
	public GameObject crewTimeLeftBar; //Field offset: 0x88
	public UISprite crewTimeLeftBarSprite; //Field offset: 0x90
	public UILabel crewTimeLeftBarLabel; //Field offset: 0x98
	[Header("Сообщение об убийстве члена команды монстром")]
	public GameObject crewDeadMessageObject; //Field offset: 0xA0
	public UILabel crewDeadNicknameLabel; //Field offset: 0xA8
	public UITexture crewDeadAvatarTexture; //Field offset: 0xB0
	[Header("Сообщение для новоявленного призрака")]
	public GameObject keepTasking; //Field offset: 0xB8
	[Header("Виньетка спрятавшегося в шкаф")]
	public GameObject vignetteHidden; //Field offset: 0xC0
	[Header("Сообщение для людей о том, что надо разбегаться, с таймером")]
	public GameObject crewTimerMessageObject; //Field offset: 0xC8
	public UILabel crewTimerMessageLabel; //Field offset: 0xD0
	[Header("Сообщение о мутации для людей")]
	public GameObject monsterMutationForCrew; //Field offset: 0xD8
	public UITexture monsterMutationForCrewIcon; //Field offset: 0xE0
	public UILabel monsterMutationForCrewLabel; //Field offset: 0xE8
	[Header("Сообщение о мутации для монстров")]
	public GameObject monsterMutationForMonster; //Field offset: 0xF0
	public UILabel monsterMutationForMonsterLabel; //Field offset: 0xF8
	public UITexture monsterMutationForMonsterIcon; //Field offset: 0x100
	[Header("Стартовая инструкция для монстра")]
	public GameObject monsterStartInstruction; //Field offset: 0x108
	[Header("Стартовая инструкция для людей")]
	public GameObject crewStartInstruction; //Field offset: 0x110
	[Header("Виньетка")]
	public GameObject vignette; //Field offset: 0x118
	[Header("Стартовое сообщение: вы монстр")]
	public GameObject youAreMonster; //Field offset: 0x120
	[Header("Стартовое сообщение: вы член команды")]
	public GameObject youAreCrewMember; //Field offset: 0x128
	[Header("Стартовый брифинг для монстра")]
	public GameObject briefingMonster; //Field offset: 0x130
	[Header("Стартовый брифинг для члена команды")]
	public GameObject briefingCrew; //Field offset: 0x138
	[Header("Индикаторы членов команды вверху экрана")]
	public GameObject remainingCrew; //Field offset: 0x140
	[Header("Монстр тебя поймал")]
	public GameObject monsterHaveCaughtYou; //Field offset: 0x148
	[Header("Монстр на свободе")]
	public GameObject monsterOnTheLoose; //Field offset: 0x150
	[Header("Список заданий")]
	public ImposterModeTasksUI tasksUI; //Field offset: 0x158
	public UILabel myPlayerTaskCount; //Field offset: 0x160
	public UILabel crewmenTasksCount; //Field offset: 0x168
	[Header("Кнопки саботажей")]
	public GameObject sabotageButtons; //Field offset: 0x170
	public SabotageButtonUI reactorSabotageButton; //Field offset: 0x178
	public SabotageButtonUI oxygenSabotageButton; //Field offset: 0x180
	public List<SabotageDoorButtonUI> doorsSabotageButtons; //Field offset: 0x188
	[Header("Визуальный эффект саботажа")]
	public PlayGadgetSFX sabotageSFX; //Field offset: 0x190
	[Header("Показать роль игрока")]
	public PlayGadgetSFX youAreImposter; //Field offset: 0x198
	public PlayGadgetSFX youAreCrewman; //Field offset: 0x1A0
	public PlayGadgetSFX deadSFX; //Field offset: 0x1A8
	[Header("Визуальный эффект, задание выполнено")]
	public PlayGadgetSFX taskComplete; //Field offset: 0x1B0
	[Header("Остальное")]
	public UITextureMasked deadMyPlayerAvatar; //Field offset: 0x1B8
	[Header("Остальное")]
	public UITextureMasked deadKillerAvatar; //Field offset: 0x1C0
	public UISprite deadMyPlayerBG; //Field offset: 0x1C8
	public UISprite deadKillerBG; //Field offset: 0x1D0
	public GameObject imposterMiniMapTip; //Field offset: 0x1D8
	[SerializeField]
	internal HFMRemaningCrewIndicator remaningCrewIndicator; //Field offset: 0x1E0
	private Dictionary<丘丟丆丌丒丏世丄丁, TaskUIImposterModeAbstract> 三丒不丛与丒三丏丑; //Field offset: 0x1E8
	private TaskUIImposterModeAbstract 东丅七丌不不丑丂专; //Field offset: 0x1F0
	private int 七丂业下丒专丁丄业; //Field offset: 0x1F8
	private Coroutine 且业与丌丁东丟三专; //Field offset: 0x200
	public Dictionary<GameObject, 上丁丅丟丂丏丄丂丅> messagesBase; //Field offset: 0x208
	public Texture superHearingIcon; //Field offset: 0x210
	public Texture superVisionIcon; //Field offset: 0x218
	public Texture superSpeedIcon; //Field offset: 0x220
	private bool 下丟丘丒与丈不丒丙; //Field offset: 0x228

	internal static bool 丄丒与业一丗丌丕丑
	{
		 get { } //Length: 301
	}

	public InGameGUIPart_Imposter() { }

	private void Awake() { }

	public bool CheckTapOnSabotageButton(Vector3 且丕丈丐丐丒世业丐) { }

	public void CloseTaskUI() { }

	public void HideAllMessages() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMutationTypeIcon(丗丕下东丙丏不丘万 丗丄世且丐丈丏三丈, UITexture 丅万丛丑丟七上丏丌) { }

	public void ShowMessageBriefingCrew() { }

	public void ShowMessageBriefingMonster() { }

	public void ShowMessageCrewInstruction(bool 丄丞丑丟丌丏丆丛下) { }

	public void ShowMessageCrewRunTimer(bool 丄丞丑丟丌丏丆丛下) { }

	public void ShowMessageKeepTasking() { }

	public void ShowMessageMonsterHaveCaughtYou() { }

	public void ShowMessageMonsterInstruction() { }

	public void ShowMessageMonsterMutationForCrew(string 七万不三业丆丟一专, 丗丕下东丙丏不丘万 丗丄世且丐丈丏三丈) { }

	public void ShowMessageMonsterMutationForMonster(string 七万不三业丆丟一专, 丗丕下东丙丏不丘万 丗丄世且丐丈丏三丈) { }

	public void ShowMessageMonsterOnLoose() { }

	public void ShowMessageVignette() { }

	public void ShowMessageYouAreCrewMember() { }

	public void ShowMessageYouAreMonster() { }

	public void ShowWorldMap(bool 丐丏下下万世与丕世) { }

	private void Start() { }

	private void Update() { }

	private void 一丛丝丑丌丗丕丛业() { }

	internal void 丆上丛丑丂丌万业且(Player_move_c 丁下丂丕丙丅丈丐丗) { }

	internal static bool 上丘东下丏丟丒七丞() { }

	private void 丑丕丑丁丐上业且万(GameObject 丝与丟三丕丙下七丑, bool 丐丏下下万世与丕世, float 上丆与丛万丐丗丐丌 = 3, float 丅丟与丟上丛且东一 = 0) { }

	internal void 丘丂上三丌丄不丟丒() { }

	[IteratorStateMachine(typeof(与丆一东丐业专丞丙))]
	private IEnumerator 丙丘与且一七丏丙丛() { }

	private void 业世丛一丝一丝丄东() { }

	private void 丞丝且与且丌丂丑丆() { }

	internal void 丟丗丆丅丝专丕丑丟(PlayerTaskImposterMode 世丝丐丌丄三不丌丁) { }

}

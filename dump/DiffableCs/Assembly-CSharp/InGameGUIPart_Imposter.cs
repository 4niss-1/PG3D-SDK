//Type is in global namespace

public class InGameGUIPart_Imposter : InGameGUIPartContainer
{
	[CompilerGenerated]
	private sealed class 丅专丟业丁丈丁下与 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameGUIPart_Imposter <>4__this; //Field offset: 0x20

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
		public 丅专丟业丁丈丁下与(int <>1__state) { }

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

	internal struct 与丌专下与丐丒世上
	{
		public float 丒丕东不不丂丒丄丁; //Field offset: 0x0
		public float 丆丁业七丄丕丘世且; //Field offset: 0x4
		public int 业丛丕下一业丒丞丂; //Field offset: 0x8
		public bool 与丒七专丘与丌丛丐; //Field offset: 0xC
		public bool 丛一且丞丄丑且万东; //Field offset: 0xD

		public 与丌专下与丐丒世上(int 业丟丐专下丈丟丌丑 = 0, bool 七丘世丞三丙丟丕与 = false, float 丂丅丘丕丆不丛丘万 = 0, float 丅与丄丑丌不丑不丟 = 0, bool 丁丑不下丗与与世丆 = false) { }

	}

	[CompilerGenerated]
	private sealed class 与世丘丑下丙丒丒丈
	{
		public NetworkStartTable myPlayer; //Field offset: 0x10
		public NetworkStartTable killer; //Field offset: 0x18

		public 与世丘丑下丙丒丒丈() { }

		internal bool 一世丙丝业万丗东丟(ValueTuple<String, Color32> x) { }

		internal bool 丏上丗丞丑七丕专与(ValueTuple<String, Color32> x) { }

	}

	private const float 世丕与下丂丕不七与; //Field offset: 0x0
	public static InGameGUIPart_Imposter instance; //Field offset: 0x0
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x28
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
	private Dictionary<丆丝业丁丑丒丝丂丈, TaskUIImposterModeAbstract> 丏丝丅丄东丟丛丕丂; //Field offset: 0x1E8
	private TaskUIImposterModeAbstract 丅丙丗世丒且丙丕丝; //Field offset: 0x1F0
	private int 丟丟与丕丈丅不丒丟; //Field offset: 0x1F8
	private Coroutine 丐且三丒专丂丄东丕; //Field offset: 0x200
	public Dictionary<GameObject, 与丌专下与丐丒世上> messagesBase; //Field offset: 0x208
	public Texture superHearingIcon; //Field offset: 0x210
	public Texture superVisionIcon; //Field offset: 0x218
	public Texture superSpeedIcon; //Field offset: 0x220
	private bool 丅丆下七丞丙丑丝下; //Field offset: 0x228

	internal static bool 上丑不丐丏世丐上东
	{
		internal get { } //Length: 301
	}

	public InGameGUIPart_Imposter() { }

	private void Awake() { }

	public bool CheckTapOnSabotageButton(Vector3 丌丄丐丆丑丟丟丆不) { }

	public void CloseTaskUI() { }

	public void HideAllMessages() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetMutationTypeIcon(丌业丛丟与丅丝万丌 丈与业三丂丄丏丟一, UITexture 下丗下世丏世丐丙丅) { }

	public void ShowMessageBriefingCrew() { }

	public void ShowMessageBriefingMonster() { }

	public void ShowMessageCrewInstruction(bool 世丐丏丛东丈丒与万) { }

	public void ShowMessageCrewRunTimer(bool 世丐丏丛东丈丒与万) { }

	public void ShowMessageKeepTasking() { }

	public void ShowMessageMonsterHaveCaughtYou() { }

	public void ShowMessageMonsterInstruction() { }

	public void ShowMessageMonsterMutationForCrew(string 丐东三丟丆下丈丝丕, 丌业丛丟与丅丝万丌 丈与业三丂丄丏丟一) { }

	public void ShowMessageMonsterMutationForMonster(string 丐东三丟丆下丈丝丕, 丌业丛丟与丅丝万丌 丈与业三丂丄丏丟一) { }

	public void ShowMessageMonsterOnLoose() { }

	public void ShowMessageVignette() { }

	public void ShowMessageYouAreCrewMember() { }

	public void ShowMessageYouAreMonster() { }

	public void ShowWorldMap(bool 丟丕丝丏丏丞一世七) { }

	private void Start() { }

	private void Update() { }

	internal void 一丅丞且丈上丏丙丏() { }

	[IteratorStateMachine(typeof(丅专丟业丁丈丁下与))]
	private IEnumerator 丁下东与丅上丝丆丌() { }

	internal void 丆丏丑世丌丌上一世(PlayerTaskImposterMode 丗三丞丑丐业与丄丐) { }

	private void 丈上世万下丆丘丕丆() { }

	internal static bool 不丁一东丗丘丄丅丐() { }

	private void 丏丈七下丟丂丟万丘() { }

	private void 业丑万业不丟丛三丂(GameObject 丕丘丞丁丈业世丏丑, bool 丟丕丝丏丏丞一世七, float 丛不丙丗丅丟丅且不 = 3, float 丕丛丅丏丟且丛丏丗 = 0) { }

	private void 业丛丁丛七七不丛专() { }

	internal void 丞上丈丒丞丒下三丞(Player_move_c 三业丈世丝丞丁丅下) { }

}

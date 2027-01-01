//Type is in global namespace

internal sealed class CompetitionConnectWindow : MonoBehaviour
{
	private enum 丒丙上丌且丄丁一丆
	{
		Undefined = 0,
		ConnectingToServer = 1,
		ConnectingToRoom = 2,
		ServerUnavailable = 3,
		JoinRoomFailed = 4,
		Searching = 5,
		GameIsReady = 6,
		LateMessage = 7,
		TimeOutMessage = 8,
		LeaveConfirm = 9,
		SearchLastMatch = 10,
		Reconnect = 11,
		MatchEnded = 12,
		ConfirmPenalty = 13,
	}

	private enum 丘万丕世世丏丙万下
	{
		completed = 0,
		dialog = 1,
		waiting = 2,
	}

	private static bool 且丑丏丝专业丁下七; //Field offset: 0x0
	private static 丘万丕世世丏丙万下 且上丐且丒丏丄丆丅; //Field offset: 0x1
	private static string 三丟东东上万丕万丁; //Field offset: 0x8
	[SerializeField]
	private GameObject sharedBackground; //Field offset: 0x20
	[SerializeField]
	private GameObject clicksBlocker; //Field offset: 0x28
	[Header("Connection")]
	[SerializeField]
	private GameObject connectionStateView; //Field offset: 0x30
	[SerializeField]
	private UILabel connectionTitleLabel; //Field offset: 0x38
	[SerializeField]
	private UILabel connectionDescription; //Field offset: 0x40
	[Header("Searching")]
	[SerializeField]
	private GameObject searchingStateView; //Field offset: 0x48
	[SerializeField]
	private MatchMakingMember[] membersIcons; //Field offset: 0x50
	[SerializeField]
	private WidgetLayout membersLayout; //Field offset: 0x58
	[SerializeField]
	private ButtonHandler SearchingCancelButton; //Field offset: 0x60
	[Header("GameIsReady")]
	[SerializeField]
	private GameObject gameIsReadyStateView; //Field offset: 0x68
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x70
	[SerializeField]
	private ButtonHandler acceptButton; //Field offset: 0x78
	[SerializeField]
	private AudioClip alarmAudio; //Field offset: 0x80
	[Header("Late")]
	[SerializeField]
	private GameObject lateStateView; //Field offset: 0x88
	[SerializeField]
	private UILabel lateMessageLabel; //Field offset: 0x90
	[SerializeField]
	private ButtonHandler lateOkButton; //Field offset: 0x98
	[Header("ServerUnavailable")]
	[SerializeField]
	private GameObject serverUnavailableView; //Field offset: 0xA0
	[Header("Interrupting action")]
	[SerializeField]
	private GameObject leaveConfirmView; //Field offset: 0xA8
	[SerializeField]
	private ButtonHandler leaveYesButton; //Field offset: 0xB0
	[SerializeField]
	private ButtonHandler leaveNoButton; //Field offset: 0xB8
	[Header("Search Last Match")]
	[SerializeField]
	private GameObject searchLastMatchView; //Field offset: 0xC0
	[Header("Reconnect Last Match")]
	[SerializeField]
	private GameObject reconnectView; //Field offset: 0xC8
	[SerializeField]
	private ButtonHandler reconnectYesButton; //Field offset: 0xD0
	[SerializeField]
	private ButtonHandler reconnectNoButton; //Field offset: 0xD8
	[Header("Last Match Ended")]
	[SerializeField]
	private GameObject matchEndView; //Field offset: 0xE0
	[SerializeField]
	private ButtonHandler matchEndOkButton; //Field offset: 0xE8
	[Header("Penalty Confirmation")]
	[SerializeField]
	private PenaltyConfirmDialog confirmDialog; //Field offset: 0xF0
	private 丒丙上丌且丄丁一丆 丁丟丝世丁丈丟丛丗; //Field offset: 0xF8
	private 丒丙上丌且丄丁一丆 丐丙丞丐丂东丗丟三; //Field offset: 0xFC
	private 丒丙上丌且丄丁一丆 三下丁上上下七丞丕; //Field offset: 0x100
	private float 万丅丄丛万专丘丕三; //Field offset: 0x104
	private bool 万丞七丂丗七丑世且; //Field offset: 0x108
	private int 丏丅丛丁丗丈丛不万; //Field offset: 0x10C
	private Action 与丝且与丟与丑丗业; //Field offset: 0x110
	private bool 丈东丂丌丏三丈丙丌; //Field offset: 0x118
	private bool 且专丛丞丝东世丝丛; //Field offset: 0x119
	private IDisposable 丁丌丗业丕丄东万丟; //Field offset: 0x120
	private 丆七万下丁世不丌三 世三丁丗七丛丆丛丆; //Field offset: 0x128
	private 丈丄丒丝丂丅专丘丆 丛下丂丒世丁丄专七; //Field offset: 0x130
	private 上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞; //Field offset: 0x138
	private int 一丟丁且丏丏丟丆东; //Field offset: 0x140
	private 三丌业丏专七丘三丕 丄东专丂下丁三丕三; //Field offset: 0x144

	internal static bool 丌世东不丝丄丅万七
	{
		 get { } //Length: 78
	}

	internal static bool 丘上丙丅丙丑下东丆
	{
		 get { } //Length: 82
	}

	private static CompetitionConnectWindow() { }

	public CompetitionConnectWindow() { }

	private void Awake() { }

	private void OnConnectionFail() { }

	private void OnDestroy() { }

	private void OnFailedToConnect(int 世与三丘丏丟上专业) { }

	private void Update() { }

	private void 一丆上七丛丌且丁业(object 丄世下七丄丏丟下丗, EventArgs 业丂丟业丕丗上丑丂) { }

	private void 丁七丛三与丒丄丙丏() { }

	private void 丂业丏丂丄丐丗丑丑() { }

	private void 丂东一丐丟丏丈丙丑(object 丄世下七丄丏丟下丗, EventArgs 业丂丟业丕丗上丑丂) { }

	private void 七丐丒丈丂世上不丈() { }

	private void 七丝丒世丛丏业丛七(string 下丑一丞且丐丑七丛) { }

	private void 丆且丏下丞丒丂丝世() { }

	private void 万万丞万丛丏丐丈丝() { }

	private void 万丑丄万丘三丁下丆() { }

	private void 万专丒万七七万丅三() { }

	private void 三七丟丝丙丟专与丑(string 丅丙且丒一丑与丑丈) { }

	internal void 三与丈丑丛丒三一万(Action 丂上且丞丂东丌丄七) { }

	private void 三丑与丗丌下且丛丝(object 丄世下七丄丏丟下丗, EventArgs 业丂丟业丕丗上丑丂) { }

	internal bool 上丟七丞丕丈不丟一() { }

	private void 下不丂丒业丁丂丈丗() { }

	private void 下丗丅丘一与丁上专(bool 丒丁不一丌丆丟业丙 = false) { }

	private void 下丘万与七一丟专丁() { }

	private void 下丝丒七丟丄丝丛三(object 丄世下七丄丏丟下丗, EventArgs 业丂丟业丕丗上丑丂) { }

	private void 丌万且万万丗下丙世() { }

	internal void 丌且专一丑丙丆丙专(bool 业一丐万丕丒丒与丂) { }

	private void 丏丄丕且上丐丂丛丒() { }

	private void 丏丗丟下上丄丞丑丛(int 丘丙丝与专丆东丞丘) { }

	private void 丐丐世且丐且丏丐丄() { }

	private void 丐世万丌丏业与丁丁() { }

	private void 丐丞与且丏三丟丘丛() { }

	private void 丑丏万三万上丒丐丆() { }

	internal static void 丑东不丘丒下丂丛丏() { }

	private void 丒上丘与与且且专丗() { }

	private void 丒不丏丒丆不丐上专() { }

	private void 专与不丗万丕不丌一(string 万丙丘专丑专丌专丞) { }

	private void 专丙一万丙丅且与丏() { }

	private void 丗业且丈丅丙丟上东() { }

	internal static bool 且上下丐丆丄丂丌丁() { }

	internal static bool 且丑业丛丙丑丌丑丝() { }

	private void 且丕丟专丂三丅丆丟(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丕丄万三世丁丝上丐() { }

	private void 丕丏一丕下丅上丂丂(object 丄世下七丄丏丟下丗, EventArgs 业丂丟业丕丗上丑丂) { }

	private void 世丅丁与上丙丆丆丞() { }

	private void 世丘万丄专专三丑不() { }

	private void 丙万上一一上世世丄(bool 丑七丙丛一丛东三下) { }

	private void 丙与丕丐丄专丝不下() { }

	private void 业万与七下且丆丙七() { }

	internal void 丛上下丛万专丟丙与(上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞, 三丌业丏专七丘三丕 世一业七丒丏丈丘东, int 一丟丁且丏丏丟丆东) { }

	private void 丛丌丁丞万丅不丗专(bool 与丈丆丗东七七丑丅 = false) { }

	private void 东世七不七七一丂丟() { }

	private void 东东一上业丏与丌丕(丒丙上丌且丄丁一丆 丂丑世丂世丟丐丁丂) { }

	private void 丝丁一丞丒一七丄丒(int 丞丈丅一丞丞丘且七) { }

	private void 丞丅不丙丒丐与丕且(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void 丞丑丌丁丑丂丏丘丗(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 丞丝三专专丐丁丗丁() { }

	private void 丟丙不业丐丈丕丁丁() { }

}

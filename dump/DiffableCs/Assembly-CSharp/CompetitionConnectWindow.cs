//Type is in global namespace

internal sealed class CompetitionConnectWindow : MonoBehaviour
{
	private enum 且丞三丂丗丒世丂下 : byte
	{
		completed = 0,
		dialog = 1,
		waiting = 2,
	}

	private enum 丝世丁丌丘下丙丁丈 : int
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

	private static bool 丌不世七下丏与丗上; //Field offset: 0x0
	private static 且丞三丂丗丒世丂下 丂丂丁丒丅专七丕丘; //Field offset: 0x1
	private static string 丌丅丂丛丏业丘丙上; //Field offset: 0x8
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
	private 丝世丁丌丘下丙丁丈 丞下东丅丈丅丈不丘; //Field offset: 0xF8
	private 丝世丁丌丘下丙丁丈 丂丕东丌且业丌世七; //Field offset: 0xFC
	private 丝世丁丌丘下丙丁丈 一丅业丑业丙丛三丐; //Field offset: 0x100
	private float 丑七丕丟业上业东七; //Field offset: 0x104
	private bool 一与三丄且七丐一丕; //Field offset: 0x108
	private int 丘丘丕且丞且丅丏且; //Field offset: 0x10C
	private Action 下丗万丑下丛且丄丅; //Field offset: 0x110
	private bool 不丞与万世东专丅丂; //Field offset: 0x118
	private bool 与丒丂丟丛专丂业丝; //Field offset: 0x119
	private IDisposable 业丝专丟不丙丑上七; //Field offset: 0x120
	private 丕一丄不下丁丅丁专 七丏业丁丟丟一丈丝; //Field offset: 0x128
	private 丘丁上与丑丕丄上丅 丄丆丙丌三丛丟丕丐; //Field offset: 0x130
	private 一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞; //Field offset: 0x138
	private int 丐专万下一不丘不七; //Field offset: 0x140
	private 丅丐不丈丐下丒丝丈 七丌专且丌业与丒万; //Field offset: 0x144

	internal static bool 与一丐丆丘丙丄世丄
	{
		internal get { } //Length: 82
	}

	internal static bool 业丌七七丆丙七丆丟
	{
		internal get { } //Length: 78
	}

	private static CompetitionConnectWindow() { }

	public CompetitionConnectWindow() { }

	private void Awake() { }

	private void OnConnectionFail() { }

	private void OnDestroy() { }

	private void OnFailedToConnect(int 七丅专丝丞丐丂东丌) { }

	private void Update() { }

	private void 一丂丕丌丈丟丞丄一() { }

	private void 一丈丝丏丟丆丕丑上(object 丈丌与东不丁丌丏东, EventArgs 丞丕丘七丄丟丞丘丌) { }

	internal bool 一丞丐丘与万业与上() { }

	private void 丁丏丄与业丕与丁丘(int 丞不丌丘三下世丈世) { }

	internal void 丁丑业上七丏与东七(Action 且丌丞丏丆三丝丏丁) { }

	private void 丂丕丝丝丈且丈专丘(bool 丄且东专丅丛丐一丏 = false) { }

	private void 七七下丗业丙丞丟丛() { }

	private void 丅七七专下世万丂丟() { }

	private void 丅丈三丝丕丌业一业() { }

	private void 丆与丌丙丆丅七丕上() { }

	private void 万丑丒丗丛丞东上且(object 丈丌与东不丁丌丏东, EventArgs 丞丕丘七丄丟丞丘丌) { }

	private void 万丘丌丐丌丑丂一东() { }

	private void 万丙丙丆丟丝业丒丄() { }

	private void 丈七丞丘丕丕东丞丄(丝世丁丌丘下丙丁丈 丏丁上丙丘东丌丌丕) { }

	private void 丈专丆丈丏丂世不丑(bool 丘不丅万且丄丛专七) { }

	private void 丈业丌一下丙下下丄(int 世丟下丝万丆丂且与) { }

	private void 三丆丛与丕三丕丗丐(string 丈七丙丙与丒丆丈丅) { }

	private void 上丆丏丏上丑丁与世(object 丈丌与东不丁丌丏东, EventArgs 丞丕丘七丄丟丞丘丌) { }

	private void 上丐东丛丌三丑不万() { }

	internal static void 下一丁丑丒丞七丐丞() { }

	private void 下丆万丘业丂丛业丒() { }

	private void 丌丘不且且丐丏一七() { }

	private void 不三丛且丒万不七丆() { }

	internal static bool 不不丅丟业丛丂丞丁() { }

	internal void 与专丐丕万下丌丘丈(一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞, 丅丐不丈丐下丒丝丈 丌三丐丂下万丕丂东, int 丐专万下一不丘不七) { }

	private void 丏丙下丝丗下上世丐() { }

	private void 丏丟丛一上下东丄丏(string 丘与丟东丙万丁丂丌) { }

	private void 丐七三东丘丅不丆世() { }

	private void 丐丝丁不丑且不上丆() { }

	private void 专三丝丞丞业丌丄万() { }

	private void 且丂丗丙丄下专丘丆() { }

	private void 丕东一丛丘且万丈丈(object 丈丌与东不丁丌丏东, EventArgs 丞丕丘七丄丟丞丘丌) { }

	private void 丕丝丏丏且与丛万丞() { }

	private void 丘丅丟上东丕丟丌丞() { }

	private void 丘不不专业丘与专不() { }

	private void 丘丏万丗丛丙三丒丝() { }

	private void 丘专丟与世丗丁丛丆(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal void 丙三丑与丌丈下丒丙(bool 丑上且上丆下丁丘东) { }

	private void 丙丗专丅上专丆下业(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal static bool 业不丈丟下丑丄一三() { }

	internal void 业与丙万丝上东世丌() { }

	private void 业东丄世且丁丞世丐(bool 丁下万丛丌不七下三 = false) { }

	private void 东丂丐丌业丁一丄丂(object 丈丌与东不丁丌丏东, EventArgs 丞丕丘七丄丟丞丘丌) { }

	private void 东世丛下丘且丈丙丄() { }

	private void 丝丁下丆丌丐丙业丂(string 世七丟丄丟丈丕丏丝) { }

	private void 丝万东世与不丘丒丈() { }

	private void 丝丛万丒丞丟丙世丁() { }

	private void 丞一丆万下丏丄丑丄() { }

	private void 丞业一与七丒丙七丅(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丟丒丗专与一上业丂() { }

	private void 丟丙世丑丝专丐丌丛() { }

}

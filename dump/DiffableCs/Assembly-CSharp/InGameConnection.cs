//Type is in global namespace

public class InGameConnection : MonoBehaviour
{
	public enum DisconnectActionType : int
	{
		Exit = 0,
		Reconnect = 1,
		RandomGame = 2,
		SelectNewMap = 3,
		ChangeRoomMatchmaking = 4,
	}

	[CompilerGenerated]
	private sealed class 丐上世七丕上不三丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameConnection <>4__this; //Field offset: 0x20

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
		public 丐上世七丕上不三丆(int <>1__state) { }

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

	internal static string 丟上丒丂丗丅丕丕上; //Field offset: 0x0
	private static string 丁丏丝不专专丆丑丗; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Boolean> 下丗上下三丅丆专一; //Field offset: 0x10
	internal static string 专丐东丐丕不丈丌丂; //Field offset: 0x18
	public ReconnectInterface reconnectInterface; //Field offset: 0x20
	public OnlineModeController mode; //Field offset: 0x28
	public float timerShowNotConnectToRoom; //Field offset: 0x30
	internal SceneInfo 丄丂丆丗丑丑丟万不; //Field offset: 0x38
	internal 一且下丅丙丂一丒丕 丙丌丑世不上丛丐上; //Field offset: 0x40
	internal bool 与业上丈丗世丙世丏; //Field offset: 0x48
	private IDisposable 七三丌丕与丒丙专丛; //Field offset: 0x50
	private GameController 丐丑丗丈丗丁丁不业; //Field offset: 0x58
	internal bool 丏丄东专丌东下丁与; //Field offset: 0x60
	internal bool 丙丁丅丅丁不丆三丌; //Field offset: 0x61
	internal bool 世丙丑丄丑专丟丏丂; //Field offset: 0x62
	internal bool 丛丐业七丑丏丛丐上; //Field offset: 0x63
	internal bool 丟上不万丗东丌丟东; //Field offset: 0x64
	private SceneInfo 上丗丝丈下七下丟丗; //Field offset: 0x68
	private 一且下丅丙丂一丒丕 丘三丐丁丌丌丌一七; //Field offset: 0x70
	private bool 三丆丄一丅世丏丂丑; //Field offset: 0x78
	internal bool 丅东丗七不丆丄东丈; //Field offset: 0x79
	internal bool 丛七丐丂万三丁丑业; //Field offset: 0x7A
	private float 丄一专丞一上万丑丞; //Field offset: 0x7C
	internal bool 丙不丕丌丏丅丄丌丝; //Field offset: 0x80
	internal bool 丝与万业三丏万丄丆; //Field offset: 0x81
	private float 丝七丂丅丑丞丄丗丞; //Field offset: 0x84
	private float 丄丕丞丝丐下东丘丝; //Field offset: 0x88
	private int 丌丑丂丂丘丅丂不丞; //Field offset: 0x8C
	private bool 三七丁丂丁世一丕丁; //Field offset: 0x90
	private int 不世丝丒丈丕丞丞且; //Field offset: 0x94
	private bool 丐万丅一丛丘丛一七; //Field offset: 0x98
	internal DisconnectActionType 丒下东业东东丄丁东; //Field offset: 0x9C
	private float 丗不丑且东丂丟丂世; //Field offset: 0xA0
	private bool 丗丞三丞丈丄三丞丟; //Field offset: 0xA4
	private bool 与丁不丅丏万东一七; //Field offset: 0xA5
	private string 丌三一丟东丂丑丁丆; //Field offset: 0xA8
	private bool 万丂上世丑一七丌一; //Field offset: 0xB0

	internal static event Action<Boolean> 下丗上下三丅丆专一
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal bool 丒丒丟下丝丙上上丆
	{
		internal get { } //Length: 64
	}

	internal bool 丟丆丄世三丄丒丛丒
	{
		internal get { } //Length: 93
	}

	private static InGameConnection() { }

	public InGameConnection() { }

	public void AfterInitialization() { }

	public void Awake() { }

	public void Initialize() { }

	public void OnCancelButtonClick() { }

	public void OnCancelButtonClick(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void OnConnectedToMaster() { }

	private void OnConnectionFail(int 世三专丘万下丕丝世) { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	private void OnFailedToConnectToPhoton(int 七丅专丝丞丐丂东丌) { }

	private void OnJoinedRoom() { }

	private void OnLeftRoom() { }

	private void OnPhotonJoinRoomFailed(bool 东一七丐丘丌且丂丙 = false) { }

	private void OnPhotonPlayerPropertiesChanged(Object[] 丗丁一丞丞丒丐上且) { }

	private void Update() { }

	[IteratorStateMachine(typeof(丐上世七丕上不三丆))]
	private IEnumerator 七且东丐丞业丞丁丙() { }

	private void 丄丐七丒业丈东一丑() { }

	internal void 丄丟世丅丙丙一丄丌(string 世三专丘万下丕丝世) { }

	internal void 丅丅与丑三与东丝丅() { }

	[CompilerGenerated]
	internal static void 丅万丅丑丐丗下不东(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	private void 丆丕丐世丑丅上下丗(float 丄且丙丐上丞丅且丅) { }

	internal void 万丕专丅上不一丗丑() { }

	private bool 万世丆丂丑丆业下七() { }

	private void 上丗丄一与丘三丏丏(string 丞丟丘丂丆上丂丏丏) { }

	private void 下万万七丟丕丌丞业() { }

	private void 不丁丕且丄丆丁丘万() { }

	private void 不丌丑且三世丘与丁() { }

	private void 与丂丘东丑丑三丟丝() { }

	private void 丏丄丆东且丏世丛且(string 丁业丞万丌丄丘丕上) { }

	private void 丏三丝丈专且丂世丕(float 丄且丙丐上丞丅且丅) { }

	internal void 丒上丗丕丙与丈丒业() { }

	internal bool 丒丐丅丈下三业丗丒(bool 下专丁丈东丝丆丑丄 = false) { }

	private void 丒丐丐不丒且丑不下() { }

	internal bool 丒丑丑丑七三与七下() { }

	private void 丒丞三一丑丌与丞丒() { }

	internal void 且丛专上丒丌丕丙丁(SceneInfo 丕丁丕丏丒丏下业丒) { }

	internal void 且丛专上丒丌丕丙丁(SceneInfo 丕丁丕丏丒丏下业丒, 一且下丅丙丂一丒丕 上业不丝丕丕丗世丅) { }

	private void 世丑下丁上三东丟丑(bool 专丏丑三丙丌丙丙东) { }

	[CompilerGenerated]
	internal static void 丙丒世与七丁上上万(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	private bool 丝世且一丞丁万东三() { }

	private void 丝丛万丙丐且丏丂丑() { }

	internal bool 丞丄下丐丘丘丘丄丑() { }

	private void 丞与丗丈丘丐丙世丙() { }

}

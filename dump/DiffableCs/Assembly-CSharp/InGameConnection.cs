//Type is in global namespace

public class InGameConnection : MonoBehaviour
{
	internal enum DisconnectActionType
	{
		Exit = 0,
		Reconnect = 1,
		RandomGame = 2,
		SelectNewMap = 3,
		ChangeRoomMatchmaking = 4,
	}

	[CompilerGenerated]
	private sealed class 丂与丈专丐东丒丝丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InGameConnection <>4__this; //Field offset: 0x20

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
		public 丂与丈专丐东丒丝丝(int <>1__state) { }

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

	internal static string 一丏世丏丘上东三且; //Field offset: 0x0
	private static string 丗不丟丛丟丆万世丐; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<bool> 丝丐丂丏丅丏丌丑丅; //Field offset: 0x10
	internal static string 丆丂一不丙丗不丑上; //Field offset: 0x18
	public ReconnectInterface reconnectInterface; //Field offset: 0x20
	public OnlineModeController mode; //Field offset: 0x28
	public float timerShowNotConnectToRoom; //Field offset: 0x30
	internal SceneInfo 丑丞丘丟三丈丄世专; //Field offset: 0x38
	internal 上丐东丑三上丞一丐 丁丅七且下丑丞丙丅; //Field offset: 0x40
	internal bool 丐万丟专丏丗丐丛丆; //Field offset: 0x48
	private IDisposable 丑丌丑丗丈丟丘丄下; //Field offset: 0x50
	private GameController 丛丒且七与世不万丂; //Field offset: 0x58
	internal bool 丑万丐丈丗丏丂且东; //Field offset: 0x60
	internal bool 下丆丁三丗丟丗上丛; //Field offset: 0x61
	internal bool 丟丌丈世丗丝一专丒; //Field offset: 0x62
	internal bool 丕一丘丌丕丗万丙丂; //Field offset: 0x63
	internal bool 丒丝丞丟万丙三丝东; //Field offset: 0x64
	private SceneInfo 七业丅一上丗丙下丏; //Field offset: 0x68
	private 上丐东丑三上丞一丐 下一丙专丅丂不丙丞; //Field offset: 0x70
	private bool 丛世丗丅七专丒丏丆; //Field offset: 0x78
	internal bool 丕丒专业丝丌丐丝丐; //Field offset: 0x79
	internal bool 专丙丐业丈业丛丏丏; //Field offset: 0x7A
	private float 丏与丄丏业丐丐丄一; //Field offset: 0x7C
	internal bool 丘世与丘丗丕不七世; //Field offset: 0x80
	internal bool 丒丅丝上丅丁丕业下; //Field offset: 0x81
	private float 丐丄丙世专下上丞丟; //Field offset: 0x84
	private float 丐丝与丕丈丐万且丗; //Field offset: 0x88
	private int 与丅专丛丕七专丞丏; //Field offset: 0x8C
	private bool 丝丗丐七东丆不丒一; //Field offset: 0x90
	private int 世丈不丆万七业丟丌; //Field offset: 0x94
	private bool 且丌上丆丄七丘丐丏; //Field offset: 0x98
	internal DisconnectActionType 丘一七丘丐不丘丙丕; //Field offset: 0x9C
	private float 丕下丘且丅丒丒且丝; //Field offset: 0xA0
	private bool 下专丙丆三下丗上专; //Field offset: 0xA4
	private bool 万七七丏丆丑丒下丘; //Field offset: 0xA5
	private string 丟丏东丕丄业七丟丅; //Field offset: 0xA8
	private bool 丝七丟与丟丈丅丑丑; //Field offset: 0xB0

	internal static event Action<bool> 丝丐丂丏丅丏丌丑丅
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal bool 一丝丄丏七下丅世丁
	{
		 get { } //Length: 93
	}

	internal bool 丌与一丙世丛丗东世
	{
		 get { } //Length: 64
	}

	private static InGameConnection() { }

	public InGameConnection() { }

	public void AfterInitialization() { }

	public void Awake() { }

	public void Initialize() { }

	public void OnCancelButtonClick() { }

	public void OnCancelButtonClick(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	private void OnConnectedToMaster() { }

	private void OnConnectionFail(int 丞丅丞丞且丛东七丝) { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	private void OnFailedToConnectToPhoton(int 世与三丘丏丟上专业) { }

	private void OnJoinedRoom() { }

	private void OnLeftRoom() { }

	private void OnPhotonJoinRoomFailed(bool 丗与上且丒世丗东东 = false) { }

	private void OnPhotonPlayerPropertiesChanged(object[] 丛世不丅丂丗与丁专) { }

	private void Update() { }

	private void 丁丘且世东东下丙丄() { }

	private void 丁丞丒丐丂丞且且丂(float 丐业丁丞不丕且与七) { }

	private void 丅下专丛东丗丟下世() { }

	private void 万丁东世丅专丝丐丞(bool 丟丂三丏七丌丏七丘) { }

	private bool 三不丏不不丐丛丆业() { }

	internal void 上丘丌东丆一丁丗与() { }

	private void 丌丏业三丁且丘万七(float 丐业丁丞不丕且与七) { }

	private void 不七丒下丏丘东业且() { }

	private void 丑且丞丆丝万三东不() { }

	private void 丒万丗丅七七丈且丌() { }

	private void 专丈下丄丁一万丟丕() { }

	[CompilerGenerated]
	internal static void 丗丆丒七与与与丄丏(Action<bool> 丁丗世下七丒丑丏丒) { }

	private void 世且丞丟丆三丐丗七() { }

	private void 丘上东丑丁上业且一(string 丗不万丏一丄丄丛丁) { }

	internal bool 业丆万东一下与丅丅() { }

	private bool 业与丐下丁丕世丄丘() { }

	internal void 业丝丏丑万丕丐丄不(string 丞丅丞丞且丛东七丝) { }

	private void 丛一丂丕专丌一且七() { }

	internal bool 丛下丁丐丄丞三丕不(bool 丞丘上一丌三三丟万 = false) { }

	private void 丛丒不丘丟丁下与丂() { }

	internal void 丛丒丘与丙丙且丙丘() { }

	internal void 东丝丑丆专业丅丒世(SceneInfo 丑一业丅丝丏七丄丈) { }

	internal void 东丝丑丆专业丅丒世(SceneInfo 丑一业丅丝丏七丄丈, 上丐东丑三上丞一丐 丛丟丟不一丆丏业丘) { }

	[CompilerGenerated]
	internal static void 丞丈上丝丞丆万丆丈(Action<bool> 丁丗世下七丒丑丏丒) { }

	internal bool 丞丏丘七不丑不下丝() { }

	[IteratorStateMachine(typeof(丂与丈专丐东丒丝丝))]
	private IEnumerator 丞丟丞万丏丐三丙不() { }

	private void 丟丒上丛业丐丗丝且(string 丄七丏丝万万丈三且) { }

	internal void 丟丘丐业万丁三丂丟() { }

}

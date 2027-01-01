//Type is in global namespace

public class OnlineModeController : GameModeController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__44_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丒丙丕丂丅丗丌丗丙() { }

	}

	[CompilerGenerated]
	private sealed class 丞丐丐丌丈丁业丐一 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OnlineModeController <>4__this; //Field offset: 0x20
		public bool reconnect; //Field offset: 0x28
		private PlayerSavedStateListener <_playerSavedStateListner>5__2; //Field offset: 0x30
		private float <timerLoadState>5__3; //Field offset: 0x38
		private GameObject <tableNGUIPrefab>5__4; //Field offset: 0x40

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
		public 丞丐丐丌丈丁业丐一(int <>1__state) { }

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
	private static Action 世丏世世丂丄丄丝一; //Field offset: 0x0
	private static 丁丁丌且下万丈丂专 丏上丄丈丟不七丘丏; //Field offset: 0x8
	internal static string 丟丐且上丐丒丏专丟; //Field offset: 0x10
	internal static string 专万上万丆丛丛与丈; //Field offset: 0x18
	[CompilerGenerated]
	private static Action 丘丛丒万且丕下丛丑; //Field offset: 0x20
	public InGameConnection connection; //Field offset: 0x280
	internal NetworkStartTable 业不业丞专下丟丞丟; //Field offset: 0x288
	[SerializeField]
	internal TeamController teamController; //Field offset: 0x290
	public GameObject tempCam; //Field offset: 0x298
	internal GameObject 丆不丄万不一丌丑七; //Field offset: 0x2A0
	internal List<NetworkStartTable> 不七业世下三丝三丘; //Field offset: 0x2A8
	internal Dictionary<string, int> 一上丛与丏业丅丄东; //Field offset: 0x2B0
	internal Dictionary<string, int> 丂东丕丂丝万一丘上; //Field offset: 0x2B8
	internal bool 丁丘丘丛丏丐丏不丅; //Field offset: 0x2C0
	internal bool 丟业丏一丒万丞东丙; //Field offset: 0x2C1
	internal NetworkStartTableNGUIController 丁下丗下丝丅下东丆; //Field offset: 0x2C8
	internal 丁丁丌且下万丈丂专 丞丌三丟专上丈七世; //Field offset: 0x2D0
	private 丁丁丌且下万丈丂专 与上丌丞丙七下专丑; //Field offset: 0x2D8
	private 且丙丑丌不丐丝专世 丐丆专专世东东且丗; //Field offset: 0x2E0
	private 不丞丙丒东下东业且 上丆且专东丈丄东丐; //Field offset: 0x2E8
	private 专丈丙丞丒世丄专不 丞丞且万与丒丏丒万; //Field offset: 0x2F0
	protected PlayerBotsManager 丛丆世丗丝丈丛丄丛; //Field offset: 0x2F8
	public PhotonEventAgent photonEvent; //Field offset: 0x300
	private 与丕世不下丒下丕丘 丙不业丐丗东与专丙; //Field offset: 0x308
	private Action 丒丕万专丗与丝丒丄; //Field offset: 0x310
	protected bool 下丗万丈丑三丝丅专; //Field offset: 0x318
	private 丆丆丅丗丌一丌丛丆 七下丛丈丘丞丑丞世; //Field offset: 0x320
	private Coroutine 丒丝业专专丙丞丁丙; //Field offset: 0x328

	internal static event Action 世丏世世丂丄丄丝一
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public static event Action 丘丛丒万且丕下丛丑
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal 丆丆丅丗丌一丌丛丆 丆丆丅丗丌一丌丛丆
	{
		 get { } //Length: 115
	}

	internal virtual bool 下专上丈丕专不专三
	{
		 get { } //Length: 3
	}

	internal static string 丌万丐丅不上丌丁上
	{
		 get { } //Length: 137
	}

	internal virtual bool 丝丁丈万世丗丁丕丞
	{
		 get { } //Length: 3
	}

	public OnlineModeController() { }

	[CompilerGenerated]
	public static void add_onDisconnect(Action 丁丗世下七丒丑丏丒) { }

	public override void AfterInitialization() { }

	protected override void Destroy() { }

	public override void Initialize() { }

	public override void LocalEndMode(BaseConditionEndRound 丆丄丕丌丙丙七与与) { }

	private void OnConnectedToMaster() { }

	[CompilerGenerated]
	public static void remove_onDisconnect(Action 丁丗世下七丒丑丏丒) { }

	internal virtual bool 一丗上专东丟七专下(AudioSourseOnOff 下丛一世丛不七世丙) { }

	internal void 丁万丂上与一且丟丛() { }

	internal void 丂丛丞丆与一丗丝丙() { }

	internal virtual void 七丛与丟七丐丁不且(int 丐世丑丈一东丗业七) { }

	internal virtual void 丄下丐丗丆丞丂丞东() { }

	private void 丄丟丌丈不丄丞丘不() { }

	protected override void 丅不业丕丄丙业丆丕() { }

	internal override void 丆丈丗且丕一丗丙丅(bool 丒丁不一丌丆丟业丙 = false) { }

	private void 万万丗上东丞丘丈万() { }

	internal bool 万专丝不丄丐且丐七() { }

	protected virtual void 三七且与丌七专丄丏() { }

	private void 上丆万丙丂丕丅丑丟() { }

	[IteratorStateMachine(typeof(丞丐丐丌丈丁业丐一))]
	private IEnumerator 上丈丏丑丈不丄下丒(bool 丒丁不一丌丆丟业丙 = false) { }

	internal virtual bool 上上与七三万丛丈七() { }

	internal static string 上丗丙丝丕三丒专丝() { }

	internal 丆丆丅丗丌一丌丛丆 上丛一万丕丒下丈一() { }

	internal virtual bool 上丝丑丐下丌与丕丛(丁丁丌且下万丈丂专 下上丞丐专三丁三丕) { }

	internal override void 丐丞一丞丈上上丏丟() { }

	internal bool 丐丞下专丂专上东丌(bool 丒丁不一丌丆丟业丙 = false) { }

	internal bool 丑万一上丁丛丌三三() { }

	internal void 丒万七专丏三且丙不(bool 丘丝丅丁业东丒上丙) { }

	internal virtual void 丒专与万丒丐丄万丈(丁丁丌且下万丈丂专 丂丑世丂世丟丐丁丂) { }

	internal virtual bool 丒世丌丝丅丅丁一东() { }

	protected override void 专丐丛丐丐丝丟丌丑(bool 丒丁不一丌丆丟业丙) { }

	protected override void 丗丅丈一丙丐丆七丙(三丈丑一丁丂业世丅 万丁丘三丅三丛丙世) { }

	internal virtual 丁丁丌且下万丈丂专 丗丗丟东丑上与丅丏() { }

	[CompilerGenerated]
	internal static void 且万丁丕丏丞业且丝(Action 丁丗世下七丒丑丏丒) { }

	internal virtual bool 丕上世东三丈与上丆() { }

	internal override void 丕业丟丕丑丞三丘丟() { }

	internal bool 丕丝世丐丈丘上丞三(Action 丌专丕丘丂丌万丙业) { }

	internal virtual bool 丘不丅丞丈丄丄丐丆() { }

	protected virtual void 丙七丁丏七业与丕丞(Hashtable 丛与丂丒丐丝专丅业) { }

	internal virtual bool 业丏丒一丅且七丒丕() { }

	internal override void 业东丏丒丂万丛丝丆() { }

	protected override void 丛丈专丅丗丄且丕不() { }

	internal virtual void 丛业业丅世不下丟丗(AudioSourseOnOff 下丛一世丛不七世丙) { }

	internal void 丝丏世丗丒专丟万丛(int 专业丙东丑七万且丕) { }

	[CompilerGenerated]
	internal static void 丞丗丏七丛丈三与丑(Action 丁丗世下七丒丑丏丒) { }

	internal void 丞丗丏世下丏丕业东() { }

	private void 丞且业丕丂下丗七丝() { }

}

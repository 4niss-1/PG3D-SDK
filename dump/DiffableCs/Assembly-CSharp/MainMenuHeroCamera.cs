//Type is in global namespace

internal sealed class MainMenuHeroCamera : MonoBehaviour
{
	internal class FortItemsOverrideController
	{
		[世丂且丂丄丟丅丅丆]
		public string ForItem; //Field offset: 0x10
		public 丒丛丒丈丈丕丟丑业 FortSlot; //Field offset: 0x18
		public AnimatorOverrideController OverrideController; //Field offset: 0x20

		public FortItemsOverrideController() { }

	}

	internal class LobbyItemsOverrideController
	{
		[世丂且丂丄丟丅丅丆]
		public string ForItem; //Field offset: 0x10
		public AnimatorOverrideController OverrideController; //Field offset: 0x18
		public LobbyItemSlot Slot; //Field offset: 0x20

		public LobbyItemsOverrideController() { }

	}

	internal class TasksGSMoveCameraItemsOverrideController
	{
		public string ForItem; //Field offset: 0x10
		public AnimatorOverrideController OverrideController; //Field offset: 0x18

		public TasksGSMoveCameraItemsOverrideController() { }

	}

	[CompilerGenerated]
	private sealed class 七丛七且东丑丏业丆
	{
		public string taskId; //Field offset: 0x10

		public 七丛七且东丑丏业丆() { }

		internal bool 丒丘丒丄丄万下万东(TasksGSMoveCameraItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 七丞业东与丆世丗三
	{
		public 上丙丄丙丌丂世丌三 item; //Field offset: 0x10

		public 七丞业东与丆世丗三() { }

		internal bool 七下且丘丂丏丗丅丄(FortItemsOverrideController val) { }

		internal bool 且丅与丑且丑业下丌(FortItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 丅丕一下丘世下丙三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainMenuHeroCamera <>4__this; //Field offset: 0x20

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
		public 丅丕一下丘世下丙三(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 上丌丑丐丅丗丆丐丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainMenuHeroCamera <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 上丌丑丐丅丗丆丐丏(int <>1__state) { }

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

	internal enum 下丘丒业与丘丕丏东 : int
	{
		Common = 0,
		Low = 1,
		Hight = 2,
	}

	[CompilerGenerated]
	private sealed class 且专丏世丁万丂丝丏
	{
		public 丈丌丗丟万丄丐丛丗 item; //Field offset: 0x10

		public 且专丏世丁万丂丝丏() { }

		internal bool 丛丑丆丝业丗一业丗(LobbyItemsOverrideController val) { }

		internal bool 丝丛丕丕不万丙丘万(LobbyItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 丙丛与丛东丘丕丝七
	{
		public 丈丌丗丟万丄丐丛丗 item; //Field offset: 0x10

		public 丙丛与丛东丘丕丝七() { }

		internal bool 七下且丘丂丏丗丅丄(LobbyItemsOverrideController val) { }

		internal bool 且丅与丑且丑业下丌(LobbyItemsOverrideController val) { }

	}

	internal enum 业万丑下一丞且丂丂 : int
	{
		ToIdle = 0,
		ToSettings = 1,
		ToSocial = 2,
		ToLeaderboards = 3,
		ToGacha = 4,
		ToItem = 5,
		ToFort = 6,
		ToCharacterSelect = 7,
	}

	[CompilerGenerated]
	private static MainMenuHeroCamera <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x0
	private static 万丈三丝丞丄丅丝丗 不丑丛与丘丐东丆丟; //Field offset: 0x8
	private Animator 丑七下业与与与七丕; //Field offset: 0x20
	private 丕丗丝丑丌一丅丟丙<下丘丒业与丘丕丏东> 业不不丏丟且丝三丑; //Field offset: 0x28
	[SerializeField]
	private 下丘丒业与丘丕丏东 _currentCameraPreset; //Field offset: 0x30
	private FortCameraAnimator 下东业丞丙专丙丏丐; //Field offset: 0x38
	private Camera 三专丙丆万与丐不丘; //Field offset: 0x40
	private UICamera 万丗七一丄丘三三专; //Field offset: 0x48
	[CompilerGenerated]
	private bool <丙丗下丒丌丗下东不>k__BackingField; //Field offset: 0x50
	internal bool 业丆东一丗丏且丄丏; //Field offset: 0x51
	private bool 东一上与丗丈丄丛丁; //Field offset: 0x52
	[SerializeField]
	private GameObject _cameraHolder; //Field offset: 0x58
	private Coroutine 丂七七丟丑丙且专东; //Field offset: 0x60
	private bool 七丙上丝且丆上丕丑; //Field offset: 0x68
	[SerializeField]
	private List<TasksGSMoveCameraItemsOverrideController> _tasksGSMoveCameraItemsOverrideControllers; //Field offset: 0x70
	[SerializeField]
	private List<LobbyItemsOverrideController> _lobbyItemsOverrideControllers; //Field offset: 0x78
	[SerializeField]
	private List<FortItemsOverrideController> _fortItemsOverrideControllers; //Field offset: 0x80
	private Vector3 上丈一丙丙丁丂丛与; //Field offset: 0x88
	private Quaternion 上丝丂不丄与丒丗且; //Field offset: 0x94
	private float 东丟丘下丗丁丒丅一; //Field offset: 0xA4
	private float 丝丆丘专下丘丆丛业; //Field offset: 0xA8
	[Range(0, 1)]
	[SerializeField]
	private float _changePresetTime; //Field offset: 0xAC
	[Range(0, 1.5)]
	[SerializeField]
	private float _mixTimeSecs; //Field offset: 0xB0
	private float 丙丁不丄东专丐下下; //Field offset: 0xB4
	private 下丘丒业与丘丕丏东 丞丙七丌与丂丌不业; //Field offset: 0xB8
	[SerializeField]
	private Vector3 _overridePositionIncrement; //Field offset: 0xBC
	[SerializeField]
	private Vector3 _overrideRotationIncrement; //Field offset: 0xC8
	[Header("<<= Position pressets =>>")]
	[SerializeField]
	private Vector3 _lowPositionPreset; //Field offset: 0xD4
	[SerializeField]
	private Vector3 _lowRotationPreset; //Field offset: 0xE0
	[SerializeField]
	private Vector3 _hightPositionPreset; //Field offset: 0xEC
	[SerializeField]
	private Vector3 _hightRotationPreset; //Field offset: 0xF8
	private Transform 丒三丐丛丅丛丄下丂; //Field offset: 0x108
	private bool 专丆丟七丑不上与丂; //Field offset: 0x110
	private bool 丌专上世丕丗丆丄丕; //Field offset: 0x111

	private bool 丁丆不丆丘丑丘不丝
	{
		private get { } //Length: 19
	}

	private FortCameraAnimator 丂与不丑丟丘丅丛丒
	{
		private get { } //Length: 141
	}

	private Animator 丄丙且丗一不丁丙三
	{
		private get { } //Length: 141
	}

	internal static MainMenuHeroCamera 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	private Transform 丏东丒丞丒不七七与
	{
		private get { } //Length: 156
	}

	internal static 万丈三丝丞丄丅丝丗 丒丄丕七上丟一下丌
	{
		internal get { } //Length: 55
	}

	internal UICamera 丒丌丗不丑丈丟丅丘
	{
		internal get { } //Length: 176
	}

	internal Camera 丘东丗专丘专丒丂专
	{
		internal get { } //Length: 141
	}

	internal bool 丞丕业万世丗万专丘
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MainMenuHeroCamera() { }

	private void Awake() { }

	public bool CanZoomTo(上丙丄丙丌丂世丌三 丂丛且丒且丈上不东) { }

	public bool CanZoomTo(丈丌丗丟万丄丐丛丗 丂丛且丒且丈上不东) { }

	private void LateUpdate() { }

	public void MixPosition(float 不丈与三万丝丅丏丐, bool 上丗丌万一且丘丝丈) { }

	public void OnCloseMinigamesGui() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnOpenSingleModePanel() { }

	public void PlayAnimation(业万丑下一丞且丂丂 丆丈丄丄丑世丝丑丙) { }

	public void PlayCloseCharacters() { }

	public void PlayCloseGift() { }

	public void PlayCloseOptions() { }

	public void PlayFortItemZoom(FortItemGroupType 丞业丄业丅丘丕丈丌, string 丅丅丈东三丈且东世 = "") { }

	public void PlayFortSlotZoom(FortItemGroupType 丞业丄业丅丘丕丈丌) { }

	public void PlayFromItem() { }

	public void PlayLobbyItemZoom(丈丌丗丟万丄丐丛丗 丂丛且丒且丈上不东) { }

	public void PlayOpenCharacters() { }

	public void PlayOpenOptions() { }

	public void PlayOpenSocial() { }

	public void PlayShowGift() { }

	public void PlayTaskGSMoveAnimation(string 与丏丑专丑东一一丑) { }

	public void ToFort() { }

	public void ToLobby() { }

	internal bool 一丟丞丗丐丞丆丙丞() { }

	private bool 丁万丐业上上万丁丕() { }

	internal 下丘丒业与丘丕丏东 丁丏丅丁下丑上丞业() { }

	private void 丂七丝与与下丂丙丏(Camera 丏丙世丂丂丑丄丁专) { }

	private void 丂丆丂丄丌东七丒下() { }

	private void 万丈丘丛丕丞与专丘() { }

	private void 下丂丙丅七三丅丌丝() { }

	private void 不且丁丌一丕丌丑丈() { }

	private void 与且且丗专丒丞与丟(一丙丘七东丂世专丒 丙丁丝丁丐丑丛不丌) { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(MainMenuHeroCamera 丒丂丐丘丂三丅丐丕) { }

	private void 丏丏下丛丕不丄下丘() { }

	private void 丏专东丏丈七三丝丌() { }

	private void 丐与丒不丟丞上上一() { }

	private void 丑三丝专丟且上三丁(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丑丟丟且一丞丑上且() { }

	[CompilerGenerated]
	internal static MainMenuHeroCamera 专丅丈丅丗七一丕丛() { }

	private Animator 专万且丈丅下丟东三() { }

	internal UICamera 专不丆与不丈丆丌万() { }

	[IteratorStateMachine(typeof(上丌丑丐丅丗丆丐丏))]
	private IEnumerator 丗一万丒丈丂丄三丛(float 世专丏丘丌下业与丄) { }

	private void 且丅丌丁万丂与丞不(float 丁丈丂业丒丌丞丟且, out Vector3 丈万一丗丕专丌丌丑, out Quaternion 丗丈东丟七三丞丟且) { }

	internal void 且丑丁丗一丐万不丄(下丘丒业与丘丕丏东 一丁上丗不一丂不与, bool 丝万世与丙丂且丌不 = true, bool 丘丛丗丙不世专丌丂 = false) { }

	private FortCameraAnimator 且丕世下丛丒丒丛丆() { }

	[CompilerGenerated]
	internal bool 丘不三丙世丝三万业() { }

	internal static 万丈三丝丞丄丅丝丗 丘丏万丝丙丘丅丏丕() { }

	private void 丘世专丑丙丞专上下() { }

	internal Camera 丘世世且下世下丛上() { }

	[CompilerGenerated]
	private void 丛东丂三丂丁东丝丝(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丟丌丂丆丟一丌与万(bool 东世丌东丈丟丝万东) { }

	private Transform 丟且丘丌一丗丈丟七() { }

	[IteratorStateMachine(typeof(丅丕一下丘世下丙三))]
	private IEnumerator 丟东丂丆丙丞万丙且() { }

}

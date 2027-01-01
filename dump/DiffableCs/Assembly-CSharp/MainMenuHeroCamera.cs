//Type is in global namespace

internal sealed class MainMenuHeroCamera : MonoBehaviour
{
	public class FortItemsOverrideController
	{
		[业下一三三丞业世东]
		public string ForItem; //Field offset: 0x10
		public 世丁丅三丐东七丁丄 FortSlot; //Field offset: 0x18
		public AnimatorOverrideController OverrideController; //Field offset: 0x20

		public FortItemsOverrideController() { }

	}

	public class LobbyItemsOverrideController
	{
		[业下一三三丞业世东]
		public string ForItem; //Field offset: 0x10
		public AnimatorOverrideController OverrideController; //Field offset: 0x18
		public LobbyItemSlot Slot; //Field offset: 0x20

		public LobbyItemsOverrideController() { }

	}

	public class TasksGSMoveCameraItemsOverrideController
	{
		public string ForItem; //Field offset: 0x10
		public AnimatorOverrideController OverrideController; //Field offset: 0x18

		public TasksGSMoveCameraItemsOverrideController() { }

	}

	[CompilerGenerated]
	private sealed class 一专东上万丄丝丒丕 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainMenuHeroCamera <>4__this; //Field offset: 0x20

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
		public 一专东上万丄丝丒丕(int <>1__state) { }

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

	public enum 丁丟丛上丛下专七丐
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
	private sealed class 上与丕丐丝丞三丁东
	{
		public string taskId; //Field offset: 0x10

		public 上与丕丐丝丞三丁东() { }

		internal bool 丆丅七下丘丂业丘丒(TasksGSMoveCameraItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 与且丅丙丂丏丅丒业
	{
		public 业丘丕一丂万与丑下 item; //Field offset: 0x10

		public 与且丅丙丂丏丅丒业() { }

		internal bool 丛丗丙丑东丈丛业东(LobbyItemsOverrideController val) { }

		internal bool 丝万丝上丝下丘丗丗(LobbyItemsOverrideController val) { }

	}

	public enum 丗丕丏丞不丗丗与一
	{
		Common = 0,
		Low = 1,
		Hight = 2,
	}

	[CompilerGenerated]
	private sealed class 世业丞丞丏世丝丐丝
	{
		public 世丗七丟丂丒丞丒下 item; //Field offset: 0x10

		public 世业丞丞丏世丝丐丝() { }

		internal bool 丛丗丙丑东丈丛业东(FortItemsOverrideController val) { }

		internal bool 丝万丝上丝下丘丗丗(FortItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 丙七业丌丌丟丙丐丆
	{
		public 业丘丕一丂万与丑下 item; //Field offset: 0x10

		public 丙七业丌丌丟丙丐丆() { }

		internal bool 且丗丏世丝丗一丅丕(LobbyItemsOverrideController val) { }

		internal bool 丛不丒丂专丛丞且丘(LobbyItemsOverrideController val) { }

	}

	[CompilerGenerated]
	private sealed class 东丝丞丙东下与丄七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainMenuHeroCamera <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 东丝丞丙东下与丄七(int <>1__state) { }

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
	private static MainMenuHeroCamera <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x0
	private static 丛丙东丆丙丄丄丝丐 丄丄丁丘丆一丑丐丘; //Field offset: 0x8
	private Animator 不一业一丂丂丐丁丟; //Field offset: 0x20
	private 丐丒丏与丁与不且丟<丗丕丏丞不丗丗与一> 丗业丒下丞不丄丒一; //Field offset: 0x28
	[SerializeField]
	private 丗丕丏丞不丗丗与一 _currentCameraPreset; //Field offset: 0x30
	private FortCameraAnimator 不丐丙丕丌七丈上丒; //Field offset: 0x38
	private Camera 丒丕丞丙与丝丏丌三; //Field offset: 0x40
	private UICamera 丂业丌丞东三丟不万; //Field offset: 0x48
	[CompilerGenerated]
	private bool <丙丆丒丝丘世丅丂丑>k__BackingField; //Field offset: 0x50
	internal bool 业丕万丟丂丂下且不; //Field offset: 0x51
	private bool 丘丟一丝东不丘丂丈; //Field offset: 0x52
	[SerializeField]
	private GameObject _cameraHolder; //Field offset: 0x58
	private Coroutine 业丟丐世一丅万下丈; //Field offset: 0x60
	private bool 丙万丈上丟专丞丐业; //Field offset: 0x68
	[SerializeField]
	private List<TasksGSMoveCameraItemsOverrideController> _tasksGSMoveCameraItemsOverrideControllers; //Field offset: 0x70
	[SerializeField]
	private List<LobbyItemsOverrideController> _lobbyItemsOverrideControllers; //Field offset: 0x78
	[SerializeField]
	private List<FortItemsOverrideController> _fortItemsOverrideControllers; //Field offset: 0x80
	private Vector3 业丏丙丗东丆东丄丄; //Field offset: 0x88
	private Quaternion 丐丐不丏丏丏业一下; //Field offset: 0x94
	private float 丅丘三七丑丟与不丗; //Field offset: 0xA4
	private float 丙丟丟丛万业丑丕三; //Field offset: 0xA8
	[Range(0, 1)]
	[SerializeField]
	private float _changePresetTime; //Field offset: 0xAC
	[Range(0, 1.5)]
	[SerializeField]
	private float _mixTimeSecs; //Field offset: 0xB0
	private float 与专丌世一丕丘一万; //Field offset: 0xB4
	private 丗丕丏丞不丗丗与一 丞丕丆丙东且丄丑业; //Field offset: 0xB8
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
	private Transform 丂丂丆丝与与丏一丕; //Field offset: 0x108
	private bool 业丟丁丕上且与七七; //Field offset: 0x110
	private bool 丞三丘丝丆丘丅丘万; //Field offset: 0x111

	private bool 丂东丏万丞与丈世丅
	{
		 get { } //Length: 19
	}

	private Transform 丅丞丙丟七丁东丙与
	{
		 get { } //Length: 156
	}

	internal bool 不丈专丙专万丄丄与
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal UICamera 专丝丁且丄丑不且丕
	{
		 get { } //Length: 176
	}

	private Animator 丕丄丟丒与丒丑不丕
	{
		 get { } //Length: 141
	}

	private FortCameraAnimator 丛丑丟专丕七丈丏丞
	{
		 get { } //Length: 141
	}

	internal Camera 东丝且丄万丈万且丙
	{
		 get { } //Length: 141
	}

	internal static 丛丙东丆丙丄丄丝丐 丝丄丙业丗丟万与三
	{
		 get { } //Length: 55
	}

	internal static MainMenuHeroCamera 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public MainMenuHeroCamera() { }

	private void Awake() { }

	public bool CanZoomTo(世丗七丟丂丒丞丒下 丂一丈七丈丂且丂丑) { }

	public bool CanZoomTo(业丘丕一丂万与丑下 丂一丈七丈丂且丂丑) { }

	private void LateUpdate() { }

	public void MixPosition(float 丁丕丐七丑丁丆丞东, bool 丞丈专与专丄下一万) { }

	public void OnCloseMinigamesGui() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnOpenSingleModePanel() { }

	public void PlayAnimation(丁丟丛上丛下专七丐 丙丒且丙世与丑丅丌) { }

	public void PlayCloseCharacters() { }

	public void PlayCloseGift() { }

	public void PlayCloseOptions() { }

	public void PlayFortItemZoom(FortItemGroupType 丘东丆丐丐与三业丗, string 丘专丙丟丌下丝丈丂 = "") { }

	public void PlayFortSlotZoom(FortItemGroupType 丘东丆丐丐与三业丗) { }

	public void PlayFromItem() { }

	public void PlayLobbyItemZoom(业丘丕一丂万与丑下 丂一丈七丈丂且丂丑) { }

	public void PlayOpenCharacters() { }

	public void PlayOpenOptions() { }

	public void PlayOpenSocial() { }

	public void PlayShowGift() { }

	public void PlayTaskGSMoveAnimation(string 丁下七世丑三下一业) { }

	public void ToFort() { }

	public void ToLobby() { }

	private void 丁丘丄与丂丏业三世(bool 丁丗世下七丒丑丏丒) { }

	internal 丗丕丏丞不丗丗与一 七不七不丟七专丝丝() { }

	private void 丄丅丑丒丝世下丏丌() { }

	[CompilerGenerated]
	private void 丄东万丒上丝丁下丞(bool 丁丗世下七丒丑丏丒) { }

	private Animator 丄丞丄丈丕丕丂丞不() { }

	private void 丆丏丌专东丐丏业丂() { }

	private void 万丄三丅且与丛丗丑() { }

	private void 丈丏丈一丛丁丙且一() { }

	[CompilerGenerated]
	internal bool 上一丘丗万丐东丐丌() { }

	private void 上丁丕世三七丐丆丘(丈专丄丘业丈丌世世 丂丈七丛万与丙丒与) { }

	internal Camera 上丑世丅不丛丗不丒() { }

	private void 不丌专丟上丛上专丙(Camera 东丟丘下丞丛业丂丟) { }

	[IteratorStateMachine(typeof(一专东上万丄丝丒丕))]
	private IEnumerator 与世一且万一丁丝丛() { }

	[CompilerGenerated]
	internal static MainMenuHeroCamera 与丟丏丏丌丛丟专丝() { }

	private bool 丏丌下三丗丛上丙世() { }

	internal bool 丑下世上丟丒丑且丟() { }

	[CompilerGenerated]
	private static void 丑下丟东丌丟丕丝丑(MainMenuHeroCamera 丁丗世下七丒丑丏丒) { }

	private void 丗丂丈丞三丕丘丄丐() { }

	private void 丕丄下一丟丅丒丂世() { }

	internal UICamera 丕丅丂丅丝丝丁世丁() { }

	private void 世丏世且丝世丝丑丑() { }

	private void 丘专丄业丛丈丁上丐() { }

	private FortCameraAnimator 丙七专一丑丘世一丒() { }

	internal static 丛丙东丆丙丄丄丝丐 业丑上丛丕丁丌丙丑() { }

	private void 丛与丂丛专三东丕三(float 丅世下丆丂丂丅丘丈, out Vector3 一一丛与丝丝丅丞丏, out Quaternion 不专且丕三丏丏丟专) { }

	[IteratorStateMachine(typeof(东丝丞丙东下与丄七))]
	private IEnumerator 丝丌上丌且一丂业万(float 东丄三丑丁丁丌丏丙) { }

	private void 丝丕三丕丘丘丁丐丟() { }

	private void 丞丐丂丄丟七下丁且(bool 万上专东丝上下丐丆) { }

	internal void 丞丕丏世丌丗一不丟(丗丕丏丞不丗丗与一 丆东一丆业三三七丒, bool 丘丒七丁丑丈三一下 = true, bool 与丒丏丝且丏一不专 = false) { }

	private Transform 丟业丟丟三东且丆下() { }

}

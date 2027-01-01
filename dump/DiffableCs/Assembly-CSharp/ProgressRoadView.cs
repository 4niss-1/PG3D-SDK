//Type is in global namespace

internal sealed class ProgressRoadView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丒丞丏丆下七丘万业, bool> <>9__86_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丐丗丄丘丂万丙丄且(丒丞丏丆下七丘万业 x) { }

	}

	[CompilerGenerated]
	private sealed class 三且世下不专丈业一 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ProgressRoadView <>4__this; //Field offset: 0x20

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
		public 三且世下不专丈业一(int <>1__state) { }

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
	private sealed class 丐丂世一丂丑万丘东
	{
		public int indexOfCurrentPointData; //Field offset: 0x10

		public 丐丂世一丂丑万丘东() { }

		internal bool 丘丕一东丏业一丕下(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 东丑丟七丕丝丅丛东
	{
		public int currentPointIndex; //Field offset: 0x10

		public 东丑丟七丕丝丅丛东() { }

		internal bool 丏业丗丒一丅丂丒业(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private static ProgressRoadView <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x0
	private static bool 丁专且丏丁丄一丙丕; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 上丛丆丞丟丕七丞不; //Field offset: 0x10
	[CompilerGenerated]
	private Action 业丙丂丂丗丁丛不万; //Field offset: 0x50
	public UIPanel mainPanel; //Field offset: 0x58
	public UIPanel sizePanel; //Field offset: 0x60
	[SerializeField]
	private EndlessScrollDynamic _roadScroll; //Field offset: 0x68
	[SerializeField]
	private ScrollViewHelper _scrollHelper; //Field offset: 0x70
	[SerializeField]
	private ProgressRoadPointInfoView pointInfoView; //Field offset: 0x78
	[SerializeField]
	private ProgressRoadLevelUpView levelUpView; //Field offset: 0x80
	[SerializeField]
	private ProgressRoadXpView xpView; //Field offset: 0x88
	[SerializeField]
	private ProgressRoadFloatingView _floatingView; //Field offset: 0x90
	[SerializeField]
	internal SimpleBunner veteranHintPanel; //Field offset: 0x98
	[SerializeField]
	private float barFillSpeed; //Field offset: 0xA0
	[SerializeField]
	private float startAnimationsDelay; //Field offset: 0xA4
	[SerializeField]
	private float animationSpeedMultiplier; //Field offset: 0xA8
	[SerializeField]
	private int animationSpeedThreshold; //Field offset: 0xAC
	[SerializeField]
	private GameObject _leftNavigateContainer; //Field offset: 0xB0
	[SerializeField]
	private GameObject _rightNavigateContainer; //Field offset: 0xB8
	[SerializeField]
	private GameObject _buttonToVeteranChestContainer; //Field offset: 0xC0
	public int _targetedProgress_DEBUG; //Field offset: 0xC8
	private int 丏丁丂不丆丗丆丏丄; //Field offset: 0xCC
	private int 三一三丅丈丄丘三东; //Field offset: 0xD0
	private int 丒世丅丅丛不丛世丛; //Field offset: 0xD4
	private bool 专丁丗丒与一丙丞三; //Field offset: 0xD8
	private ProgressRoadPointView 丘与七七丘丂丛丟下; //Field offset: 0xE0
	[SerializeField]
	private PGPlaySound showRewardsSound; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> enableOnAnimation; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> disableOnAnimation; //Field offset: 0xF8
	[SerializeField]
	private GameObject backButton; //Field offset: 0x100
	[SerializeField]
	private GameObject continueButton; //Field offset: 0x108
	[SerializeField]
	public List<UIRect> rectsToUpdate; //Field offset: 0x110
	[SerializeField]
	private GameObject tpGo; //Field offset: 0x118
	private bool 且七且丗丝七且下与; //Field offset: 0x120
	private int 丈丘丙丒不下不丒丅; //Field offset: 0x124
	private int 丐一七丒丑丞不上一; //Field offset: 0x128
	private IDisposable 丁丌丗业丕丄东万丟; //Field offset: 0x130
	private Coroutine 七丆不七世丞世世丘; //Field offset: 0x138
	private List<丒丞丏丆下七丘万业> 上丘下丅丒丐丙业丝; //Field offset: 0x140
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x148
	[SerializeField]
	private UIPanel scrollPanel; //Field offset: 0x150
	private float 丐丆丒下与丏丌东丈; //Field offset: 0x158
	private float 三丂丁丈不丁万丌万; //Field offset: 0x15C
	private float 丘一丄上丏丗专丝世; //Field offset: 0x160
	[SerializeField]
	private AudioListener audioListener; //Field offset: 0x168

	internal static event Action 上丛丆丞丟丕七丞不
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	internal event Action 业丙丂丂丗丁丛不万
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public static bool 丁丒丑丄业七丅丅丝
	{
		 get { } //Length: 55
	}

	public int 丄丈上三丐业丏丕丕
	{
		 get { } //Length: 7
	}

	public bool 丆下丁丌七丏丒上丌
	{
		 get { } //Length: 8
	}

	public int 丈丕丝丏三丁丞七丙
	{
		 get { } //Length: 7
	}

	public int 不七不上丄丐专世丕
	{
		 get { } //Length: 7
	}

	public int 丒丄三且丌丂丞且三
	{
		 get { } //Length: 290
	}

	public int 丗与上三三丛一与与
	{
		 get { } //Length: 13
	}

	private ProgressRoadPointView 且丑专丐丙专且丑丛
	{
		 get { } //Length: 8
	}

	internal static ProgressRoadView 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public ProgressRoadView() { }

	private void Awake() { }

	public int get_AddedProgress() { }

	public int get_AnimatedProgress() { }

	public bool get_AnimationInProgress() { }

	public int get_CurrentViewProgress() { }

	public int get_InitialViewProgress() { }

	public static bool get_IsActive() { }

	public int get_TargetedViewProgress() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ScrollToCurrentPoint() { }

	public void ShowLevelUpInfo(丒丞丏丆下七丘万业 丁东丆丄下业丐丏不) { }

	public void ShowPointInfo(List<丒丞丏丆下七丘万业> 丁东丆丄下业丐丏不) { }

	public void ShowPointInfo(丒丞丏丆下七丘万业 丟业与丈丂万七且丌) { }

	public void U_Back() { }

	public void U_OpenVeteranChest() { }

	public void UpdateRects() { }

	[CompilerGenerated]
	internal static void 一丅丙世丂丘丄上丏(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丁丘业丒一业丘上三(Action 丁丗世下七丒丑丏丒) { }

	private void 丁丛丟上万丙丛专丝(ProgressRoadPointView 丏万东丌丟丌业与且) { }

	private void 丂丗世不世丑丟丈上() { }

	private void 七丆不丂丅下七丝丛() { }

	[IteratorStateMachine(typeof(三且世下不专丈业一))]
	private IEnumerator 七丕万丞丒丕七丛专() { }

	private void 丅上丆与与丞世丌丙(bool 丁丒与丏七七丛下丝) { }

	internal void 丅丞与业世七丂万丂(int 世一专七专丞丅丟丗, int 丐丛业业上东丅丞丏) { }

	private void 丆一专丝丒丗丄世一() { }

	private void 万与丘丄丂世与丌七() { }

	private void 三三东七丏万丈七不() { }

	[CompilerGenerated]
	internal static void 三专丟且丟丑业一丌(Action 丁丗世下七丒丑丏丒) { }

	private int 上丝丌不丆丗丒上与() { }

	private void 丌东东丞丁丕业与丆() { }

	private ProgressRoadPointView 不丐不七丌上丏丈丈() { }

	private void 与丗且丅不丌丘丛万() { }

	private void 与丗丕丘丝三丝且丙() { }

	[CompilerGenerated]
	internal static ProgressRoadView 与丟丏丏丌丛丟专丝() { }

	private bool 丏丅与丌不东丑丈丕(int 丒丐丑万丝丗七丕丑) { }

	private void 丏下业丐一上世下丘(EndlessScrollCellDynamic 世丘丂且丄丗一七世) { }

	[CompilerGenerated]
	private static void 丑下丟东丌丟丕丝丑(ProgressRoadView 丁丗世下七丒丑丏丒) { }

	private bool 专丐三丘丟丙丑不世(int 丒丐丑万丝丗七丕丑) { }

	private void 专丐丌丌丙丌丗且世() { }

	[CompilerGenerated]
	internal void 丗七丅丄丗丕且东一(Action 丁丗世下七丒丑丏丒) { }

	private void 且上与丕丟一丈丑丞() { }

	private Transform 且丐丐万丞丙丌三丅(int 丝丄丟丂一东不东丅) { }

	private ProgressRoadPointView 且丕世丄丗下丌专丂() { }

	private ProgressRoadPointView 丛丒专丛丁不丝专东() { }

	private void 丛丛不且丅丛丂业下() { }

	private void 丛丟下三丒丕丝七一(bool 丁丒与丏七七丛下丝) { }

	private Transform 东丈东丄丑一丑专丐() { }

	private void 丞丄丛丈丒丐丙下丁() { }

	private void 丟丕不丈上丌丆丄一() { }

}

//Type is in global namespace

internal sealed class ProgressRoadView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丅丑丞与丁下丑丝丞, Boolean> <>9__86_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丝丅丐丟上丞专一丄(丅丑丞与丁下丑丝丞 x) { }

	}

	[CompilerGenerated]
	private sealed class 七东丕丅专丐丁丒丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ProgressRoadView <>4__this; //Field offset: 0x20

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
		public 七东丕丅专丐丁丒丝(int <>1__state) { }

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
	private sealed class 丘不与丂丏丝丄丑与
	{
		public int currentPointIndex; //Field offset: 0x10

		public 丘不与丂丏丝丄丑与() { }

		internal bool 丅丄丗东万世丘丟三(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private sealed class 丞世丐丒且东丕丝丏
	{
		public int indexOfCurrentPointData; //Field offset: 0x10

		public 丞世丐丒且东丕丝丏() { }

		internal bool 丝丗三万专丄七丟丘(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private static ProgressRoadView <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x0
	private static bool 丑万上下七丌丏丟世; //Field offset: 0x8
	[CompilerGenerated]
	private static Action 丗丐丒丂专丘不丞丅; //Field offset: 0x10
	[CompilerGenerated]
	private Action 丕丟丆丈丐丝丆丛丙; //Field offset: 0x50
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
	private int 不丌丙丝丝丈一丞丏; //Field offset: 0xCC
	private int 丅丗丄不与七专丕世; //Field offset: 0xD0
	private int 丈丆丌七一业下不丌; //Field offset: 0xD4
	private bool 丆丆丕七丅丞丙与下; //Field offset: 0xD8
	private ProgressRoadPointView 丑丑丈万丝不丒上下; //Field offset: 0xE0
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
	private bool 丘丒丕丙丄七丒七丑; //Field offset: 0x120
	private int 业专丆丐丞丄丐丕丅; //Field offset: 0x124
	private int 丘丁丂一丕上丐丐丟; //Field offset: 0x128
	private IDisposable 业丝专丟不丙丑上七; //Field offset: 0x130
	private Coroutine 七与万丈丁上与上且; //Field offset: 0x138
	private List<丅丑丞与丁下丑丝丞> 东丟丞丘丐丕丛丕一; //Field offset: 0x140
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x148
	[SerializeField]
	private UIPanel scrollPanel; //Field offset: 0x150
	private float 丕丙丑一丐业丝丗专; //Field offset: 0x158
	private float 丟三丆丁世丑七丌且; //Field offset: 0x15C
	private float 上丟专丞丕丆丂一万; //Field offset: 0x160
	[SerializeField]
	private AudioListener audioListener; //Field offset: 0x168

	internal static event Action 丗丐丒丂专丘不丞丅
	{
		[CompilerGenerated]
		internal add { } //Length: 184
		[CompilerGenerated]
		internal remove { } //Length: 184
	}

	internal event Action 丕丟丆丈丐丝丆丛丙
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public static bool 丁丏七世丑丝一丕七
	{
		 get { } //Length: 55
	}

	public int 丂丈一上丘七丑丕丕
	{
		 get { } //Length: 290
	}

	private ProgressRoadPointView 三丕丟世丙七世七且
	{
		private get { } //Length: 8
	}

	internal static ProgressRoadView 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public int 丌世丒丌丐东万七且
	{
		 get { } //Length: 7
	}

	public int 丏专丞丟世丌丆丈丑
	{
		 get { } //Length: 13
	}

	public bool 丑专丒丝东丈下丞业
	{
		 get { } //Length: 8
	}

	public int 世丙三不丛丏且且专
	{
		 get { } //Length: 7
	}

	public int 丘丗丅东专丌丌丘丞
	{
		 get { } //Length: 7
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

	public void ShowLevelUpInfo(丅丑丞与丁下丑丝丞 丏丑业丆世丑丘丁丆) { }

	public void ShowPointInfo(List<丅丑丞与丁下丑丝丞> 丏丑业丆世丑丘丁丆) { }

	public void ShowPointInfo(丅丑丞与丁下丑丝丞 上丅丞世丁丒丕丆丒) { }

	public void U_Back() { }

	public void U_OpenVeteranChest() { }

	public void UpdateRects() { }

	private ProgressRoadPointView 丁丆上丌丝丈丈三下() { }

	[CompilerGenerated]
	internal static void 七丐丘丑丄专世丙丄(Action 丒丂丐丘丂三丅丐丕) { }

	private void 七丒丗下丁丘丑丄下() { }

	private Transform 丄丗丌丂下丈丛丝且() { }

	[CompilerGenerated]
	internal void 丅一万三专丂业七丂(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丅丏不丁上东丝丏丛() { }

	private void 万一丆丑丏丄与丟丗(ProgressRoadPointView 丂丟七东丐丄丐丐丗) { }

	private void 万专一丞与丕丗三丆(EndlessScrollCellDynamic 世上丑丅丛七丏七丂) { }

	private void 丈丑丘丂且专世丐万() { }

	private void 三丂丒丂与丒丝丆丐() { }

	private void 上不丈丆丑丈丕丆东() { }

	private Transform 上丏丅丐业东丝业一(int 且丝丐丁丈丟一丅丒) { }

	private bool 下丒丛丆丕业丒丗丕(int 丄三东丂丘丅丅丄一) { }

	[CompilerGenerated]
	internal void 丌下东专下丕丌一一(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丌业业不丙丞丏丞丌() { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(ProgressRoadView 丒丂丐丘丂三丅丐丕) { }

	private void 丐与丅丅丗万丅丝与() { }

	private void 丑东丅且丐丆上下丂() { }

	private void 丒丁丏业丘且专丗丆(bool 丙丆万一丁且丕丆丌) { }

	[IteratorStateMachine(typeof(七东丕丅专丐丁丒丝))]
	private IEnumerator 丒丘上且丕丒万丛东() { }

	private ProgressRoadPointView 丒丙丛不丑七下丒丒() { }

	private void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	internal static ProgressRoadView 专丅丈丅丗七一丕丛() { }

	private int 丕专七专丞丒丝丈东() { }

	private void 丕丟业世丛丁丈丛专() { }

	private void 世且丘一丁丘丘丟丝(bool 丙丆万一丁且丕丆丌) { }

	internal void 丘丅业丅不丑丟丗丟(int 丐丈上东丁一丗丒丛, int 丞万丒丕丈丛丟上世) { }

	private bool 丛丆丈下丝丂东下且(int 丄三东丂丘丅丅丄一) { }

	private void 丛丆丝丐丞丝丛丝丞() { }

	[CompilerGenerated]
	internal static void 东专丙丐三丛丄业不(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丞丂丙丞丄丁业丐下() { }

	private void 丞世业与且丌业丙世() { }

	private ProgressRoadPointView 丟丁丅业丌且丑丒与() { }

}

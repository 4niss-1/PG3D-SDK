//Type is in global namespace

internal sealed class PopUpWeaponWindow : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<PopUpOneItemUI> <>9__44_0; //Field offset: 0x8
		public static Comparison<丐专且世专丗不丅三> <>9__51_0; //Field offset: 0x10
		public static Comparison<丐专且世专丗不丅三> <>9__51_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 三丗且丟一丘丁专丕(丐专且世专丗不丅三 w1, 丐专且世专丗不丅三 w2) { }

		internal int 丒丂丝三丁丂东世丐(丐专且世专丗不丅三 w1, 丐专且世专丗不丅三 w2) { }

		internal void 丙丕业丁丝七不丐与(PopUpOneItemUI value) { }

	}

	[CompilerGenerated]
	private sealed class 丅下专丏专不丐丏丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PopUpWeaponWindow <>4__this; //Field offset: 0x20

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
		public 丅下专丏专不丐丏丂(int <>1__state) { }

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
	private sealed class 丌丝丁丝丒东丛不上
	{
		public 丐专且世专丗不丅三 pickUpWeapon; //Field offset: 0x10

		public 丌丝丁丝丒东丛不上() { }

		internal bool 丏东不丝三丒世丒丒(丐专且世专丗不丅三 x) { }

	}

	[CompilerGenerated]
	private sealed class 不丝三万业丞丁丁丄
	{
		public 丐专且世专丗不丅三 pickUpWeapon; //Field offset: 0x10

		public 不丝三万业丞丁丁丄() { }

		internal bool 丒业丁丅上丅丌丛丆(丐专且世专丗不丅三 x) { }

	}

	[CompilerGenerated]
	private sealed class 且丄不业丒丏与丘下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PopUpWeaponWindow <>4__this; //Field offset: 0x20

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
		public 且丄不业丒丏与丘下(int <>1__state) { }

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

	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x50
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x58
	[SerializeField]
	private GameObject popUpObject; //Field offset: 0x60
	[SerializeField]
	private List<丐专且世专丗不丅三> currentItemBonuses; //Field offset: 0x68
	[SerializeField]
	private GameObject itemsListGameObject; //Field offset: 0x70
	[SerializeField]
	private WidgetLayout oneItemUiWidgetLayout; //Field offset: 0x78
	[SerializeField]
	private UIPanel panel; //Field offset: 0x80
	[SerializeField]
	private List<PopUpOneItemUI> oneItemUiList; //Field offset: 0x88
	[SerializeField]
	private GameObject bgCollider; //Field offset: 0x90
	[SerializeField]
	private GameObject headerWeapons; //Field offset: 0x98
	[SerializeField]
	private GameObject headerGadgets; //Field offset: 0xA0
	[SerializeField]
	private GameObject headerConsumables; //Field offset: 0xA8
	private List<PopUpOneItemUI> 不丒上业丝丈不丛下; //Field offset: 0xB0
	private List<PopUpOneItemUI> 丂且下丅丐丗丟丄丙; //Field offset: 0xB8
	private List<PopUpOneItemUI> 东专丄丄万丗业且丙; //Field offset: 0xC0
	[SerializeField]
	private GameObject itemCategoryHeaderTemplate; //Field offset: 0xC8
	[SerializeField]
	private GameObject itemStackWeaponTemplate; //Field offset: 0xD0
	[SerializeField]
	private GameObject itemStackGadgetTemplate; //Field offset: 0xD8
	[SerializeField]
	private GameObject itemStackConsumableTemplate; //Field offset: 0xE0
	private bool 丑丙丅专丒丆丅上丘; //Field offset: 0xE8
	[SerializeField]
	internal TouchButton openCloseTouchButton; //Field offset: 0xF0
	[SerializeField]
	private GameObject openWeaponIcon; //Field offset: 0xF8
	[SerializeField]
	private GameObject closeWeaponIcon; //Field offset: 0x100
	[SerializeField]
	private GameObject notificationWeaponCountObject; //Field offset: 0x108
	[SerializeField]
	private UILabel weaponCountLabel; //Field offset: 0x110
	[SerializeField]
	private TweenAlpha tweenAlphaForPanel; //Field offset: 0x118
	[SerializeField]
	private GamepadTipView gamepadTip; //Field offset: 0x120
	private bool 丟业丘丛丟上丕丟丐; //Field offset: 0x128
	private bool 三丟丟丑丟世丝丘丂; //Field offset: 0x129
	[SerializeField]
	private GameObject tweenPlayerOnLootNearby; //Field offset: 0x130
	private int 万丗下丆丙丂丟丛世; //Field offset: 0x138
	private bool 专不丐万一上丟世丟; //Field offset: 0x13C
	private bool 丞世与世万与丗丝七; //Field offset: 0x13D
	[SerializeField]
	private Dictionary<int, float> timeTouch; //Field offset: 0x140
	[SerializeField]
	private float deltaTouchTime; //Field offset: 0x148
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x150

	internal bool 丄丅东且万丝丆丑丞
	{
		 get { } //Length: 53
	}

	public PopUpWeaponWindow() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	private void 丁不三专丙丄丆丗丗(丈丆丈丂且丟丘丆三 丂丈丙丞丌专丏一丌, 丞下与上丞丗丞丙业 丟丝丛上丑不丛丒业) { }

	private void 丁丙且丐丗丐不七丙() { }

	internal void 丂丌万丌丘下丁丁丕() { }

	private void 七丐七上丄丂丏上丈() { }

	private void 七丙丄上丄丆丕丂丘() { }

	internal void 丄丌一丄丞丘七丛一(丐专且世专丗不丅三 丝丁丐万专丕丙丁不, bool 七专七丈丒世世且丆 = false) { }

	internal bool 丅丞丐丂丕丆丏丟丂() { }

	private bool 丆丌上丑丟丂三丝丈() { }

	private void 上丁丛丛丈丘丛丈丄() { }

	[IteratorStateMachine(typeof(丅下专丏专不丐丏丂))]
	private IEnumerator 上丙不专丝丁三丂丆() { }

	internal void 与丆下丒丛丗丈丛丈() { }

	internal void 丑丘丁三丕丏与丟东() { }

	private bool 丒万丏丆丘丟丂丂下() { }

	private static int 专且东且丘专业丂丕() { }

	private void 丗丒丁丛丗丝专丕上() { }

	private void 且专业与丅丛丆丈丄() { }

	internal bool 丕丁上且三丈丞丛丏(丐专且世专丗不丅三 丝丁丐万专丕丙丁不) { }

	private void 丙丞下专丗丏丁丒东(丐专且世专丗不丅三 业丌一丝丒丝业且丏) { }

	private void 业丌丈丞丕丙丟世且() { }

	private void 业丌丈丞丕丙丟世且(丝丕丆丐丅丁与丕丕 三丗丞万丗且丟丝不) { }

	private void 业专且丒丙且丄丄丑() { }

	private void 丛丟丐下丂下专丞丙() { }

	private void 东丙丏丈丒丒丄丑下() { }

	[IteratorStateMachine(typeof(且丄不业丒丏与丘下))]
	private IEnumerator 丝丅丄不东上丟万丅() { }

	private void 丞上丝专三丂丕丄丐(bool 丑丆业丈丌丝丕一丌) { }

	internal bool 丟不丕万丅丅丞专丐(Vector2 丒丂丏丒丘专下专丈) { }

}

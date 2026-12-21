//Type is in global namespace

internal sealed class PopUpWeaponWindow : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<PopUpOneItemUI> <>9__44_0; //Field offset: 0x8
		public static Comparison<且丗万世丙且丛七丞> <>9__51_0; //Field offset: 0x10
		public static Comparison<且丗万世丙且丛七丞> <>9__51_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 下丐丈丒七下与世丛(且丗万世丙且丛七丞 w1, 且丗万世丙且丛七丞 w2) { }

		internal void 世丕上丗丘丆丛业丟(PopUpOneItemUI value) { }

		internal int 丝丒丑丝丛且丞丂丒(且丗万世丙且丛七丞 w1, 且丗万世丙且丛七丞 w2) { }

	}

	[CompilerGenerated]
	private sealed class 三丅丕上丗丁七东丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PopUpWeaponWindow <>4__this; //Field offset: 0x20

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
		public 三丅丕上丗丁七东丞(int <>1__state) { }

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
	private sealed class 丌业丏丅丗丐丁丄三
	{
		public 且丗万世丙且丛七丞 pickUpWeapon; //Field offset: 0x10

		public 丌业丏丅丗丐丁丄三() { }

		internal bool 丂三丛丛丁万丁且三(且丗万世丙且丛七丞 x) { }

	}

	[CompilerGenerated]
	private sealed class 丒丆丄丛丕与专丝丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PopUpWeaponWindow <>4__this; //Field offset: 0x20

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
		public 丒丆丄丛丕与专丝丌(int <>1__state) { }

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
	private sealed class 丞与丄丄丐丏丒世丅
	{
		public 且丗万世丙且丛七丞 pickUpWeapon; //Field offset: 0x10

		public 丞与丄丄丐丏丒世丅() { }

		internal bool 丘与一丏三丝世丒且(且丗万世丙且丛七丞 x) { }

	}

	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x50
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x58
	[SerializeField]
	private GameObject popUpObject; //Field offset: 0x60
	[SerializeField]
	private List<且丗万世丙且丛七丞> currentItemBonuses; //Field offset: 0x68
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
	private List<PopUpOneItemUI> 丈丏丕丘丆丆丌丂不; //Field offset: 0xB0
	private List<PopUpOneItemUI> 丁丄专丕丄丛丆丞丅; //Field offset: 0xB8
	private List<PopUpOneItemUI> 丑专东丕丕丄业丌专; //Field offset: 0xC0
	[SerializeField]
	private GameObject itemCategoryHeaderTemplate; //Field offset: 0xC8
	[SerializeField]
	private GameObject itemStackWeaponTemplate; //Field offset: 0xD0
	[SerializeField]
	private GameObject itemStackGadgetTemplate; //Field offset: 0xD8
	[SerializeField]
	private GameObject itemStackConsumableTemplate; //Field offset: 0xE0
	private bool 丆七丂丑丟世万丄丈; //Field offset: 0xE8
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
	private bool 丆上丏万丞丈东丙丝; //Field offset: 0x128
	private bool 丁丞丗丛世丒丆丁丝; //Field offset: 0x129
	[SerializeField]
	private GameObject tweenPlayerOnLootNearby; //Field offset: 0x130
	private int 丌三下丟丁丅丕三丂; //Field offset: 0x138
	private bool 上丛丌世丆丝丕专业; //Field offset: 0x13C
	private bool 丅丏丈专丛丈丛三丂; //Field offset: 0x13D
	[SerializeField]
	private Dictionary<Int32, Single> timeTouch; //Field offset: 0x140
	[SerializeField]
	private float deltaTouchTime; //Field offset: 0x148
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x150

	internal bool 丆丅业丏丂不三丌上
	{
		internal get { } //Length: 53
	}

	public PopUpWeaponWindow() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Start() { }

	private void Update() { }

	internal bool 丁上专且丏与丈丄丛(且丗万世丙且丛七丞 丞不丞丛丈业丂丕三) { }

	private void 丂万丛丕七丞丄丑丟() { }

	internal void 万丆丅丄丕世丑万丄() { }

	internal bool 万丘丅专且丄不丞丟(Vector2 东万丗上下丂丏与专) { }

	private void 丈丅上丒丂丆丟丁丗() { }

	private void 下丁业丁世丌丈一丂(且丗万世丙且丛七丞 丟一上下丅丒丏七三) { }

	internal bool 不三丒一不丈丗东丏() { }

	private void 不不世专丐丅丕万万() { }

	private bool 与丐业丞不与丙丂丅() { }

	private static int 丐丑丁七下丗下丞丗() { }

	private void 丐丘丅丁七三七丄不() { }

	private void 丑与丏丏世专丛丛不() { }

	[IteratorStateMachine(typeof(丒丆丄丛丕与专丝丌))]
	private IEnumerator 丑丞丟丕丄丞专且丑() { }

	internal void 丒丄丗且丈三丙丗丂() { }

	private bool 丒丏业且丗丌丝丄丈() { }

	private void 丒丗丆丑专三丗丛丙(bool 丏与丕丌业丏专三丄) { }

	private void 丗丁丘专丟三丞东丝(丙下专与专丁丒世丛 丙丏丒丄上丈下丂万) { }

	private void 丗丁丘专丟三丞东丝() { }

	private void 丗三丐业丐丗丄万不(不丐丕丌丑丕万东丈 丌且丁丘丈丗丅丒丅, 丘且丄丗三万丘丑丗 丑丈丈丂丄丟东丁丄) { }

	private void 丗丘东丙丐七丄丁世() { }

	private void 世丑丄丁丑丘丛丕一() { }

	private void 业七七丝丏丈丐不七() { }

	internal void 东丏丁丈世业丁不丏(且丗万世丙且丛七丞 丞不丞丛丈业丂丕三, bool 不丟专东万丘丁丌丄 = false) { }

	private void 丟下丆与丞丏丕丗丝() { }

	internal void 丟世东丟三一丈业与() { }

	[IteratorStateMachine(typeof(三丅丕上丗丁七东丞))]
	private IEnumerator 丟业丛丁与丙世丏世() { }

}

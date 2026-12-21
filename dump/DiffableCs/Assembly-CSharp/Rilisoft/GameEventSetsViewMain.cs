namespace Rilisoft;

internal sealed class GameEventSetsViewMain : GameEventSetsViewBase, 丒丝丗丕下专丞丘丄
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<不下东丂三丅专丑下, Int32> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 七丛专丁东三丒丑丈(不下东丂三丅专丑下 c) { }

	}

	[CompilerGenerated]
	private sealed class 丂丟丙丈丝丞丅世上
	{
		public string toShopButtonText; //Field offset: 0x10

		public 丂丟丙丈丝丞丅世上() { }

		internal void 与丅丐丒丛丆丈东丙(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丄东丏丛丘且东丞丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewMain <>4__this; //Field offset: 0x20
		private float <animTime>5__2; //Field offset: 0x28
		private float <elapsedTime>5__3; //Field offset: 0x2C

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
		public 丄东丏丛丘且东丞丏(int <>1__state) { }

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
		public string eventName; //Field offset: 0x10

		public 丌业丏丅丗丐丁丄三() { }

		internal void 一万丁七业丛东万丆(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丗丘与丌且丕丛丑丟
	{
		public int minId; //Field offset: 0x10

		public 丗丘与丌且丕丛丑丟() { }

		internal bool 丛丅东丟丙丕丅且丄(不下东丂三丅专丑下 c) { }

	}

	[SerializeField]
	private List<EventWinterButton> _chestButtons; //Field offset: 0x68
	[SerializeField]
	private UITable _chestButtonsTable; //Field offset: 0x70
	[SerializeField]
	private PropertiesArmoryItemContainer _propertiesArmoryItemContainer; //Field offset: 0x78
	[SerializeField]
	private GameObject _avatarDescription; //Field offset: 0x80
	[SerializeField]
	private List<UILabel> _itemNamesLabels; //Field offset: 0x88
	[SerializeField]
	private UILabel _itemDescription; //Field offset: 0x90
	[SerializeField]
	private List<UILabel> _itemRarityLabels; //Field offset: 0x98
	[SerializeField]
	private UILabel[] _eventNameLabels; //Field offset: 0xA0
	[SerializeField]
	private UIButton _getPrizesButton; //Field offset: 0xA8
	[SerializeField]
	private UIButton _toShopButton; //Field offset: 0xB0
	[SerializeField]
	private UILabel[] _toShopLabels; //Field offset: 0xB8
	[SerializeField]
	private CharactersCorousel _charactersCorousel; //Field offset: 0xC0
	[SerializeField]
	private FogSettings _fogSettings; //Field offset: 0xC8
	[SerializeField]
	private GameEventSetsCollectedView _collectedView; //Field offset: 0xD0
	[SerializeField]
	private UIViewport _3dCameraViewport; //Field offset: 0xD8
	[SerializeField]
	private UILabel[] _setBonusLabels; //Field offset: 0xE0
	[SerializeField]
	private GameObject _combatLevelContainer; //Field offset: 0xE8
	[SerializeField]
	private UILabel _combatLevelLabel; //Field offset: 0xF0
	[SerializeField]
	private GameObject _spinButtonNotif; //Field offset: 0xF8
	private FogSettings 丌七上丁丑丑丂且丞; //Field offset: 0x100
	private WindowAnimator 下丏东丗与丈丈一丈; //Field offset: 0x108
	private Color 丁丝东丕丝丕下不东; //Field offset: 0x110
	private Light 万一丏万丐丐丑丂七; //Field offset: 0x120
	private float 与丈万且业丝东丙业; //Field offset: 0x128
	private Coroutine 丘丟丁丗丙丕丞三丆; //Field offset: 0x130
	private Color 丙丈丄不丄丈丁丂丑; //Field offset: 0x138

	public virtual 不下东丂三丅专丑下 一丒丕丁丝世丘丒丝
	{
		 get { } //Length: 5
		 set { } //Length: 53
	}

	internal virtual string 丅丅丈一上丟业七丞
	{
		internal get { } //Length: 44
	}

	private FogSettings 丆丁三万丂丙与下丄
	{
		private get { } //Length: 190
	}

	private Color 丈丐业一下世业丟东
	{
		private get { } //Length: 199
	}

	public List<EventWinterButton> 三丕上丙下丟丐专丒
	{
		 get { } //Length: 5
	}

	internal PropertiesArmoryItemContainer 且上万丑专丁上与丆
	{
		internal get { } //Length: 5
	}

	public GameEventSetsViewMain() { }

	public override void AnimationStarting(WindowAnimator 丛丙丛丝丕丙丘七三) { }

	public override void AnimationStopped() { }

	public List<EventWinterButton> get_ChestButtons() { }

	public virtual 不下东丂三丅专丑下 get_Parameter() { }

	public virtual void HideWindow() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void SelectChest(不下东丂三丅专丑下 丕七丏丞丕丏业丗万, bool 丕丐丑丟世丂丝丒七, bool 业丘丐专丞丅下丛丆) { }

	public virtual void set_Parameter(不下东丂三丅专丑下 丒丂丐丘丂三丅丐丕) { }

	public virtual void Setup(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 不下东丂三丅专丑下 上丅丒丏一不丈不不) { }

	public virtual void ShowWindow() { }

	protected virtual void Update() { }

	private FogSettings 丁业丒丁丛丞丂丐世() { }

	private Color 丁丟丂丈丕丏丆丏七() { }

	internal void 七上三不丛丄丙世丕() { }

	protected virtual void 七丒不丙七丂专丆七() { }

	private void 万丝丛丐丁丘丛丁下(RadioButton 丑丈丈丂丄丟东丁丄, bool 万不三万丈东丙丏丗) { }

	private string 丈专丆丒下丄丘上与() { }

	internal PropertiesArmoryItemContainer 丈专丕丄业丈丗一且() { }

	protected virtual void 三下丗且丛东丐丒业() { }

	[IteratorStateMachine(typeof(丄东丏丛丘且东丞丏))]
	private IEnumerator 丌丄且丛丞丆与丁东() { }

	protected virtual string 丌丞丑丝不世丂丆丑() { }

	private void 丒丏丙丄丅专七且且() { }

	private void 且专丏七丛丄上专丕() { }

	internal virtual string 丘丟丄丂丌丗丑七与() { }

	private void 丝世丑丝且丛专七丁(int 丈丘丅七上丒世上丆) { }

}

namespace Rilisoft;

internal abstract class AbstractGameEventGui : MonoBehaviour, 丗下丈上七东丏业上<业丕丆三丁丏丒且丒>, 下丘丈丗丟丟专丂丅<业丕丆三丁丏丒且丒>, 丐一丟丅丞三下与丌, 世且不丌上且丕丁丂, 上丞丘下下且且一丈, 一丙丘七东丂世专丒
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemData, 七丗丛丁丗与三不万> <>9__59_0; //Field offset: 0x8
		public static Func<GameEventItemData, 七丗丛丁丗与三不万> <>9__59_1; //Field offset: 0x10
		public static Func<GameEventItemContainer, IEnumerable`1<GameEventItem>> <>9__60_1; //Field offset: 0x18
		public static Func<GameEventItem, Boolean> <>9__60_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 丁且丝世东不丅丕丐(GameEventItem it) { }

		internal 七丗丛丁丗与三不万 丈下丂丝丆丗与丌丞(GameEventItemData it) { }

		internal IEnumerable<GameEventItem> 专专丕丈业东丒丈丆(GameEventItemContainer container) { }

		internal 七丗丛丁丗与三不万 世丕丂丞七万丝三丝(GameEventItemData it) { }

	}

	[CompilerGenerated]
	private sealed class 七丛七且东丑丏业丆
	{
		public GameEventItem item; //Field offset: 0x10

		public 七丛七且东丑丏业丆() { }

		internal bool 七不丄丕丝丝丛丑丅(丑一丞丏丁万丁一丟 c) { }

		internal bool 不三丏丑不丈世专万(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 七丞业东与丆世丗三
	{
		public GameEventItem item; //Field offset: 0x10

		public 七丞业东与丆世丗三() { }

		internal bool 丗丘丛且三丟丄丈万(丑一丞丏丁万丁一丟 c) { }

		internal bool 且丘丄世丅一丐上丞(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丗丁世丄七上与丘丘
	{
		public 丑一丞丏丁万丁一丟 chest; //Field offset: 0x10
		public Func<GameEventItemData, 七丗丛丁丗与三不万> itemOf; //Field offset: 0x18
		public Func<GameEventItem, 七丗丛丁丗与三不万> <>9__3; //Field offset: 0x20

		public 丗丁世丄七上与丘丘() { }

		internal bool 丑丞丙丌丘七上世丏(丑一丞丏丁万丁一丟 c) { }

		internal 七丗丛丁丗与三不万 业丝丏专丂三丁七丞(GameEventItem it) { }

	}

	[CompilerGenerated]
	private sealed class 丙丞三丏一且丑丄丅
	{
		public GameEventItem droppedItem; //Field offset: 0x10

		public 丙丞三丏一且丑丄丅() { }

		internal bool 丗丘丛且三丟丄丈万(东业一专丅丗且丐丅 it) { }

	}

	internal static Nullable<Vector3> 丂丕丄丑丅丌且业三; //Field offset: 0x0
	internal static int 业丂上丟丁丐丟一丅; //Field offset: 0x10
	[CompilerGenerated]
	private static AbstractGameEventGui <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static DroppedItemData <丁丟丐业专与东下丗>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<东丟东丝丁丙不丛丛> 一丂丝万与丏丘丐专; //Field offset: 0x28
	[SerializeField]
	private SubscribeToBloggerBanner subscribeToBloggerBanner; //Field offset: 0x20
	public GameEventEndingBanner GameEventEndingBanner; //Field offset: 0x28
	private List<DroppedItemData> 丈丟丝丌丒丝且东上; //Field offset: 0x30
	private WindowAnimator 下丏东丗与丈丈一丈; //Field offset: 0x38
	private ConnectionControl 三丞丙丏万丛丕丐万; //Field offset: 0x40
	[CompilerGenerated]
	private 业丕丆三丁丏丒且丒 <丏丐丙专丘丂上丒万>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Action<东丟东丝丁丙不丛丛> 上三世与丐丕丗丗万; //Field offset: 0x50
	private UIPanel 丅与丏丈丈万丆丈丒; //Field offset: 0x58
	private UIPanel 丂丟上下丏不丝丒一; //Field offset: 0x60
	private GameEventBuyCurrencyView 丒且丘七万丅丐三业; //Field offset: 0x68
	[SerializeField]
	protected GameObject _purchaseTouchBlocker; //Field offset: 0x70
	[SerializeField]
	protected GameObject _invisibleTouchBlocker; //Field offset: 0x78
	[SerializeField]
	protected AudioClip _buySpinClip; //Field offset: 0x80
	private List<GameEventPlayerGot> 三专专丛丂丈丒丛丏; //Field offset: 0x88

	public static event Action<东丟东丝丁丙不丛丛> 一丂丝万与丏丘丐专
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	public override event Action<东丟东丝丁丙不丛丛> 上三世与丐丕丗丗万
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override bool 丁丘东丑丅丙丒丂丘
	{
		 get { } //Length: 7
	}

	public static bool 丅丞丟丈丕丒不三丏
	{
		 get { } //Length: 538
	}

	protected List<GameEventPlayerGot> 丆东丌上丞丐丂丁世
	{
		 get { } //Length: 146
	}

	internal static AbstractGameEventGui 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal bool 专上业丌丁丐丐丑丅
	{
		internal get { } //Length: 140
	}

	protected GameEventBuyCurrencyView 丗东不与且万丙丅丒
	{
		 get { } //Length: 231
	}

	internal bool 丕一七丆万丙丐专丛
	{
		internal get { } //Length: 140
	}

	public 业丕丆三丁丏丒且丒 业三下丁不丌丏且东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal static DroppedItemData 丛上丟丏丁丅丑丏丆
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	protected AbstractGameEventGui() { }

	[CompilerGenerated]
	public static void add_OnGuiVisibilityChanged(Action<东丟东丝丁丙不丛丛> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void add_OnVisibilityChanged(Action<东丟东丝丁丙不丛丛> 丒丂丐丘丂三丅丐丕) { }

	protected override void Awake() { }

	internal override void BackRequest() { }

	public override bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public 业丕丆三丁丏丒且丒 get_Context() { }

	public static bool get_InterfaceEnabled() { }

	public override float GetDelayTurnOff() { }

	public abstract void HideWindow() { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	public override void Kill() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[CompilerGenerated]
	public static void remove_OnGuiVisibilityChanged(Action<东丟东丝丁丙不丛丛> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void remove_OnVisibilityChanged(Action<东丟东丝丁丙不丛丛> 丒丂丐丘丂三丅丐丕) { }

	public override void SetContext(业丕丆三丁丏丒且丒 丅且下丛一丏世丗不) { }

	public override void ShowBuyCurrencyGui(string 丘万丗丙丆丟丒丂万) { }

	public abstract void ShowWindow(业丕丆三丁丏丒且丒 丅且下丛一丏世丗不 = null) { }

	public abstract void Spin(int 一七丟且丈七世丟丈) { }

	protected override void Start() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_GoBattle() { }

	public void U_ShowBank() { }

	protected override void Update() { }

	internal bool 一不不丌不丐丒业丛() { }

	protected GameEventBuyCurrencyView 七丈万不丈万丅下世() { }

	protected override void 七下与丌丂丅业一下(bool 丕世丞上东七专丗丟, 丄丌三丟专丗丁丄东 三与丙丘丕上丝业丅) { }

	private void 七丏丗丅丙丅丏丟丆() { }

	private void 丄丒丞且丄丆东且丘() { }

	private void 丄专丝丐丂七世上且() { }

	private static GameEventItem 丄业一丙一丝丑丅丕(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, Dictionary<String, Object> 丌不丐与丁丘丁与三, Func<GameEventItemData, 七丗丛丁丗与三不万> 丕丂上丘丟丑丞七丂) { }

	private static GameEventItem 丄业一丙一丝丑丅丕(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, Dictionary<String, Object> 丌不丐与丁丘丁与三, out bool 丙不丅丘业东丂丁丟) { }

	[CompilerGenerated]
	private static void 丅专且业丅三丗与丑(DroppedItemData 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丆丂丅丙丞且丕丁丘() { }

	protected List<DroppedItemData> 丈丝且丌三七丆且且(List<GameEventItem> 世丟丞丝三丝丗丁丆, bool 世丐丗丂丗丈丈丝业) { }

	internal static List<DroppedItemData> 丈丝且丌三七丆且且(int 一七丟且丈七世丟丈, bool 丂丈丕丟丑丟丁丞东, 业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, bool 丏七七与专三丕丞业) { }

	[CompilerGenerated]
	private void 上丑三世业上丗丄丟() { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(AbstractGameEventGui 丒丂丐丘丂三丅丐丕) { }

	private void 丏下丐丐丗世丝丕丆(GameCurrencyData 丁丗三丘丄丅上丌与) { }

	[CompilerGenerated]
	internal static AbstractGameEventGui 专丅丈丅丗七一丕丛() { }

	internal void 专丕万丙丁业丗不上() { }

	internal static List<DroppedItemData> 丗丁七丏三与丘丒丞(丑丗丘专丏丕世丛丝 丁丆丑丝丟丑丄丞丒, 业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 丑一丞丏丁万丁一丟 丕七丏丞丕丏业丗万, bool 丏七七与专三丕丞业) { }

	internal static void 丗上丕丐丘丅与且下() { }

	protected List<GameEventPlayerGot> 丕丞世且万丌一专丈() { }

	protected bool 世丘丌三丏丒丙不丆(int 一七丟且丈七世丟丈) { }

	[CompilerGenerated]
	internal static DroppedItemData 丘丆丁世三丝业专上() { }

	private void 丘丑丐且丘与丞丞丆() { }

	internal override void 业上上世专丄丄东丂(object 上世丕业下与丝万七) { }

	private static void 丛丁专丕一下丙丁七(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, List<DroppedItemData> 上丗丕丕丈丛丂丏丘) { }

	private void 东世三七丆丟丙上一() { }

	[CompilerGenerated]
	protected void 丝丛万一一专丛丐一(业丕丆三丁丏丒且丒 丒丂丐丘丂三丅丐丕) { }

	private void 丞丌丝丁丘业且丑丐(bool 丂丟丞丑与丁丘丟一) { }

	internal bool 丟丄丅丘丙三丘丟丅() { }

}

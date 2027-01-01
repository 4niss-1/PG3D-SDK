namespace Rilisoft;

internal abstract class AbstractGameEventGui : MonoBehaviour, 丙丄丌业丝世不丕丅<丁不一丒丂丗丆东丂>, 丗丙世丏七丟丒丏丐<丁不一丒丂丗丆东丂>, 丛与丆丘世丅丌丛丄, 丌丗丄丐业丂一与万, 上丁丆专与丐且丙丝, 丈专丄丘业丈丌世世
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItemData, 丅万丟丂丆丙且一丂> <>9__59_0; //Field offset: 0x8
		public static Func<GameEventItemData, 丅万丟丂丆丙且一丂> <>9__59_1; //Field offset: 0x10
		public static Func<GameEventItemContainer, IEnumerable<GameEventItem>> <>9__60_1; //Field offset: 0x18
		public static Func<GameEventItem, bool> <>9__60_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal 丅万丟丂丆丙且一丂 丁业业丏丂丈一三丒(GameEventItemData it) { }

		internal 丅万丟丂丆丙且一丂 七丗丑丈丆东丞丏业(GameEventItemData it) { }

		internal bool 三丗丆丄且一丅与丙(GameEventItem it) { }

		internal IEnumerable<GameEventItem> 丘上世世万丘丛丂丝(GameEventItemContainer container) { }

	}

	[CompilerGenerated]
	private sealed class 上与丕丐丝丞三丁东
	{
		public GameEventItem item; //Field offset: 0x10

		public 上与丕丐丝丞三丁东() { }

		internal bool 丑且丌专丅万一丑丂(GameEventItemContainer c) { }

		internal bool 丝丄丛丂世丞不丅一(丑七丙不丈丑丈丂丑 c) { }

	}

	[CompilerGenerated]
	private sealed class 丌东与丕丌丝丏丟丁
	{
		public GameEventItem droppedItem; //Field offset: 0x10

		public 丌东与丕丌丝丏丟丁() { }

		internal bool 万丅丗丏专丅一丒丒(且世万业丆丛丌丁上 it) { }

	}

	[CompilerGenerated]
	private sealed class 专丑不丂丗丗丒丕丏
	{
		public 丑七丙不丈丑丈丂丑 chest; //Field offset: 0x10
		public Func<GameEventItemData, 丅万丟丂丆丙且一丂> itemOf; //Field offset: 0x18
		public Func<GameEventItem, 丅万丟丂丆丙且一丂> <>9__3; //Field offset: 0x20

		public 专丑不丂丗丗丒丕丏() { }

		internal 丅万丟丂丆丙且一丂 不丄万丒丑东丕丏丟(GameEventItem it) { }

		internal bool 与丞一丙丒丈丞丝丛(丑七丙不丈丑丈丂丑 c) { }

	}

	[CompilerGenerated]
	private sealed class 世业丞丞丏世丝丐丝
	{
		public GameEventItem item; //Field offset: 0x10

		public 世业丞丞丏世丝丐丝() { }

		internal bool 万丅丗丏专丅一丒丒(丑七丙不丈丑丈丂丑 c) { }

		internal bool 丏丅丒丒东万专万一(GameEventItemContainer c) { }

	}

	internal static Nullable<Vector3> 丙丐丙七万丕与丘丞; //Field offset: 0x0
	internal static int 丁丂丕丐丑丁万丙丏; //Field offset: 0x10
	[CompilerGenerated]
	private static AbstractGameEventGui <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static DroppedItemData <丆七丑一丆丛丛丙丂>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<万丙丁丙丐不丗三与> 丈下丝丆丝丑丌丝丐; //Field offset: 0x28
	[SerializeField]
	private SubscribeToBloggerBanner subscribeToBloggerBanner; //Field offset: 0x20
	public GameEventEndingBanner GameEventEndingBanner; //Field offset: 0x28
	private List<DroppedItemData> 与丝三丕专下丌丁丅; //Field offset: 0x30
	private WindowAnimator 丕专丙与丅丌世丛专; //Field offset: 0x38
	private ConnectionControl 丘丏专丛丏丛丗下丆; //Field offset: 0x40
	[CompilerGenerated]
	private 丁不一丒丂丗丆东丂 <世丐丗丁丛一下丝上>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Action<万丙丁丙丐不丗三与> 丑丈丆世丒丏丛万丅; //Field offset: 0x50
	private UIPanel 丐与东丙上丂业与丂; //Field offset: 0x58
	private UIPanel 丘业丟丏丕丕丟丙与; //Field offset: 0x60
	private GameEventBuyCurrencyView 丞丈丅丂与丈业上东; //Field offset: 0x68
	[SerializeField]
	protected GameObject _purchaseTouchBlocker; //Field offset: 0x70
	[SerializeField]
	protected GameObject _invisibleTouchBlocker; //Field offset: 0x78
	[SerializeField]
	protected AudioClip _buySpinClip; //Field offset: 0x80
	private List<GameEventPlayerGot> 万丛丄丌丝东东与丐; //Field offset: 0x88

	public static event Action<万丙丁丙丐不丗三与> 丈下丝丆丝丑丌丝丐
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	public event Action<万丙丁丙丐不丗三与> 丑丈丆世丒丏丛万丅
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected List<GameEventPlayerGot> 一丙丆下丟一丟丑丘
	{
		 get { } //Length: 146
	}

	public 丁不一丒丂丗丆东丂 丄一万三不东丒丂东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		protected set { } //Length: 13
	}

	internal bool 丅丆专丗三丟丅万丏
	{
		 get { } //Length: 140
	}

	protected GameEventBuyCurrencyView 丈丈丒丆不丈丒下丌
	{
		 get { } //Length: 231
	}

	internal static DroppedItemData 且东丆不业一世丅丆
	{
		[CompilerGenerated]
		 get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	public bool 丕三与丂丂万下丏丝
	{
		 get { } //Length: 7
	}

	internal bool 世丁丐丑丈东世丈丈
	{
		 get { } //Length: 140
	}

	public static bool 丙丆七上丏业丐丌下
	{
		 get { } //Length: 538
	}

	internal static AbstractGameEventGui 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	protected AbstractGameEventGui() { }

	[CompilerGenerated]
	public static void add_OnGuiVisibilityChanged(Action<万丙丁丙丐不丗三与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnVisibilityChanged(Action<万丙丁丙丐不丗三与> 丁丗世下七丒丑丏丒) { }

	protected virtual void Awake() { }

	internal virtual void BackRequest() { }

	public bool get___InterfaceEnabled() { }

	[CompilerGenerated]
	public 丁不一丒丂丗丆东丂 get_Context() { }

	public static bool get_InterfaceEnabled() { }

	public float GetDelayTurnOff() { }

	public abstract void HideWindow() { }

	public bool IsEnabledLobbyCamera() { }

	public bool IsVisibleLobbyMenu() { }

	public virtual void Kill() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	public static void remove_OnGuiVisibilityChanged(Action<万丙丁丙丐不丗三与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnVisibilityChanged(Action<万丙丁丙丐不丗三与> 丁丗世下七丒丑丏丒) { }

	public virtual void SetContext(丁不一丒丂丗丆东丂 丒专丐不丌丄丙丆丂) { }

	public virtual void ShowBuyCurrencyGui(string 丟七且丞丛东丗三丘) { }

	public abstract void ShowWindow(丁不一丒丂丗丆东丂 丒专丐不丌丄丙丆丂 = null) { }

	public abstract void Spin(int 丑丏丟丞且丐丙丒专) { }

	protected virtual void Start() { }

	public void TurnOff() { }

	public void TurnOn() { }

	public void U_GoBattle() { }

	public void U_ShowBank() { }

	protected virtual void Update() { }

	private void 一丅专丆世业丂丏与(bool 丆丆下丙世下且与三) { }

	[CompilerGenerated]
	private static void 一丌上丁丏丏丂丘丅(DroppedItemData 丁丗世下七丒丑丏丒) { }

	internal virtual void 丄世丛与下专上万丗(object 丕丟业丆与下东丞与) { }

	private void 丆丕丕丐丘业丄三业() { }

	protected GameEventBuyCurrencyView 丈丅业一丐丂丐丌丅() { }

	internal bool 丈丒七不丆专且丒丞() { }

	protected bool 丈世不万丗七上且丆(int 丑丏丟丞且丐丙丒专) { }

	private void 三与丄丅万上业七东() { }

	internal static List<DroppedItemData> 上一专丙业丟丝丗丌(int 丑丏丟丞且丐丙丒专, bool 万丞丞下丙专七丒丒, 丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, bool 专丞与丕丕丑丞丆万) { }

	protected List<DroppedItemData> 上一专丙业丟丝丗丌(List<GameEventItem> 丗丄与丛丙丏丂不丆, bool 丅东上丕丑丟与丌丐) { }

	protected virtual void 上丄一三东丛丞一七(bool 丞不世上世丆丐丝丛, 丛东丌丁丂丁丞丟丘 丅七七万业业丌丑丑) { }

	protected List<GameEventPlayerGot> 下丅上丑专丘下丙专() { }

	private void 下丛三专丅三不丘丂() { }

	internal static void 丌七丟丒与万丏丂三() { }

	private void 丌万丑丑世丛丘丝东() { }

	[CompilerGenerated]
	internal static AbstractGameEventGui 与丟丏丏丌丛丟专丝() { }

	private static GameEventItem 丏且丈业丝丞丟下万(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, Dictionary<string, object> 丏丛丘丑丝丕丌丛东, out bool 丘丘不丁丙专丛不一) { }

	private static GameEventItem 丏且丈业丝丞丟下万(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, Dictionary<string, object> 丏丛丘丑丝丕丌丛东, Func<GameEventItemData, 丅万丟丂丆丙且一丂> 丒不丛专丈丅丝丑丒) { }

	[CompilerGenerated]
	private static void 丑下丟东丌丟丕丝丑(AbstractGameEventGui 丁丗世下七丒丑丏丒) { }

	internal static List<DroppedItemData> 丑丗丁丛世万丑丁丏(丞丆丞三丕七丁丁与 万丁丘三丅三丛丙世, 丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 丑七丙不丈丑丈丂丑 丁丕丐丕丗丞三丝丁, bool 专丞与丕丕丑丞丆万) { }

	internal void 丑丟丟上丅丑东丁三() { }

	private static void 丒且丘丟丄丑丟丟丑(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, List<DroppedItemData> 专丂丑丅丄丑丕七丁) { }

	internal bool 世且丑丄不丌万丆业() { }

	[CompilerGenerated]
	private void 世丟三丐且丁丝丒与() { }

	private void 丛一丄丛东丛丗东下() { }

	[CompilerGenerated]
	protected void 丞丕万下丅丘丐一东(丁不一丒丂丗丆东丂 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static DroppedItemData 丞世不不丟丘不丙业() { }

	[CompilerGenerated]
	private void 丟与丅万丙专七丌不() { }

	private void 丟专下业丏丐七丐丈(GameCurrencyData 丅丄丁丝不丂丗不丞) { }

}

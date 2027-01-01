//Type is in global namespace

internal sealed class MainStoreView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丆不一一丁与丌丛丝, bool> <>9__81_0; //Field offset: 0x8
		public static Func<丞丂专丑业丏七东丈, bool> <>9__81_1; //Field offset: 0x10
		public static Func<丞丂专丑业丏七东丈, bool> <>9__81_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 一丘丁丝丄丏丆东业(丆不一一丁与丌丛丝 sec) { }

		internal bool 丈丟丞丄丐世上专丄(丞丂专丑业丏七东丈 value) { }

		internal bool 三丕丟丞世丟丆丞业(丞丂专丑业丏七东丈 x) { }

	}

	internal class MainStoreTypeSettings
	{
		public string type; //Field offset: 0x10
		public List<GameObject> objectsToEnable; //Field offset: 0x18
		public string headerKey; //Field offset: 0x20

		public MainStoreTypeSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丅丐上丙万东专丅丄
	{
		public 丆不一一丁与丌丛丝 section; //Field offset: 0x10

		public 丅丐上丙万东专丅丄() { }

		internal bool 丛丆世七上丏丞丞丂(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private sealed class 上丟一丈丂丒一丝七
	{
		public 丆不一一丁与丌丛丝 sectionToSelect; //Field offset: 0x10
		public MainStoreView <>4__this; //Field offset: 0x18

		public 上丟一丈丂丒一丝七() { }

		internal bool 丙丅丌丆世世丘七业(丏三丙三下丑丝丌丕 x) { }

		internal void 丝专丞东丛专丘丕七() { }

	}

	[CompilerGenerated]
	private sealed class 丑与世专下三丗丟丐
	{
		public string storeType; //Field offset: 0x10

		public 丑与世专下三丗丟丐() { }

		internal bool 一丒一丅一丝丈上万(MainStoreTypeSettings x) { }

	}

	[CompilerGenerated]
	private sealed class 丘专丅丅丝丕东丄丗
	{
		public 丆不一一丁与丌丛丝 section; //Field offset: 0x10

		public 丘专丅丅丝丕东丄丗() { }

		internal bool 丏不丆丑丞丞丛丗丁(MainStoreSectionView x) { }

	}

	[CompilerGenerated]
	private sealed class 丞丅丑丅与业丈丒丙 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainStoreView <>4__this; //Field offset: 0x20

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
		public 丞丅丑丅与业丈丒丙(int <>1__state) { }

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
	private static Action<string> 丁丟与丆一丟丙专丆; //Field offset: 0x0
	private const double 万东丒业丙万丌丆丌; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<string> 丂丆丁上一丝下丄丌; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丅丌与丙丏一丞丙专> 与下一丒丒丂丌丘丒; //Field offset: 0x10
	private static MainStoreView 丙丞三东丐丈下丛丝; //Field offset: 0x18
	[CompilerGenerated]
	private static bool <丌丞丞万丆丗丏丄且>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private List<MainStoreTypeSettings> storeTypeSettingsList; //Field offset: 0x50
	[SerializeField]
	private UILabel headerLabel; //Field offset: 0x58
	[SerializeField]
	private BannerWindowWithBack _bannerWindow; //Field offset: 0x60
	[SerializeField]
	private GameObject _holder; //Field offset: 0x68
	[SerializeField]
	private MainStoreSectionTab sectionTab; //Field offset: 0x70
	[SerializeField]
	private MiniPoolMonoBehaviour sectionViewPool; //Field offset: 0x78
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x80
	[SerializeField]
	private ScrollViewHelper srollViewHelper; //Field offset: 0x88
	[SerializeField]
	private Transform selectSectionPoint; //Field offset: 0x90
	[SerializeField]
	private float scrollDelta; //Field offset: 0x98
	[SerializeField]
	private float tutorialDelta; //Field offset: 0x9C
	[SerializeField]
	private MiniPoolGroup storePromotionPoolGroup; //Field offset: 0xA0
	[SerializeField]
	private MiniPoolGroup storePromotionInfoPoolGroup; //Field offset: 0xA8
	[SerializeField]
	private Transform promotionInfoUIHolder; //Field offset: 0xB0
	[SerializeField]
	private StorePromotionInfoUIAbstract currentPromotionInfoUI; //Field offset: 0xB8
	[SerializeField]
	private List<UIRect> holderPanels; //Field offset: 0xC0
	[SerializeField]
	private PanelAnchor panelAnchor; //Field offset: 0xC8
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xD0
	[SerializeField]
	private UIWidget lauputWidget; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> showToNonPaingUsers; //Field offset: 0xE0
	[SerializeField]
	private GuiApplyersGroup guiApplyersGroup; //Field offset: 0xE8
	[SerializeField]
	private float messageTime; //Field offset: 0xF0
	[SerializeField]
	private GameObject purchaseConfirmationHolder; //Field offset: 0xF8
	[SerializeField]
	private LoadingAnimation loadingAnimation; //Field offset: 0x100
	[SerializeField]
	private BankBannersHolder bannersHolder; //Field offset: 0x108
	[SerializeField]
	private GameObject loginMessageHolder; //Field offset: 0x110
	[SerializeField]
	private UILabel loginMessageLabel; //Field offset: 0x118
	[SerializeField]
	private UILabel messageLable; //Field offset: 0x120
	[SerializeField]
	private ItemListFromInventoryUI currencyUI; //Field offset: 0x128
	[SerializeField]
	private TemplateEventInfoHolder templateEventInfoHolder; //Field offset: 0x130
	[CompilerGenerated]
	private string <丟丁上不七上丟丘丘>k__BackingField; //Field offset: 0x138
	private readonly Dictionary<string, 丆不一一丁与丌丛丝> 世丟上丘丅上三世丂; //Field offset: 0x140
	private List<丏三丙三下丑丝丌丕> 丌与丑丑三丅丛下业; //Field offset: 0x148
	private readonly Dictionary<string, MainStoreSectionView> 丄上东丗下丒丈业一; //Field offset: 0x150
	private MainStoreSectionView 七七丙丆丗与丑三丏; //Field offset: 0x158
	private Dictionary<string, string> 丟丆丑下丗上丒丑与; //Field offset: 0x160
	private readonly List<丆不一一丁与丌丛丝> 三七三丂与丁下丟丁; //Field offset: 0x168
	private bool 专丆与丝丛丒丄丂专; //Field offset: 0x170
	private bool 丘丗丟业七丏丆不丞; //Field offset: 0x171
	private Coroutine 丄丗丁丒丈丌丞东丄; //Field offset: 0x178
	private bool 丞丙丒丐丂丕丗丒丞; //Field offset: 0x180
	private bool 丄专丗东且丌丕丒丈; //Field offset: 0x181
	private float 丝丆丙与上丙丗东丂; //Field offset: 0x184
	[SerializeField]
	private UIScrollBar scrollBar; //Field offset: 0x188
	private string 丒丕丑丗丟丝上万与; //Field offset: 0x190
	private Color 丛丏与丙三上丂丒丈; //Field offset: 0x198
	private bool 且丆丑丕丛丝东丛专; //Field offset: 0x1A8
	private bool 世丅东丏丄丌业世丅; //Field offset: 0x1A9
	private bool 丂丁丒丑丈与丙丅一; //Field offset: 0x1AA
	[SerializeField]
	private PreviewOfferPackController _previewOfferPackController; //Field offset: 0x1B0
	private 丅丌与丙丏一丞丙专 专一万不丒三万丈丙; //Field offset: 0x1B8
	[SerializeField]
	internal float TMP_ScrollToRightDelta; //Field offset: 0x1C0
	private string 丐丑丐丌丘东丟七上; //Field offset: 0x1C8

	internal static event Action<string> 丁丟与丆一丟丙专丆
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	internal static event Action<string> 丂丆丁上一丝下丄丌
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal static event Action<丅丌与丙丏一丞丙专> 与下一丒丒丂丌丘丒
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal static bool 丁丒丑丄业七丅丅丝
	{
		[CompilerGenerated]
		 get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	internal MainStoreSectionView 下丛丝丌丐丌专专丆
	{
		 get { } //Length: 8
	}

	internal float 丏与丗丆丝丐丛丕丐
	{
		 get { } //Length: 9
	}

	internal GameObject 丐万一丞丟丐丂丒丏
	{
		 get { } //Length: 5
	}

	internal StorePromotionInfoUIAbstract 丗丐丐丘丘丙丐丘丞
	{
		 get { } //Length: 8
	}

	private Dictionary<string, string> 且丌丙丅丏万丟丟丗
	{
		 get { } //Length: 909
	}

	internal string 丘三丛下与丌丈三不
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal static MainStoreView 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 55
	}

	public MainStoreView() { }

	private void OnEnable() { }

	public void ShowMessage(string 世业东丏三七丂丂丈) { }

	public void U_GoToTicketsBank() { }

	private void Update() { }

	private void 一且一丕丅丐丆丒七() { }

	[CompilerGenerated]
	internal static void 一丛丏丌丁丟丐丈丑(Action<丅丌与丙丏一丞丙专> 丁丗世下七丒丑丏丒) { }

	private void 丁一丁丞丈丑丄丁丗() { }

	internal void 七丁丕丄且丅丗丝与(bool 下丟丞上丌丆七丞七) { }

	private void 七丛与一七丅丗丏丒(丆不一一丁与丌丛丝 丘下业三不丘上七下) { }

	private void 丄丘业丝丆上业丏丝(StorePromotionInfoUIAbstract 丕丈不丅丅与丐一一) { }

	internal GameObject 丅万丄丒丘丝专丄丁() { }

	[CompilerGenerated]
	private void 丅万丛下丄丂不且丅(string 丁丗世下七丒丑丏丒) { }

	private void 丅上三丞丒丟与万世() { }

	internal void 丅丞与业世七丂万丂(丛万丞丈丅丁万上丁 丐丄丅丛丄下丐与丌) { }

	private void 丆万不三世与下丕下(string 丟丞丕丗东专丛不专) { }

	internal void 丆下与丝丂丕丞七丆() { }

	internal void 丆业丆丛且丄东丛丑() { }

	private void 三三下丆丝丑丂下丙(七业丗且不三丒世上 七丗丒与万丛丞丟丝) { }

	private void 三丙丁丟七丘不世丆(bool 丞下世丂七专丑丌与) { }

	private void 三业万丝下上不丐丙() { }

	private void 不上一丞丈丟丒丞不() { }

	private Dictionary<string, string> 不丝丒七丐世三与丟() { }

	private void 与丅丆东世不丈丗丏(丆不一一丁与丌丛丝 丘下业三不丘上七下, 丄且丆专丆丏与丂丆 万丙丌世东丑与丛下) { }

	[CompilerGenerated]
	internal static void 与世万丁丞世一丐三(Action<string> 丁丗世下七丒丑丏丒) { }

	internal void 与丟上丒丕丝世不丞() { }

	internal static MainStoreView 与丟丏丏丌丛丟专丝() { }

	internal void 丏下专丑丑专三丘丌(BannerWindowType 且丗万丄丒上三丞丟, 七业丗且不三丒世上 不且丐七与不业丒丗 = null) { }

	internal StorePromotionInfoUIAbstract 丏与丘丛丗专丑万七() { }

	[CompilerGenerated]
	private static void 丏专丅丈不丁上丌七(bool 丁丗世下七丒丑丏丒) { }

	internal void 丏专下丑丛七丝业东(bool 丁丗世下七丒丑丏丒) { }

	internal void 丐不丏与与东丗专丗(丅丌与丙丏一丞丙专 丙专下丏万丈专丂丗) { }

	private void 丒丁东万丄万丑且丆() { }

	private void 丒丄丒丏丏七不丂丑(string 上丒万丄丅丑丗丅丙) { }

	[IteratorStateMachine(typeof(丞丅丑丅与业丈丒丙))]
	private IEnumerator 丒丆东丈丂三与丌丕() { }

	private void 丒专上丈丗三专丛丏() { }

	[CompilerGenerated]
	internal static void 专万丒东业丐丙丘一(Action<string> 丁丗世下七丒丑丏丒) { }

	private void 专丐丐万丌丌且与三(string 七丏丅丅不且丂丏丗) { }

	private void 专业丙丕丑丅东与万(丅丌与丙丏一丞丙专 丄上一万三与三世七) { }

	private void 丗丆丝上七丛一七丛() { }

	internal void 丗与丂丙上丝丒万专() { }

	internal float 且东丆且与三七丂七() { }

	private void 且丟三不下丈一世丞(丆不一一丁与丌丛丝 丘下业三不丘上七下) { }

	private void 丕下丘专丑且丙世专(丆不一一丁与丌丛丝 丘下业三不丘上七下) { }

	private void 世一万专不丆丘丈丅(bool 丁丗世下七丒丑丏丒) { }

	internal void 世丐丈丅丆万业丟丘() { }

	internal void 世丝丂丕丟丅丅与且(丆不一一丁与丌丛丝 丘下业三不丘上七下, bool 东一丟丕上丝丟丛丗, bool 上丏丁且业三世上七 = false) { }

	internal void 世丝丂丕丟丅丅与且(string 丂丟丟三不丘丗三丁, bool 东一丟丕上丝丟丛丗) { }

	internal MainStoreSectionView 世丞且丈丏丁丙与丒() { }

	[CompilerGenerated]
	internal static void 丙丅丘丏丄丘丌丝与(Action<string> 丁丗世下七丒丑丏丒) { }

	private void 丙丅丙七东丁丙不丝(丅丌与丙丏一丞丙专 丙专下丏万丈专丂丗) { }

	private void 业丄不业丑世丞世丒(double 上丛丂业丆七不东丅, 丆不一一丁与丌丛丝 万丒丘丛世丁专丂丝 = null) { }

	private void 丛丅专丛丏上丅丝七(bool 业专丅专丂丙丘丁丐) { }

	private void 丛丅丕丝丄专丐万东(丅丌与丙丏一丞丙专 丙专下丏万丈专丂丗) { }

	[CompilerGenerated]
	internal static void 丛丌丟丕一三丐丛丘(Action<string> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static bool 丛与业下丁不世丂丆() { }

	private void 东丂不丐一一一与与(丅丌与丙丏一丞丙专 丙专下丏万丈专丂丗) { }

	[CompilerGenerated]
	private void 东丗丐七一与三丛丌() { }

	private void 东业不万丞丈丑丆业(string 上丒万丄丅丑丗丅丙) { }

	private void 丝丂不丆丄丐丌三丈(丆不一一丁与丌丛丝 丘下业三不丘上七下) { }

	private bool 丞三丐与丕丁丁丗丑() { }

	[CompilerGenerated]
	internal static void 丞丑丟三专丂不丛上(Action<丅丌与丙丏一丞丙专> 丁丗世下七丒丑丏丒) { }

	internal void 丞世丅丝与万丗且丙() { }

	[CompilerGenerated]
	internal string 丟丏专丏上东且丑不() { }

	private void 丟丛业丟丝七丞丕丞(bool 丞下世丂七专丑丌与 = false) { }

}

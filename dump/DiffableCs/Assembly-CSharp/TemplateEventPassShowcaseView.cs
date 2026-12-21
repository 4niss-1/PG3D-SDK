//Type is in global namespace

internal sealed class TemplateEventPassShowcaseView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<TemplateEventPremiumOfferView> <>9__55_0; //Field offset: 0x8
		public static Converter<UIScrollView, GameObject> <>9__61_0; //Field offset: 0x10
		public static Predicate<七丗丛丁丗与三不万> <>9__78_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal GameObject 一丅上丗一丗丟下丅(UIScrollView scroll) { }

		internal bool 丕上不丂丆上万一丅(七丗丛丁丗与三不万 item) { }

		internal bool 丟不下丙丒不丞丒丏(TemplateEventPremiumOfferView offer) { }

	}

	[CompilerGenerated]
	private sealed class 丌丗丁与下丑一丂东
	{
		public string instantly; //Field offset: 0x10
		public string purchased; //Field offset: 0x18

		public 丌丗丁与下丑一丂东() { }

		internal void 丂丗丈万丕丑丘丝丁(UILabel label) { }

		internal void 世丏丛丈与丏丐三丗(UILabel label) { }

	}

	[CompilerGenerated]
	private sealed class 东丅三东与世一不丅
	{
		public 丗丕一万三丘丏丄丕 promotion; //Field offset: 0x10

		public 东丅三东与世一不丅() { }

		internal bool 丌下世七丁丙丞三与(下丗东丙丑丅丒七与 offer) { }

	}

	private const string 丗专丁丄东丆丕丒下; //Field offset: 0x0
	private const string 三丟丈丌丅世与七七; //Field offset: 0x0
	private const string 不万丂丟丝丐东丗丒; //Field offset: 0x0
	private const string 东丄七专丂丐业丞三; //Field offset: 0x0
	private const string 与下丅专丝且丐丂丙; //Field offset: 0x0
	private const string 丞丝丈丂丏专不不上; //Field offset: 0x0
	[SerializeField]
	private TemplateEventPassRewardCardView cardPrefab; //Field offset: 0x50
	[SerializeField]
	private Transform infoTarget; //Field offset: 0x58
	[Header("Ribbon")]
	[SerializeField]
	private UIScrollView ribbonScroll; //Field offset: 0x60
	[SerializeField]
	private UIGrid ribbonGrid; //Field offset: 0x68
	[SerializeField]
	private GameObject arrowPrev; //Field offset: 0x70
	[SerializeField]
	private GameObject arrowNext; //Field offset: 0x78
	[SerializeField]
	private UIGrid dotsGrid; //Field offset: 0x80
	[SerializeField]
	private UISprite dotTemplate; //Field offset: 0x88
	[SerializeField]
	private string dotActiveSprite; //Field offset: 0x90
	[SerializeField]
	private string dotInactiveSprite; //Field offset: 0x98
	[SerializeField]
	private Color dotInactiveColor; //Field offset: 0xA0
	[SerializeField]
	private UIWidget ribbonDragArea; //Field offset: 0xB0
	[SerializeField]
	private float ribbonScreenMargin; //Field offset: 0xB8
	[SerializeField]
	private float ribbonArrowOffset; //Field offset: 0xBC
	[Header("Tiers")]
	[SerializeField]
	private List<Transform> tierColumnAnchors; //Field offset: 0xC0
	[SerializeField]
	private List<TemplateEventPremiumOfferView> tierViews; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> tierPurchasedMarks; //Field offset: 0xD0
	[SerializeField]
	private List<UILabel> tierPurchasedLabels; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> tierBuyButtons; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> tierDiscountBadges; //Field offset: 0xE8
	[SerializeField]
	private GameObject advancedBonusPlate; //Field offset: 0xF0
	[SerializeField]
	private UILabel advancedBonusLabel; //Field offset: 0xF8
	[SerializeField]
	private GameObject description; //Field offset: 0x100
	[Header("Split")]
	[SerializeField]
	private List<GameObject> splitTierBlocks; //Field offset: 0x108
	[SerializeField]
	private List<GameObject> splitHiddenObjects; //Field offset: 0x110
	[SerializeField]
	private List<UIGrid> splitTierGrids; //Field offset: 0x118
	[SerializeField]
	private List<UILabel> instantlyLabels; //Field offset: 0x120
	[SerializeField]
	private UILabel plusBasicLabel; //Field offset: 0x128
	[SerializeField]
	private List<UIScrollView> splitTierScrolls; //Field offset: 0x130
	[SerializeField]
	private List<UIScrollBar> splitTierScrollBars; //Field offset: 0x138
	private readonly List<TemplateEventPassRewardCardView> 丙不且丂丆丙丄丁丄; //Field offset: 0x140
	private readonly List<List`1<TemplateEventPassRewardCardView>> 下世三丁七丏不丛丆; //Field offset: 0x148
	private readonly List<UISprite> 东丕三丆下与且世丅; //Field offset: 0x150
	private readonly Dictionary<GameObject, Vector3> 丐三世下丏且三丗业; //Field offset: 0x158
	private 一丄与丒丐丌丆万丅 业丁丈丅丑七业丙且; //Field offset: 0x160
	private 世丂丐丑七世一专丛 丑丝丟丘丝与下丝专; //Field offset: 0x168
	private List<下丗东丙丑丅丒七与> 丈万丗专丕丗丏东丌; //Field offset: 0x170
	private float 丟丐丆丘丛丅丅万七; //Field offset: 0x178
	private int 丁丒丑丛万七丄丞丑; //Field offset: 0x17C
	private int 丟丞业丝丗且丝丂七; //Field offset: 0x180
	private Nullable<Single> 世万丗丗丘丐丐丝与; //Field offset: 0x184
	private int 丝丙丑丑丈三万丈业; //Field offset: 0x18C

	internal int 一丐丑专丆上丂丑丅
	{
		internal get { } //Length: 7
	}

	public TemplateEventPassShowcaseView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPurchaseResponseTimeout() { }

	public void U_RibbonNext() { }

	public void U_RibbonPrev() { }

	private static bool 一专丌不丘丙上东七(UILabel 七万丆东丒丂丐丈丂, Transform 丂七东丈丁七丁丁丕, out float 下丅三丑丅丙丛与世, out float 丂丗丄丝丆丑万丝丘) { }

	[CompilerGenerated]
	private bool 一丞丏丆丞丈与与丈(丈与东专丟丌万丗且 丅专丆专丈一丂与且) { }

	private void 丁与丝不七丐上丕丌() { }

	private int 七丘与七丕丁丄东万(List<TemplateEventPassRewardCardView> 丕丅丝不丑丘七丟丑, UIGrid 丏下丕丙丗丐丘丕三, List<七丗丛丁丗与三不万> 丂丅丞一与丆丏丏七) { }

	private List<ValueTuple`2<七丗丛丁丗与三不万, Boolean>> 丄丁与丕丟万丒丛世() { }

	private void 丆丂丏丆丙丑丆丞三(int 丑且丑丛丗丐丛丘丂) { }

	private static void 万七上万丛丝丂世专(UIPanel 丅一下丈上丕丞万万, UIPanel 丏不一丗一丛丙丕丁) { }

	internal void 万丈丘丛丕丞与专丘() { }

	private void 万世丅丟东丐丈丂丙(UIPanel 丅一下丈上丕丞万万, UIPanel 丏不一丗一丛丙丕丁) { }

	internal int 丈丑丙专丘三丆丟上() { }

	private static void 三丂丑丄世丗专丈丝(List<GameObject> 丁丆丁丛丆丐丙丘丑, TemplateEventPremiumOfferView 丗上丑丒丐丗丘丄丅, string 与丐丒丒与专上丕东) { }

	private void 三万丕上丂丑丐丌丑(int 不丞丙七世丌三三丆) { }

	private void 上丌丟下下丅下丙丕() { }

	private void 上专丆丏丞丅丂丂万(int 一丘丟丁丏丐丄丏丕) { }

	private bool 丌上丝下丏与东丙丐(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	private static void 不丄三丕上丐丌不丏(GameObject 丛不丟丛丁丝三丅丅, float 且三业与丅一丐丒丝) { }

	internal void 不不七丌丕上三业万() { }

	private void 不丒丌一丁丂丈与世(int 丄三东丂丘丅丅丄一) { }

	private void 与丅下不丟七丐丘三(上丟丄丂丄一丁丌丘 世丑丁七丞三上丙丌) { }

	private void 与丅与与丈丈与世三() { }

	private void 与丆丅丘丕东万丅丝(上丟丄丂丄一丁丌丘 世丑丁七丞三上丙丌) { }

	private void 丐万丘七丑丒丙上丗(TemplateEventPassRewardCardView 丆丕一不丐三丁丄丌) { }

	private void 丑丅丏丝丆丗丄丟丌(List<TemplateEventPremiumOfferView> 丄一丁丞世丟世三业) { }

	private static void 丑丝万且丝丒丁丕丝(UIPanel 丅一下丈上丕丞万万) { }

	private void 丒丂丄七丒丘丈上丘() { }

	internal void 丒丅丑上丄丌丙专丄(List<TemplateEventPremiumOfferView> 丄一丁丞世丟世三业) { }

	private void 丒丐丏丅丁丒丌业丘() { }

	private void 丒丟万丘世一丂丛丒(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	private void 专丕丒丂丈丒丄丘丟(bool 丒万且丒世万专世丙) { }

	internal void 且七与丈丟丂下且业(int 丄丒丈丘东丞七丘万) { }

	private static T 且七丟丝丕丒丌丞专(List<T> 丁丆丁丛丆丐丙丘丑, int 丑且丑丛丗丐丛丘丂) { }

	internal void 丘丅业丅不丑丟丗丟(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, 世丂丐丑七世一专丛 三下丈丟一丁丘丕丌, List<下丗东丙丑丅丒七与> 与丁丒与丆业不丙丝) { }

	private void 业丞丌丆不七七丑丞(丗丕一万三丘丏丄丕 丐不丝东丟七且不业) { }

	private static void 丛专万世丗不与丕丑(List<GameObject> 丈丙与七不与不丘丛, int 一丗与丕丌丙业三丒) { }

	private void 东业丞上丏东上七下() { }

	private static bool 东丟丌丂丙丘丘与丁(Transform 丗专业丈丝上七丅丆, Transform 丂七东丈丁七丁丁丕, out float 下丅三丑丅丙丛与世) { }

	private static void 丝丟不且万丕丝丆丝(UIScrollView 且下丅丞世丑丌丑丛, UIScrollBar 丞丅上丄丝丅三与丞, float 丂丗丄丝丆丑万丝丘, float 下丅三丑丅丙丛与世) { }

	private void 丟丗与东不一丛丞丙(string 万且丝丅丝专与世丕) { }

	private void 丟丕一丒丗丘下丕丒() { }

	private string 丟丙丁业世丐丙下下() { }

}

namespace Rilisoft;

public class ClanStockWindow : MonoBehaviour, 丘丟万丑下专丂与东, 丐一丟丅丞三下与丌
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__32_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 三丛东世东不丟丘业() { }

	}

	internal class RarityColor
	{
		[SerializeField]
		public Color Color; //Field offset: 0x10
		[SerializeField]
		internal ItemRarity Rarity; //Field offset: 0x20

		public RarityColor() { }

	}

	[CompilerGenerated]
	private sealed class 丈三不丌丂不不丛不
	{
		public Dictionary<丒丛丒丈丈丕丟丑业, String> defFortitems; //Field offset: 0x10
		public ClanStockWindow <>4__this; //Field offset: 0x18

		public 丈三不丌丂不不丛不() { }

		internal bool 丆丐不专不丞丆丅丝(ClanItem t) { }

		internal bool 与万丟丆三丌丑三丌(ClanItem i) { }

	}

	[CompilerGenerated]
	private sealed class 丑世丒丂丈丝丝东丐
	{
		public ItemRarity rarity; //Field offset: 0x10

		public 丑世丒丂丈丝丝东丐() { }

		internal bool 一下丄丒丒丂不丘丒(RarityColor i) { }

	}

	[CompilerGenerated]
	private sealed class 专丒丕不一丅下东与
	{
		public ClanItem i; //Field offset: 0x10

		public 专丒丕不一丅下东与() { }

		internal bool 下万丁丟丘丄丐业七(ClanItem ii) { }

	}

	[CompilerGenerated]
	private static ClanStockWindow <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x0
	[SerializeField]
	[丟世世三下一七丆丄]
	private List<ClanItem> _allItems; //Field offset: 0x20
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x28
	[SerializeField]
	[丟世世三下一七丆丄]
	private List<ClanItem> _existsItems; //Field offset: 0x30
	[SerializeField]
	[丟世世三下一七丆丄]
	private List<ClanItem> _notExistsItems; //Field offset: 0x38
	private bool 丈一丝七世丈丝丈丙; //Field offset: 0x40
	[CompilerGenerated]
	private Action 万丛丆丏丘七丟东丂; //Field offset: 0x48
	[SerializeField]
	private UITable _table; //Field offset: 0x50
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0x58
	[SerializeField]
	private UIWidget _headerFirst; //Field offset: 0x60
	[SerializeField]
	private UIWidget _headerSecond; //Field offset: 0x68
	[SerializeField]
	private UIGrid _gridFirst; //Field offset: 0x70
	[SerializeField]
	private UIGrid _gridSecond; //Field offset: 0x78
	[SerializeField]
	private List<RarityColor> _rarityColors; //Field offset: 0x80
	[SerializeField]
	private UIButton btnFort; //Field offset: 0x88

	public event Action 万丛丆丏丘七丟东丂
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override bool 丁丘东丑丅丙丒丂丘
	{
		 get { } //Length: 35
	}

	internal static ClanStockWindow 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public ClanStockWindow() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丒丂丐丘丂三丅丐丕) { }

	private void Awake() { }

	public override bool get___InterfaceEnabled() { }

	public void HandleOnFortClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void Hide() { }

	public override void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丒丂丐丘丂三丅丐丕) { }

	public void Show() { }

	public override void ShowWindow() { }

	public void U_HideRequest() { }

	private void 丌丛丅世七丞一与丒() { }

	private static int 不丑下丄丝丘丙丛万(ClanItem 丏七业丂丈丙东丆上, ClanItem 丛万下三丐且专丂丆) { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(ClanStockWindow 丒丂丐丘丂三丅丐丕) { }

	private void 丑丘丟丏七丅丁丐世(UIGrid 丏下丕丙丗丐丘丕三, List<ClanItem> 世丟丞丝三丝丗丁丆) { }

	private void 丒丙丝上世丟丙丏丑() { }

	private void 丒丛东丗下丕上丗一(ClanItemView 三下丈丟一丁丘丕丌) { }

	private void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	internal static ClanStockWindow 专丅丈丅丗七一丕丛() { }

	private void 丗丞下且丐下东不丑() { }

	private string 且上东丅万丆不上丟(ClanItem 丂丛且丒且丈上不东) { }

	internal static Color 丕丟三丄丆三丟且东(ItemRarity 丕丆丐专丅一专上专) { }

	private void 东丙丂业丂七且丂下(UIGrid 丏下丕丙丗丐丘丕三, List<ClanItem> 且三专不丗不丄下丙) { }

}

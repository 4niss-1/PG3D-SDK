namespace Rilisoft;

public class ClanStockWindow : MonoBehaviour, 丏丆丑且一三不丌丂, 丛与丆丘世丅丌丛丄
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__32_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 不丂丑丁丄丗一丑与() { }

	}

	public class RarityColor
	{
		[SerializeField]
		public Color Color; //Field offset: 0x10
		[SerializeField]
		internal ItemRarity Rarity; //Field offset: 0x20

		public RarityColor() { }

	}

	[CompilerGenerated]
	private sealed class 丆丙万七万丟丐下丝
	{
		public ClanItem i; //Field offset: 0x10

		public 丆丙万七万丟丐下丝() { }

		internal bool 丄七丐丞丂万且丅东(ClanItem ii) { }

	}

	[CompilerGenerated]
	private sealed class 下丏丗丂丟丘万丅丁
	{
		public Dictionary<世丁丅三丐东七丁丄, string> defFortitems; //Field offset: 0x10
		public ClanStockWindow <>4__this; //Field offset: 0x18

		public 下丏丗丂丟丘万丅丁() { }

		internal bool 下丒三丟丂一丙业丝(ClanItem t) { }

		internal bool 业七世丝丐丄丈且且(ClanItem i) { }

	}

	[CompilerGenerated]
	private sealed class 丌三丌万且世丟上丒
	{
		public ItemRarity rarity; //Field offset: 0x10

		public 丌三丌万且世丟上丒() { }

		internal bool 丟与七丐丕丏丗东丐(RarityColor i) { }

	}

	[CompilerGenerated]
	private static ClanStockWindow <专且丈且下下丏上丂>k__BackingField; //Field offset: 0x0
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private List<ClanItem> _allItems; //Field offset: 0x20
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x28
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private List<ClanItem> _existsItems; //Field offset: 0x30
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private List<ClanItem> _notExistsItems; //Field offset: 0x38
	private bool 丘丄丆丅三丅丂丞丈; //Field offset: 0x40
	[CompilerGenerated]
	private Action 丏丝丛丕七不上一丞; //Field offset: 0x48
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

	public event Action 丏丝丛丕七不上一丞
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丕三与丂丂万下丏丝
	{
		 get { } //Length: 35
	}

	internal static ClanStockWindow 丞丙丞丈东丝丛丅专
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public ClanStockWindow() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丁丗世下七丒丑丏丒) { }

	private void Awake() { }

	public bool get___InterfaceEnabled() { }

	public void HandleOnFortClicked(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	public void Hide() { }

	public void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丁丗世下七丒丑丏丒) { }

	public void Show() { }

	public void ShowWindow() { }

	public void U_HideRequest() { }

	private string 丁与与下丗丟丈丐且(ClanItem 丂一丈七丈丂且丂丑) { }

	private void 丄业且丘丑丒丗丒丙() { }

	private void 丄丛东与丛丐与万丟() { }

	private void 丆一专丝丒丗丄世一() { }

	internal static Color 上丛丛丈丅丁世丝丙(ItemRarity 专丆万丘业世丌专与) { }

	private void 上丞不东上丈丘上且(UIGrid 丈丁丄丞下丌专丁且, List<ClanItem> 丗丄与丛丙丏丂不丆) { }

	[CompilerGenerated]
	internal static ClanStockWindow 与丟丏丏丌丛丟专丝() { }

	[CompilerGenerated]
	private static void 丑下丟东丌丟丕丝丑(ClanStockWindow 丁丗世下七丒丑丏丒) { }

	private static int 世丏丛丗丌丙业专万(ClanItem 丆丏不丘丄丟且丗丁, ClanItem 世丙丂丟丂丂丌七专) { }

	private void 丝丐丙丆丁业丗丟世() { }

	private void 丞业七丐不丐丁专丈(ClanItemView 丒丗丏丂丌丌丘丟丌) { }

	private void 丟上东不专丞上七丒(UIGrid 丈丁丄丞下丌专丁且, List<ClanItem> 丒丑丐丐丙三丙丐丅) { }

}

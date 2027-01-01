//Type is in global namespace

public class EndlessScroll : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丕丗丐丈专丂三东丘
	{
		public int index; //Field offset: 0x10
		public EndlessScroll <>4__this; //Field offset: 0x18

		public 丕丗丐丈专丂三东丘() { }

		internal bool 丂丞丆丈世丌东丛万(EndlessScrollCell x) { }

		internal bool 东不专丌世丛且不东(EndlessScrollCell x) { }

	}

	public delegate 丘丈丅丝丈丒丟丑东
	{

		public 丘丈丅丝丈丒丟丑东(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(EndlessScrollCell 世丘丂且丄丗一七世, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual bool EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual bool Invoke(EndlessScrollCell 世丘丂且丄丗一七世) { }

	}

	[CompilerGenerated]
	private Action<EndlessScrollCell> 丕丈上丝一丂一一丘; //Field offset: 0x20
	[CompilerGenerated]
	private Action<int> 丘一丛丄丞丞丆丌丙; //Field offset: 0x28
	public MiniPoolMonoBehaviour miniPool; //Field offset: 0x30
	public EndlessScrollBar endlessScrollBar; //Field offset: 0x38
	public EndlessScrollCell cellExample; //Field offset: 0x40
	public UIPanel panel; //Field offset: 0x48
	public UIScrollView scroll; //Field offset: 0x50
	public Transform topBoundGO; //Field offset: 0x58
	public Transform bottomBoundGO; //Field offset: 0x60
	public int cellSize; //Field offset: 0x68
	public int cellCountInRow; //Field offset: 0x6C
	public float scrollOnLastRowValue; //Field offset: 0x70
	public float boundsOffsetFactor; //Field offset: 0x74
	public int additionalRows; //Field offset: 0x78
	private int 丈丑业与丑丂丛丂丝; //Field offset: 0x7C
	private int 丗与丘世丞丝丈丌上; //Field offset: 0x80
	private int 且丗下丄丝丄专不丂; //Field offset: 0x84
	private int 丟且丂丘三丝丗且丟; //Field offset: 0x88
	public List<EndlessScrollCell> cellsList; //Field offset: 0x90
	public Dictionary<Transform, EndlessScrollCell> cellsDictinary; //Field offset: 0x98
	private int 三丂丅一下与丒专业; //Field offset: 0xA0
	public 丘丈丅丝丈丒丟丑东 canSelectDelegate; //Field offset: 0xA8

	public event Action<EndlessScrollCell> 丕丈上丝一丂一一丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<int> 丘一丛丄丞丞丆丌丙
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public int 丁七丌丂万丗七丕一
	{
		 get { } //Length: 7
	}

	public int 丐丘丁丑专丐丞丈丏
	{
		 get { } //Length: 171
	}

	public int 且丁丙丆世丈业丗上
	{
		 get { } //Length: 7
	}

	public int 且丆丑丒下业下不丟
	{
		 get { } //Length: 7
	}

	public EndlessScroll() { }

	[CompilerGenerated]
	public void add_onSelectCell(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onUpdateCell(Action<EndlessScrollCell> 丁丗世下七丒丑丏丒) { }

	public void Clear() { }

	public int get_CurrentMaxIndex() { }

	public int get_CurrentMinIndex() { }

	public int get_ItemsCount() { }

	public int get_visibleRows() { }

	public EndlessScrollCell GetSelectedCell() { }

	public int GetSelectedIndex() { }

	public void Init(int 丟三丏丆上丌丏丌丂, int 不丕一专丟不丈一丟 = 0, bool 丁丟丅业丅丕丆丆丟 = true) { }

	[CompilerGenerated]
	public void remove_onSelectCell(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onUpdateCell(Action<EndlessScrollCell> 丁丗世下七丒丑丏丒) { }

	public void SetBounds(float 丆丈丏丝丕丌丟丟丅) { }

	public void SetSelected(int 丒丐丑万丝丗七丕丑) { }

	public void ToCell(int 丒丐丑万丝丗七丕丑) { }

	public void ToEnd() { }

	public void ToStart() { }

	public void UpdateCells() { }

	private void 七三三丈丆丛与丕且(EndlessScrollCell 世丘丂且丄丗一七世, int 丝丄丟丂一东不东丅) { }

	internal void 丆丒丁丏下七丕且三() { }

	private void 丆丟三丒专丑丘万下() { }

	private void 万七丅三业一丟上万() { }

	private void 下丙丌与丅丟丁丘下(UIPanel 丘业丟丏丕丕丟丙与) { }

	private void 与专丝丏丅丟一丘三(int 不丕一专丟不丈一丟 = 0, bool 丏丘三丅丁丟业丘丆 = true) { }

	private int 丑与业不且丈不丗丈(int 丒丐丑万丝丗七丕丑) { }

	private void 且专下万专丈专丆专(EndlessScrollCell 世丘丂且丄丗一七世) { }

	private void 丕丘三三丕七下丞丕(int 丒丈丕丁丒丕下丘丞, int 丕丏专丅丞丞丅万丘) { }

	private EndlessScrollCell 东丕一七丒丏丄丗丛() { }

	private int 丝专七一丗业丑丏不(int 丒丐丑万丝丗七丕丑) { }

	private void 丟上万丆丏下三七丏(EndlessScrollCell 世丘丂且丄丗一七世) { }

	private int 丟丕万丅丛丐丐丑丂(bool 三丙丕上不丏一丝丕) { }

	[CompilerGenerated]
	private bool 丟丕下三且丐丕三三(EndlessScrollCell 丈丘专丁丒万丄丒丝) { }

}

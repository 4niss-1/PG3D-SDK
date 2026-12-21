//Type is in global namespace

public class EndlessScroll : MonoBehaviour
{
	internal sealed class 丌丄丄丑三丕东丒且 : MulticastDelegate
	{

		public 丌丄丄丑三丕东丒且(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(EndlessScrollCell 世上丑丅丛七丏七丂, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override bool EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override bool Invoke(EndlessScrollCell 世上丑丅丛七丏七丂) { }

	}

	[CompilerGenerated]
	private sealed class 丘丂丑七丗丘丞丁丄
	{
		public int index; //Field offset: 0x10
		public EndlessScroll <>4__this; //Field offset: 0x18

		public 丘丂丑七丗丘丞丁丄() { }

		internal bool 不丐丄丛丒丌丈丄丙(EndlessScrollCell x) { }

		internal bool 且丛丂业三丄丝上且(EndlessScrollCell x) { }

	}

	[CompilerGenerated]
	private Action<EndlessScrollCell> 丏丌丌丟且丂丞专一; //Field offset: 0x20
	[CompilerGenerated]
	private Action<Int32> 一丐专丄丕万三丕丟; //Field offset: 0x28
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
	private int 三丟丕世丌丆丘一丏; //Field offset: 0x7C
	private int 三丛与丒丂一丞丌丂; //Field offset: 0x80
	private int 丞东丛丑与丗丝与丙; //Field offset: 0x84
	private int 七丗丙丑丛丙丄丛丅; //Field offset: 0x88
	public List<EndlessScrollCell> cellsList; //Field offset: 0x90
	public Dictionary<Transform, EndlessScrollCell> cellsDictinary; //Field offset: 0x98
	private int 万丗丑丗丁业三万丑; //Field offset: 0xA0
	public 丌丄丄丑三丕东丒且 canSelectDelegate; //Field offset: 0xA8

	public event Action<Int32> 一丐专丄丕万三丕丟
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<EndlessScrollCell> 丏丌丌丟且丂丞专一
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public int 七丕一丏专下丑七世
	{
		 get { } //Length: 171
	}

	public int 与丗上不丝丂丕一丑
	{
		 get { } //Length: 7
	}

	public int 丏专丒丌下不丐丗丄
	{
		 get { } //Length: 7
	}

	public int 丘丈且三丈且与丟丗
	{
		 get { } //Length: 7
	}

	public EndlessScroll() { }

	[CompilerGenerated]
	public void add_onSelectCell(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_onUpdateCell(Action<EndlessScrollCell> 丒丂丐丘丂三丅丐丕) { }

	public void Clear() { }

	public int get_CurrentMaxIndex() { }

	public int get_CurrentMinIndex() { }

	public int get_ItemsCount() { }

	public int get_visibleRows() { }

	public EndlessScrollCell GetSelectedCell() { }

	public int GetSelectedIndex() { }

	public void Init(int 丞丝丞与专世丞七丞, int 丝丞下丈丒万专丞专 = 0, bool 丟上丝丑丙业丝丆丛 = true) { }

	[CompilerGenerated]
	public void remove_onSelectCell(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onUpdateCell(Action<EndlessScrollCell> 丒丂丐丘丂三丅丐丕) { }

	public void SetBounds(float 专东三丐专丒丛与丗) { }

	public void SetSelected(int 丄三东丂丘丅丅丄一) { }

	public void ToCell(int 丄三东丂丘丅丅丄一) { }

	public void ToEnd() { }

	public void ToStart() { }

	public void UpdateCells() { }

	private void 丁三一三丘丌与丝丅(EndlessScrollCell 世上丑丅丛七丏七丂) { }

	private int 丁丕七上三三下丑丁(int 丄三东丂丘丅丅丄一) { }

	private EndlessScrollCell 丅东一万与丝丁丄世() { }

	private int 三丗下七丛三丒丟七(bool 丁丕丏丕丘世丈不世) { }

	private void 上万不丒七丒丆丒七(EndlessScrollCell 世上丑丅丛七丏七丂) { }

	private void 不丐丘丆与丅与丘三(int 丒与丐丛不丝丁丘世, int 万且丂七丝丞丙与且) { }

	private void 与丅丟丒世东万专丘(EndlessScrollCell 世上丑丅丛七丏七丂, int 且丝丐丁丈丟一丅丒) { }

	private void 丏丑世丁丐丐丈万业() { }

	private void 专丈七三丁七不丑丝() { }

	private void 专专丏与业丆丆丝且(UIPanel 丂丟上下丏不丝丒一) { }

	[CompilerGenerated]
	private bool 丕丑丕丛业丐丌下丝(EndlessScrollCell 且三业与丅一丐丒丝) { }

	private int 世丂丑丛丏丁上丌一(int 丄三东丂丘丅丅丄一) { }

	private void 丙上业丗且丗专丄世(int 丝丞下丈丒万专丞专 = 0, bool 丑丗丂丙丞且丁丙丁 = true) { }

	internal void 丟丆丟丝上七上丆丝() { }

}

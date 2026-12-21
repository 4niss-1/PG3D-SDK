//Type is in global namespace

public class EndlessScrollDynamic : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EndlessScrollCellDynamic, Int32> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丄丂丘丐三丞丘丑丂(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private Action<EndlessScrollCellDynamic> 丏丌丌丟且丂丞专一; //Field offset: 0x20
	[CompilerGenerated]
	private Action<Int32> 一丐专丄丕万三丕丟; //Field offset: 0x28
	[CompilerGenerated]
	private Action 丑与丐业丝丝丆万丆; //Field offset: 0x30
	[CompilerGenerated]
	private Action 且不一丘丒七七且丝; //Field offset: 0x38
	[CompilerGenerated]
	private Action 七且丅丐丘万丘丂与; //Field offset: 0x40
	public MiniPoolMonoBehaviour miniPool; //Field offset: 0x48
	public Transform cellHolder; //Field offset: 0x50
	public Transform poolHolder; //Field offset: 0x58
	public EndlessScrollBar endlessScrollBar; //Field offset: 0x60
	public EndlessScrollCellDynamic cellExample; //Field offset: 0x68
	public UIPanel panel; //Field offset: 0x70
	public UIScrollView scroll; //Field offset: 0x78
	public Transform topBoundGO; //Field offset: 0x80
	public Transform bottomBoundGO; //Field offset: 0x88
	public float boundOffset; //Field offset: 0x90
	public int spacing; //Field offset: 0x94
	public List<EndlessScrollCellDynamic> cellsList; //Field offset: 0x98
	public Dictionary<Transform, EndlessScrollCellDynamic> cellsDictinary; //Field offset: 0xA0
	private int 三丛与丒丂一丞丌丂; //Field offset: 0xA8
	public int cellsCount; //Field offset: 0xAC
	private int 丞东丛丑与丗丝与丙; //Field offset: 0xB0
	private int 七丗丙丑丛丙丄丛丅; //Field offset: 0xB4
	[SerializeField]
	private bool useCustomInitialPosition; //Field offset: 0xB8
	[SerializeField]
	private Vector3 initialPosition; //Field offset: 0xBC
	private Vector3 上丞专丞万丞下丞丝; //Field offset: 0xC8
	private int 万丗丑丗丁业三万丑; //Field offset: 0xD4
	public int scrollToTest; //Field offset: 0xD8

	public event Action<Int32> 一丐专丄丕万三丕丟
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action 七且丅丐丘万丘丂与
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<EndlessScrollCellDynamic> 丏丌丌丟且丂丞专一
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action 丑与丐业丝丝丆万丆
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 且不一丘丒七七且丝
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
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

	public EndlessScrollDynamic() { }

	[CompilerGenerated]
	public void add_onPanelMoving(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_onSelectCell(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_onUpdateCell(Action<EndlessScrollCellDynamic> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OnWrapBack(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OnWrapForward(Action 丒丂丐丘丂三丅丐丕) { }

	public void Clear() { }

	public int get_CurrentMaxIndex() { }

	public int get_CurrentMinIndex() { }

	public int get_ItemsCount() { }

	public EndlessScrollCellDynamic GetCellByIndex(int 丄三东丂丘丅丅丄一) { }

	public int GetSelected() { }

	public float GetWorldHalfSize(UIWidget 业丑三丂丕丄与下世) { }

	public float GetWorldSize(UIWidget 业丑三丂丕丄与下世) { }

	public void Init(int 丞丝丞与专世丞七丞, int 丝丞下丈丒万专丞专 = 0) { }

	private void LateUpdate() { }

	[CompilerGenerated]
	public void remove_onPanelMoving(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onSelectCell(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onUpdateCell(Action<EndlessScrollCellDynamic> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OnWrapBack(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OnWrapForward(Action 丒丂丐丘丂三丅丐丕) { }

	[ContextMenu("Scroll To Test")]
	public void ScrollToTest() { }

	public void SetBounds() { }

	public void SetCountAndMoveIndexes(int 丞丝丞与专世丞七丞, bool 丌不丞丙世丄丕丆业) { }

	public void SetCountFromIndex(int 丞丝丞与专世丞七丞, int 丂东丛丂丑丂丒丄丄) { }

	public void SetSelected(int 丄三东丂丘丅丅丄一) { }

	public void ToCell(int 丄三东丂丘丅丅丄一) { }

	public void ToEnd() { }

	public void ToStart() { }

	public void UpdateCells() { }

	private void 丁三一三丘丌与丝丅(EndlessScrollCellDynamic 世上丑丅丛七丏七丂) { }

	private EndlessScrollCellDynamic 丅东一万与丝丁丄世() { }

	private void 上万不丒七丒丆丒七(EndlessScrollCellDynamic 世上丑丅丛七丏七丂) { }

	private void 不丐丘丆与丅与丘三(int 丒与丐丛不丝丁丘世) { }

	private void 与丅丟丒世东万专丘(EndlessScrollCellDynamic 世上丑丅丛七丏七丂, int 且丝丐丁丈丟一丅丒) { }

	internal void 与丗丌不一三丑一三() { }

	internal void 丏丑世丁丐丐丈万业() { }

	internal void 专丈七三丁七不丑丝() { }

	[CompilerGenerated]
	private bool 且丁丗上丆东世不丟(EndlessScrollCellDynamic 且三业与丅一丐丒丝) { }

	internal void 丙上业丗且丗专丄世(int 丝丞下丈丒万专丞专 = 0, bool 丑丗丂丙丞且丁丙丁 = true) { }

	[CompilerGenerated]
	private bool 业丒丘丌世上丄丐丗(EndlessScrollCellDynamic 且三业与丅一丐丒丝) { }

}

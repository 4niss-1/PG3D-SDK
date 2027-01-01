//Type is in global namespace

public class EndlessScrollDynamic : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EndlessScrollCellDynamic, int> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丈丙七丝丞丁丄丞一(EndlessScrollCellDynamic x) { }

	}

	[CompilerGenerated]
	private Action<EndlessScrollCellDynamic> 丕丈上丝一丂一一丘; //Field offset: 0x20
	[CompilerGenerated]
	private Action<int> 丘一丛丄丞丞丆丌丙; //Field offset: 0x28
	[CompilerGenerated]
	private Action 丆丘与丁丄丒丗上且; //Field offset: 0x30
	[CompilerGenerated]
	private Action 不丝丑丂丑丂万丕丛; //Field offset: 0x38
	[CompilerGenerated]
	private Action 世上丕丘不一东业丂; //Field offset: 0x40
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
	private int 丗与丘世丞丝丈丌上; //Field offset: 0xA8
	public int cellsCount; //Field offset: 0xAC
	private int 且丗下丄丝丄专不丂; //Field offset: 0xB0
	private int 丟且丂丘三丝丗且丟; //Field offset: 0xB4
	[SerializeField]
	private bool useCustomInitialPosition; //Field offset: 0xB8
	[SerializeField]
	private Vector3 initialPosition; //Field offset: 0xBC
	private Vector3 业丗丒丐一丟丆一丕; //Field offset: 0xC8
	private int 三丂丅一下与丒专业; //Field offset: 0xD4
	public int scrollToTest; //Field offset: 0xD8

	public event Action 丆丘与丁丄丒丗上且
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 不丝丑丂丑丂万丕丛
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action<EndlessScrollCellDynamic> 丕丈上丝一丂一一丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action 世上丕丘不一东业丂
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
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

	public int 且丁丙丆世丈业丗上
	{
		 get { } //Length: 7
	}

	public int 且丆丑丒下业下不丟
	{
		 get { } //Length: 7
	}

	public EndlessScrollDynamic() { }

	[CompilerGenerated]
	public void add_onPanelMoving(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onSelectCell(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onUpdateCell(Action<EndlessScrollCellDynamic> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnWrapBack(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnWrapForward(Action 丁丗世下七丒丑丏丒) { }

	public void Clear() { }

	public int get_CurrentMaxIndex() { }

	public int get_CurrentMinIndex() { }

	public int get_ItemsCount() { }

	public EndlessScrollCellDynamic GetCellByIndex(int 丒丐丑万丝丗七丕丑) { }

	public int GetSelected() { }

	public float GetWorldHalfSize(UIWidget 丐丑不丛丑丗丙丄不) { }

	public float GetWorldSize(UIWidget 丐丑不丛丑丗丙丄不) { }

	public void Init(int 丟三丏丆上丌丏丌丂, int 不丕一专丟不丈一丟 = 0) { }

	private void LateUpdate() { }

	[CompilerGenerated]
	public void remove_onPanelMoving(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onSelectCell(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onUpdateCell(Action<EndlessScrollCellDynamic> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnWrapBack(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnWrapForward(Action 丁丗世下七丒丑丏丒) { }

	[ContextMenu("Scroll To Test")]
	public void ScrollToTest() { }

	public void SetBounds() { }

	public void SetCountAndMoveIndexes(int 丟三丏丆上丌丏丌丂, bool 下丑不丏丑丂丒丆万) { }

	public void SetCountFromIndex(int 丟三丏丆上丌丏丌丂, int 丌下丌丞万丒七业七) { }

	public void SetSelected(int 丒丐丑万丝丗七丕丑) { }

	public void ToCell(int 丒丐丑万丝丗七丕丑) { }

	public void ToEnd() { }

	public void ToStart() { }

	public void UpdateCells() { }

	private void 七三三丈丆丛与丕且(EndlessScrollCellDynamic 世丘丂且丄丗一七世, int 丝丄丟丂一东不东丅) { }

	internal void 丆丈丂丞丆且丕丌下() { }

	internal void 丆丟三丒专丑丘万下() { }

	internal void 万七丅三业一丟上万() { }

	internal void 与专丝丏丅丟一丘三(int 不丕一专丟不丈一丟 = 0, bool 丏丘三丅丁丟业丘丆 = true) { }

	[CompilerGenerated]
	private bool 丗专丅与丁丌丑与丁(EndlessScrollCellDynamic 丈丘专丁丒万丄丒丝) { }

	private void 且专下万专丈专丆专(EndlessScrollCellDynamic 世丘丂且丄丗一七世) { }

	private void 丕丘三三丕七下丞丕(int 丒丈丕丁丒丕下丘丞) { }

	[CompilerGenerated]
	private bool 业丑丙丛丗丙上三丛(EndlessScrollCellDynamic 丈丘专丁丒万丄丒丝) { }

	private EndlessScrollCellDynamic 东丕一七丒丏丄丗丛() { }

	private void 丟上万丆丏下三七丏(EndlessScrollCellDynamic 世丘丂且丄丗一七世) { }

}

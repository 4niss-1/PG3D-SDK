namespace PGCompany;

[RequireComponent(typeof(UIWrapContent))]
public class DynamicStringWrapGrid : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 世丘业且丟且丂丝东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float value; //Field offset: 0x20
		public DynamicStringWrapGrid <>4__this; //Field offset: 0x28
		public float speedItemsPerSec; //Field offset: 0x30
		private float <remainedScrollValue>5__2; //Field offset: 0x34

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 世丘业且丟且丂丝东(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private GameObject baseViewItem; //Field offset: 0x20
	private bool 且丑丄丘丒七世丌丕; //Field offset: 0x28
	private IList<String> 世丌丏丞丞丁且丟丗; //Field offset: 0x30
	private float 上且丂丝丕丌丑丅丄; //Field offset: 0x38
	private bool 丟丅丙丕丄一丐丆丟; //Field offset: 0x3C
	[Header("Scroll Debug")]
	public int itemIndexToCenterFromContextMenu; //Field offset: 0x40
	[SerializeField]
	[Space(10)]
	private int itemsCount; //Field offset: 0x44
	[SerializeField]
	internal DynamicWrapScrollBar scrollBar; //Field offset: 0x48
	private bool 与丈业丐丐丝三万丕; //Field offset: 0x50
	private float 丕丐且且专丘一丈业; //Field offset: 0x54
	private int 丙下丐丈丝丈丂七丞; //Field offset: 0x58
	[Header("Scaling")]
	[SerializeField]
	internal bool scaleWidth; //Field offset: 0x5C
	[SerializeField]
	private float scalingWidthValue; //Field offset: 0x60
	[Space(10)]
	public bool disableDragIfFits; //Field offset: 0x64
	public bool unlimitedContent; //Field offset: 0x65
	[Space(10)]
	private float 且上丁丄不专丞丘丅; //Field offset: 0x68
	[SerializeField]
	internal UIScrollView scrollView; //Field offset: 0x70
	[CompilerGenerated]
	private List<DynamicStringWrapGridItem> <不丂一丛丝丏丘丁万>k__BackingField; //Field offset: 0x78
	private Coroutine 丐丆丁一丝丐丄一且; //Field offset: 0x80
	public float smoothScrollSpeed; //Field offset: 0x88
	private bool 七丛业世七专下丞丒; //Field offset: 0x8C
	[CompilerGenerated]
	private UIWrapContent <丗且丘丁丆不丆上丁>k__BackingField; //Field offset: 0x90
	private bool 业丗丂丆丈且丌一七; //Field offset: 0x98
	internal bool 丕丑丕丟万七七丌东; //Field offset: 0x99

	public private UIWrapContent 丅不丅世万丁丙丄丑
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public int 万丞丘七专上丁丛丏
	{
		 get { } //Length: 4
	}

	public UIScrollView 不丒丙丞与下丑专丌
	{
		 get { } //Length: 5
	}

	internal int 不丙三七丑不丂丒丅
	{
		internal get { } //Length: 75
	}

	public private List<DynamicStringWrapGridItem> 丘丟东丅丑一不丐丏
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool 业七下业三丆丞东丝
	{
		 get { } //Length: 12
	}

	public DynamicStringWrapGrid() { }

	public void AddContentInner(string 丂丛且丒且丈上不东) { }

	public void AddContentItem(string 丂丛且丒且丈上不东) { }

	private void Awake() { }

	[ContextMenu("Center on item")]
	public void CenterOnItemContext() { }

	[ContextMenu("Center on item smooth relative")]
	public void CenterOnItemSmoothRelativeContext() { }

	[CompilerGenerated]
	public List<DynamicStringWrapGridItem> get_GridItems() { }

	public bool get_isScrollingSmoothNow() { }

	public int get_ScaledItemWidth() { }

	public UIScrollView get_ScrollView() { }

	[CompilerGenerated]
	public UIWrapContent get_wrapContent() { }

	public int GetItemContentIndex(string 丟一丛万丐丐丛三丟) { }

	private void LateUpdate() { }

	public void ScrollFromStart(float 丒丂丐丘丂三丅丐丕, bool 丒不丐七丂七丕丐丑) { }

	public void ScrollToCenterOnItem(int 一丒且七万丞丞三丛) { }

	public void ScrollToCenterOnItem(string 上世丕业下与丝万七) { }

	public void ScrollToCenterOnItemSmoothBySpeed(int 一丒且七万丞丞三丛, float 丒业丟丌专丝丝三丌) { }

	public void ScrollToCenterOnItemSmoothByTime(int 一丒且七万丞丞三丛, float 下丕万丁东丛丗七东) { }

	public void ScrollToEndOnItem(int 一丒且七万丞丞三丛) { }

	public void SetContent(IList<String> 且三专不丗不丄下丙, bool 七业三东丟丅七一丑 = false) { }

	public void UpdateContent(IList<String> 且三专不丗不丄下丙) { }

	public void UpdateViewItem(DynamicStringWrapGridItem 丒丕丅且丁丂七丌丆) { }

	[CompilerGenerated]
	private void 丂业丆业世丐丐丕专(UIWrapContent 丒丂丐丘丂三丅丐丕) { }

	private void 丄丁一丒一丅业丝丒() { }

	private void 丅万丐丌丈业丒且与(GameObject 东丂东下丂与下丂与, int 与丄丂丐丐丁丞万丆, int 丘丏丙万东丆万下与) { }

	private int 丅丝七上丏丘专业丄() { }

	private float 丆一丌三七三东且三(float 一丆业丛一三万丒业, int 一丒且七万丞丞三丛) { }

	[CompilerGenerated]
	private void 丆丏丙丆丒专丁丕东(List<DynamicStringWrapGridItem> 丒丂丐丘丂三丅丐丕) { }

	internal int 三丅丒一丘丕与东丅() { }

	private bool 三丐不丏下业丙丘丑() { }

	private float 丑万业丒丆三上上丟(float 一丆业丛一三万丒业, int 一丒且七万丞丞三丛) { }

	[CompilerGenerated]
	private bool 丘丛丞业丙丈丅丒丌() { }

	[IteratorStateMachine(typeof(世丘业且丟且丂丝东))]
	private IEnumerator 丝丛一丏丁丟世丕丒(float 丒丂丐丘丂三丅丐丕, float 丒业丟丌专丝丝三丌) { }

}

namespace PGCompany;

[RequireComponent(typeof(UIWrapContent))]
public class DynamicStringWrapGrid : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 三七丈丑丕与丟世丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float value; //Field offset: 0x20
		public DynamicStringWrapGrid <>4__this; //Field offset: 0x28
		public float speedItemsPerSec; //Field offset: 0x30
		private float <remainedScrollValue>5__2; //Field offset: 0x34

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
		public 三七丈丑丕与丟世丘(int <>1__state) { }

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

	[SerializeField]
	private GameObject baseViewItem; //Field offset: 0x20
	private bool 万丗下一万下丏丂丑; //Field offset: 0x28
	private IList<string> 不世丒丄且业世丞丒; //Field offset: 0x30
	private float 丛丘丛下世三下丟上; //Field offset: 0x38
	private bool 丛丗下丒丅丟丏丗丁; //Field offset: 0x3C
	[Header("Scroll Debug")]
	public int itemIndexToCenterFromContextMenu; //Field offset: 0x40
	[SerializeField]
	[Space(10)]
	private int itemsCount; //Field offset: 0x44
	[SerializeField]
	internal DynamicWrapScrollBar scrollBar; //Field offset: 0x48
	private bool 丆丙丂丈业丙丙丆丈; //Field offset: 0x50
	private float 七上丈丞丙下不丏丞; //Field offset: 0x54
	private int 丒丟丑丗下丟七不丞; //Field offset: 0x58
	[Header("Scaling")]
	[SerializeField]
	internal bool scaleWidth; //Field offset: 0x5C
	[SerializeField]
	private float scalingWidthValue; //Field offset: 0x60
	[Space(10)]
	public bool disableDragIfFits; //Field offset: 0x64
	public bool unlimitedContent; //Field offset: 0x65
	[Space(10)]
	private float 丙丁一东东丛一丄且; //Field offset: 0x68
	[SerializeField]
	internal UIScrollView scrollView; //Field offset: 0x70
	[CompilerGenerated]
	private List<DynamicStringWrapGridItem> <丈丂丕丒丕东丌丂丐>k__BackingField; //Field offset: 0x78
	private Coroutine 世不丞丏丛丛丑丐丟; //Field offset: 0x80
	public float smoothScrollSpeed; //Field offset: 0x88
	private bool 七丞一不丅丂上与下; //Field offset: 0x8C
	[CompilerGenerated]
	private UIWrapContent <丝一丅丅上丞下不与>k__BackingField; //Field offset: 0x90
	private bool 丌下上丌丈丒丟上丂; //Field offset: 0x98
	internal bool 丂丕世下丁且丂与丘; //Field offset: 0x99

	public UIScrollView 一丛丏丏丙丑万丈且
	{
		 get { } //Length: 5
	}

	public UIWrapContent 丆丈一丒上丛业丌一
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool 丈丑世七丝丆丈丝一
	{
		 get { } //Length: 12
	}

	public int 丌丐三东与上万丛万
	{
		 get { } //Length: 4
	}

	public List<DynamicStringWrapGridItem> 丌丗丞丝丂三东与丛
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal int 与丝丐丐不丅丝丝丑
	{
		 get { } //Length: 75
	}

	public DynamicStringWrapGrid() { }

	public void AddContentInner(string 丂一丈七丈丂且丂丑) { }

	public void AddContentItem(string 丂一丈七丈丂且丂丑) { }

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

	public int GetItemContentIndex(string 丞丑专丝业丝丆丈东) { }

	private void LateUpdate() { }

	public void ScrollFromStart(float 丁丗世下七丒丑丏丒, bool 下且丑上丈丂丌万丑) { }

	public void ScrollToCenterOnItem(string 丕丟业丆与下东丞与) { }

	public void ScrollToCenterOnItem(int 丈丘上业丄万丅丄丄) { }

	public void ScrollToCenterOnItemSmoothBySpeed(int 丈丘上业丄万丅丄丄, float 东丏丟丙世丘与专三) { }

	public void ScrollToCenterOnItemSmoothByTime(int 丈丘上业丄万丅丄丄, float 一一上丝七丕世丄万) { }

	public void ScrollToEndOnItem(int 丈丘上业丄万丅丄丄) { }

	public void SetContent(IList<string> 丒丑丐丐丙三丙丐丅, bool 丒与专丛丞丛丞且丏 = false) { }

	public void UpdateContent(IList<string> 丒丑丐丐丙三丙丐丅) { }

	public void UpdateViewItem(DynamicStringWrapGridItem 丕与三七且丌丟业世) { }

	[CompilerGenerated]
	private void 丂丆与丙专业丂丌丁(List<DynamicStringWrapGridItem> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private bool 七丅丙七丙丐一丏丒() { }

	private void 七万丒丈与丗丅不上() { }

	private float 三七且丞丄丂丌世万(float 丐丞丗上上世丙且丘, int 丈丘上业丄万丅丄丄) { }

	private int 三丘业不丟丅与东与() { }

	private void 上丂丆丑丐丗丈丑一(GameObject 七丙丛丕丘七且丒不, int 丙丏万丕丙丕丕丆丄, int 下丘丙丙业丝丗丛丙) { }

	internal int 丏一与且丙不万丄丂() { }

	private bool 专下丘下世上丞业丑() { }

	[IteratorStateMachine(typeof(三七丈丑丕与丟世丘))]
	private IEnumerator 世丈七三丙丝丁下且(float 丁丗世下七丒丑丏丒, float 东丏丟丙世丘与专三) { }

	[CompilerGenerated]
	private void 丛不丝与丛丂万上丙(UIWrapContent 丁丗世下七丒丑丏丒) { }

	private float 丛丗丙丛丒丟丘东万(float 丐丞丗上上世丙且丘, int 丈丘上业丄万丅丄丄) { }

}

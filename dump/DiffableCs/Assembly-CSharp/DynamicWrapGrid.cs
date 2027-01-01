//Type is in global namespace

[RequireComponent(typeof(UIWrapContent))]
public class DynamicWrapGrid : MonoBehaviour, 丙丏丗世丁丝丄丒世
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynamicWrapGridItem, object> <>9__55_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object 与丏世丏丒丛丝上丘(DynamicWrapGridItem x) { }

	}

	[CompilerGenerated]
	private sealed class 业三业上丅丆万丘三 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float value; //Field offset: 0x20
		public DynamicWrapGrid <>4__this; //Field offset: 0x28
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
		public 业三业上丅丆万丘三(int <>1__state) { }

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
	private List<object> 不世丒丄且业世丞丒; //Field offset: 0x30
	private float 丛丘丛下世三下丟上; //Field offset: 0x38
	private bool 丛丗下丒丅丟丏丗丁; //Field offset: 0x3C
	[Header("Scroll Debug")]
	public int itemIndexToCenterFromContextMenu; //Field offset: 0x40
	public float scrollByValueFromTop; //Field offset: 0x44
	[SerializeField]
	[Space(10)]
	private int itemsCount; //Field offset: 0x48
	private bool 丆丙丂丈业丙丙丆丈; //Field offset: 0x4C
	[HideInInspector]
	public bool allowNegativeIndices; //Field offset: 0x4D
	private float 七上丈丞丙下不丏丞; //Field offset: 0x50
	private int 丒丟丑丗下丟七不丞; //Field offset: 0x54
	[Header("Scaling")]
	[SerializeField]
	internal bool scaleWidth; //Field offset: 0x58
	[SerializeField]
	private float scalingWidthValue; //Field offset: 0x5C
	[Space(10)]
	public bool disableDragIfFits; //Field offset: 0x60
	public bool unlimitedContent; //Field offset: 0x61
	[Space(10)]
	private float 丙丁一东东丛一丄且; //Field offset: 0x64
	[SerializeField]
	private UIScrollView scrollView; //Field offset: 0x68
	[CompilerGenerated]
	private List<DynamicWrapGridItem> <丈丂丕丒丕东丌丂丐>k__BackingField; //Field offset: 0x70
	private Coroutine 世不丞丏丛丛丑丐丟; //Field offset: 0x78
	public float smoothScrollSpeed; //Field offset: 0x80
	private bool 七丞一不丅丂上与下; //Field offset: 0x84
	[CompilerGenerated]
	private UIWrapContent <丝一丅丅上丞下不与>k__BackingField; //Field offset: 0x88
	private bool 丌下上丌丈丒丟上丂; //Field offset: 0x90

	public UIScrollView 一丛丏丏丙丑万丈且
	{
		 get { } //Length: 5
	}

	public List<object> 丅丆丞三世且丅三丐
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
		 get { } //Length: 9
	}

	public int 丌丐三东与上万丛万
	{
		 get { } //Length: 4
	}

	public List<DynamicWrapGridItem> 丌丗丞丝丂三东与丛
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int 与丝丐丐不丅丝丝丑
	{
		 get { } //Length: 61
	}

	public DynamicWrapGrid() { }

	private void Awake() { }

	[ContextMenu("Center on item")]
	public void CenterOnItemContext() { }

	[ContextMenu("Center on item smooth relative")]
	public void CenterOnItemSmoothRelativeContext() { }

	public int get_ContentCount() { }

	public List<object> get_ContentList() { }

	[CompilerGenerated]
	public List<DynamicWrapGridItem> get_GridItems() { }

	public bool get_isScrollingSmoothNow() { }

	public int get_ScaledItemWidth() { }

	public UIScrollView get_ScrollView() { }

	[CompilerGenerated]
	public UIWrapContent get_wrapContent() { }

	public List<object> GetContentsViews() { }

	public int GetItemContentIndex(object 丞丑专丝业丝丆丈东) { }

	private void LateUpdate() { }

	[ContextMenu("Scroll by value from top")]
	public void ScrollByValue() { }

	public void ScrollFromStart(float 丁丗世下七丒丑丏丒, bool 下且丑上丈丂丌万丑) { }

	public void ScrollToCenterOnItem(object 丕丟业丆与下东丞与) { }

	public void ScrollToCenterOnItem(int 丈丘上业丄万丅丄丄) { }

	public void ScrollToCenterOnItemSmoothBySpeed(int 丈丘上业丄万丅丄丄, float 东丏丟丙世丘与专三) { }

	public void ScrollToCenterOnItemSmoothByTime(int 丈丘上业丄万丅丄丄, float 一一上丝七丕世丄万) { }

	public void SetContent(List<object> 丒丑丐丐丙三丙丐丅, bool 丒与专丛丞丛丞且丏 = false) { }

	public void UpdateContent(List<object> 丒丑丐丐丙三丙丐丅) { }

	public void UpdateViewItem(DynamicWrapGridItem 丕与三七且丌丟业世) { }

	[CompilerGenerated]
	private void 丂丆与丙专业丂丌丁(List<DynamicWrapGridItem> 丁丗世下七丒丑丏丒) { }

	private void 七万丒丈与丗丅不上() { }

	private float 三七且丞丄丂丌世万(float 丐丞丗上上世丙且丘, int 丈丘上业丄万丅丄丄) { }

	private void 上丂丆丑丐丗丈丑一(GameObject 七丙丛丕丘七且丒不, int 丙丏万丕丙丕丕丆丄, int 下丘丙丙业丝丗丛丙) { }

	[IteratorStateMachine(typeof(业三业上丅丆万丘三))]
	private IEnumerator 世丈七三丙丝丁下且(float 丁丗世下七丒丑丏丒, float 东丏丟丙世丘与专三) { }

	[CompilerGenerated]
	private void 丛不丝与丛丂万上丙(UIWrapContent 丁丗世下七丒丑丏丒) { }

}

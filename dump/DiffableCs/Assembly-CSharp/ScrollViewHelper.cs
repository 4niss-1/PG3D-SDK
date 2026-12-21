//Type is in global namespace

public class ScrollViewHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丌丗且业东丐世且东
	{
		public Transform child; //Field offset: 0x10

		public 丌丗且业东丐世且东() { }

		internal bool 万丗丆与丁一丌七下(UIWidget x) { }

	}

	public UIScrollView scrollView; //Field offset: 0x20
	public WidgetLayout widgetLayout; //Field offset: 0x28
	public bool stopScrollOnDisable; //Field offset: 0x30
	public float scrollDelta; //Field offset: 0x34
	public List<Int32> scrollToStartForIndexes; //Field offset: 0x38
	public bool canScrollOnLast; //Field offset: 0x40
	[SerializeField]
	private bool revertVerticalScrollDirection; //Field offset: 0x41
	[SerializeField]
	private int lastCellAdditionalOffset; //Field offset: 0x44
	[CompilerGenerated]
	private Action 万业丁下丂东丈丈丐; //Field offset: 0x48
	private UIPanel 万丄丗东丟丐七丌且; //Field offset: 0x50
	private Vector3 世世东丐丌丅丅丑丛; //Field offset: 0x58
	private Vector3 丘一丒丈丟世丌丂丛; //Field offset: 0x64
	private Vector2 东三丕丁丈丁上东丒; //Field offset: 0x70
	private Vector2 丑丂丌丅上一丏不专; //Field offset: 0x78
	private bool 丂丅丗丐丙丌丈专东; //Field offset: 0x80
	public float smoothScrollParam; //Field offset: 0x84
	public float smoothScrollEpsilon; //Field offset: 0x88
	public bool useNewScrolling; //Field offset: 0x8C
	public bool useMoveTowards; //Field offset: 0x8D
	private float 上世万丟且上丐丝下; //Field offset: 0x90
	[SerializeField]
	private int devIndex; //Field offset: 0x94

	internal event Action 万业丁下丂东丈丈丐
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	public UIPanel 丝丘不丗丏丛业丂丑
	{
		 get { } //Length: 321
	}

	public ScrollViewHelper() { }

	public UIPanel get_Panel() { }

	private void OnDisable() { }

	public void ScrollTo(Transform 丑丈丗丑万东丒与不, bool 与丟不丅丟丕丈与专 = false) { }

	public void ScrollTo(Vector3 丈万一丗丕专丌丌丑, float 丂丙丐世丙丂丟丗业 = 0, bool 与丟不丅丟丕丈与专 = false) { }

	[ContextMenu("Scroll To DevIndex")]
	public void ScrollTo4DEV() { }

	public void ScrollToEnd(bool 与丟不丅丟丕丈与专 = false) { }

	[ContextMenu("Scroll To End")]
	public void ScrollToEndDEV() { }

	public void ScrollToEndSmooth() { }

	public void ScrollToStart(bool 与丟不丅丟丕丈与专 = false) { }

	[ContextMenu("Scroll To Start")]
	public void ScrollToStartDEV() { }

	public void ScrollToStartSmooth() { }

	public void StopScroll() { }

	public void StopSmoothScroll() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 丄且不万丑丙且专不(Action 丒丂丐丘丂三丅丐丕) { }

	private int 万下丟丁丅丄丞且丆() { }

	private float 丘不丄上且丌丛下一(float 东世丂丗丄丏丁不丝) { }

	[CompilerGenerated]
	internal void 业三丟丕丕七万下丄(Action 丒丂丐丘丂三丅丐丕) { }

	private float 丞丄下丑丆上丈世三(float 东世丂丗丄丏丁不丝) { }

}

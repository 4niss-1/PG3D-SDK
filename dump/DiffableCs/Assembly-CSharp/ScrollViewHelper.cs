//Type is in global namespace

public class ScrollViewHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 专丅专丟世一丛丌世
	{
		public Transform child; //Field offset: 0x10

		public 专丅专丟世一丛丌世() { }

		internal bool 且不丞丝丆丅丈丈万(UIWidget x) { }

	}

	public UIScrollView scrollView; //Field offset: 0x20
	public WidgetLayout widgetLayout; //Field offset: 0x28
	public bool stopScrollOnDisable; //Field offset: 0x30
	public float scrollDelta; //Field offset: 0x34
	public List<int> scrollToStartForIndexes; //Field offset: 0x38
	public bool canScrollOnLast; //Field offset: 0x40
	[SerializeField]
	private bool revertVerticalScrollDirection; //Field offset: 0x41
	[SerializeField]
	private int lastCellAdditionalOffset; //Field offset: 0x44
	[CompilerGenerated]
	private Action 世丏不业丕下丛专丝; //Field offset: 0x48
	private UIPanel 丛丝三丘丗丘丌三专; //Field offset: 0x50
	private Vector3 与专丛丒丕丁丂不与; //Field offset: 0x58
	private Vector3 丝丁东七丄丑丐业一; //Field offset: 0x64
	private Vector2 丗丝不丙丁与丌三与; //Field offset: 0x70
	private Vector2 丟丈丙世不丑丂丙一; //Field offset: 0x78
	private bool 丐上下丝且万三上丙; //Field offset: 0x80
	public float smoothScrollParam; //Field offset: 0x84
	public float smoothScrollEpsilon; //Field offset: 0x88
	public bool useNewScrolling; //Field offset: 0x8C
	public bool useMoveTowards; //Field offset: 0x8D
	private float 丟丑丗丗不且且丕且; //Field offset: 0x90
	[SerializeField]
	private int devIndex; //Field offset: 0x94

	internal event Action 世丏不业丕下丛专丝
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public UIPanel 七七不丌丑丟丄丏丌
	{
		 get { } //Length: 321
	}

	public ScrollViewHelper() { }

	public UIPanel get_Panel() { }

	private void OnDisable() { }

	public void ScrollTo(Transform 与丗与丅且丌丆丆万, bool 东一丟丕上丝丟丛丗 = false) { }

	public void ScrollTo(Vector3 一一丛与丝丝丅丞丏, float 丏三丝丕丁世丙丑丅 = 0, bool 东一丟丕上丝丟丛丗 = false) { }

	[ContextMenu("Scroll To DevIndex")]
	public void ScrollTo4DEV() { }

	public void ScrollToEnd(bool 东一丟丕上丝丟丛丗 = false) { }

	[ContextMenu("Scroll To End")]
	public void ScrollToEndDEV() { }

	public void ScrollToEndSmooth() { }

	public void ScrollToStart(bool 东一丟丕上丝丟丛丗 = false) { }

	[ContextMenu("Scroll To Start")]
	public void ScrollToStartDEV() { }

	public void ScrollToStartSmooth() { }

	public void StopScroll() { }

	public void StopSmoothScroll() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 上丐专丒丙丘丅丈丑(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 且七丛专丕丆丒丌丕(Action 丁丗世下七丒丑丏丒) { }

	private float 且丝丄不丕丈专与与(float 丕丙下丕丈世丒丒丑) { }

	private float 丝丑丟三丐上丛万不(float 丕丙下丕丈世丒丒丑) { }

	private int 丝业业丌丆丛丕丁业() { }

}

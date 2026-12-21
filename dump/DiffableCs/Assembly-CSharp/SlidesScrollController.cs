//Type is in global namespace

internal class SlidesScrollController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Transform, Int32, <>f__AnonymousType8`2<Int32, Boolean>> <>9__37_1; //Field offset: 0x8
		public static Func<<>f__AnonymousType8`2<Int32, Boolean>, Boolean> <>9__37_2; //Field offset: 0x10
		public static Action<SlideDot> <>9__37_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void 三东三丗丛丞上丑万(SlideDot x) { }

		internal <>f__AnonymousType8<Int32, Boolean> 不丛七丑丟丛业丐东(Transform x, int index) { }

		internal bool 丙上万丐专丒丕世三(<>f__AnonymousType8<Int32, Boolean> x) { }

	}

	public class ActivateSlideParams
	{
		[SerializeField]
		internal int IndexSlide; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> Objects; //Field offset: 0x18

		public ActivateSlideParams() { }

	}

	[CompilerGenerated]
	private sealed class 丈丒丗丘丅丁丙丛丛
	{
		public SlidesScrollController <>4__this; //Field offset: 0x10
		public int currentSlideIndex; //Field offset: 0x18

		public 丈丒丗丘丅丁丙丛丛() { }

		internal void 七丌丛丌万与丞七丌() { }

		internal void 丌专一丂上丟丐万丒() { }

		internal void 不与丕万三丁丏上三() { }

		internal void 丞不丌丆丙丁丏丏丅() { }

	}

	[SerializeField]
	private UIPanel _scrollViewPanel; //Field offset: 0x20
	[SerializeField]
	private UIScrollView _scrollView; //Field offset: 0x28
	[SerializeField]
	private UICenterOnChild _centerOnChild; //Field offset: 0x30
	[SerializeField]
	private SlideDot _slideDotExample; //Field offset: 0x38
	[SerializeField]
	private WidgetLayout _slideLayout; //Field offset: 0x40
	[SerializeField]
	private bool _needReturnFirstSlide; //Field offset: 0x48
	[SerializeField]
	private bool _blockSlideDots; //Field offset: 0x49
	[SerializeField]
	private GameObject _nextButtonGo; //Field offset: 0x50
	[SerializeField]
	private UIButton _nextButton; //Field offset: 0x58
	[SerializeField]
	private GameObject _prevButtonGo; //Field offset: 0x60
	[SerializeField]
	private UIButton _prevButton; //Field offset: 0x68
	[SerializeField]
	private GameObject _okButtonGo; //Field offset: 0x70
	[SerializeField]
	private UIButton _okButton; //Field offset: 0x78
	[SerializeField]
	private float _offsetTimeNextButton; //Field offset: 0x80
	[SerializeField]
	private float _offsetTimeOkButton; //Field offset: 0x84
	[SerializeField]
	private bool _isPresentation; //Field offset: 0x88
	private bool 丑丁丅业丂业万丏丘; //Field offset: 0x89
	[SerializeField]
	private UIDragScrollView _dragScrollView; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> _buttonsForEachSlide; //Field offset: 0x98
	[SerializeField]
	private List<ActivateSlideParams> _activateSlideParams; //Field offset: 0xA0
	internal int 丝不丌丑丕丗丙丌万; //Field offset: 0xA8
	[CompilerGenerated]
	private 丞丟三东丅丛下上丒 丞丟三东丅丛下上丒; //Field offset: 0xB0
	[CompilerGenerated]
	private Action<Int32> 一丛丄专东业丟不且; //Field offset: 0xB8
	private List<SlideDot> 专东丑丒丙丕丈丐丞; //Field offset: 0xC0
	private List<GameObject> 丘丆与丐丘丑丘丏万; //Field offset: 0xC8
	private List<GameObject> 东丝业丒世世专丘丐; //Field offset: 0xD0
	private bool 丆丙丂丂丆丗万丗一; //Field offset: 0xD8
	private Coroutine 一丒上丝丝丌丘丟丙; //Field offset: 0xE0
	private Coroutine 丂丛不且专丅丐丌丛; //Field offset: 0xE8
	public float maxDistance; //Field offset: 0xF0
	public bool useAlpha; //Field offset: 0xF4

	internal event Action<Int32> 一丛丄专东业丟不且
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal event 丞丟三东丅丛下上丒 丞丟三东丅丛下上丒
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal int 丅丙丝且不丛一丟丒
	{
		internal get { } //Length: 63
	}

	public SlidesScrollController() { }

	public void CenterOnByIndex(int 丄三东丂丘丅丅丄一, bool 丈丏一丒丑丈丄东丗 = false) { }

	public void NextSlide() { }

	private void OnEnable() { }

	public void PrevSlide() { }

	private void Start() { }

	private void Update() { }

	[CompilerGenerated]
	internal void 丂丕丝七七丗丈丛东(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 七丌下七业丒丐丑丆(int 七丂业万不丅丝下且) { }

	private void 丄一下一丂丅与丐三() { }

	internal void 丄丁一丒一丅业丝丒() { }

	private void 万上丆专万东丄专七() { }

	[CompilerGenerated]
	internal void 丈不丐下丈丄世下丕(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 下丄不丙丆丗一下丑(丞丟三东丅丛下上丒 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丌丝丘丆丌丑丟丘丆(丞丟三东丅丛下上丒 丒丂丐丘丂三丅丐丕) { }

	private void 不丒丛业专丏下东丈(GameObject 丕丆丌丝丄专丛丆丙) { }

	private void 不丒丛业专丏下东丈() { }

	private void 丐丕且业丌丝七不丒() { }

	private void 丗丕七丘专三丆丗丐() { }

	private int 丕丁丕专丆丌丐业丈() { }

	internal int 业与丙丑丞万下上丘() { }

	internal void 东丆丟丛丄丝丒丞业() { }

}

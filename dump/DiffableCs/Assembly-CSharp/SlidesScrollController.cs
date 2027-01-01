//Type is in global namespace

internal class SlidesScrollController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Transform, int, <>f__AnonymousType8<int, bool>> <>9__37_1; //Field offset: 0x8
		public static Func<<>f__AnonymousType8<int, bool>, bool> <>9__37_2; //Field offset: 0x10
		public static Action<SlideDot> <>9__37_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丅上丈丙丂丘丝一丈(<>f__AnonymousType8<int, bool> x) { }

		internal <>f__AnonymousType8<int, bool> 丈丁丝丕与丝丗丝丑(Transform x, int index) { }

		internal void 丐丟上世丑丞东丐丗(SlideDot x) { }

	}

	internal class ActivateSlideParams
	{
		[SerializeField]
		internal int IndexSlide; //Field offset: 0x10
		[SerializeField]
		internal List<GameObject> Objects; //Field offset: 0x18

		public ActivateSlideParams() { }

	}

	[CompilerGenerated]
	private sealed class 丒丐丏与丑丌东丈与
	{
		public SlidesScrollController <>4__this; //Field offset: 0x10
		public int currentSlideIndex; //Field offset: 0x18

		public 丒丐丏与丑丌东丈与() { }

		internal void 一业丆一丗丑丌三丕() { }

		internal void 三万世不三丒丂丆丐() { }

		internal void 不丏丆丞丗上一丗丕() { }

		internal void 丕七不丘丈丙丛上丑() { }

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
	private bool 丑丙丟万东三丛丑丝; //Field offset: 0x89
	[SerializeField]
	private UIDragScrollView _dragScrollView; //Field offset: 0x90
	[SerializeField]
	private List<GameObject> _buttonsForEachSlide; //Field offset: 0x98
	[SerializeField]
	private List<ActivateSlideParams> _activateSlideParams; //Field offset: 0xA0
	internal int 东不丑丒丌世丙三丗; //Field offset: 0xA8
	[CompilerGenerated]
	private 世丌丘丒业丛丆丞丝 世丌丘丒业丛丆丞丝; //Field offset: 0xB0
	[CompilerGenerated]
	private Action<int> 丑万丛上丛丙七丑丁; //Field offset: 0xB8
	private List<SlideDot> 上丛丛丗东丒万丙丅; //Field offset: 0xC0
	private List<GameObject> 丅丈丘丌丒东一丌丛; //Field offset: 0xC8
	private List<GameObject> 丁丁丕七下丄丝专丕; //Field offset: 0xD0
	private bool 上丒不业丒一一一丐; //Field offset: 0xD8
	private Coroutine 丈丕专丁丟与丁不丐; //Field offset: 0xE0
	private Coroutine 世不上七与丏丕东丞; //Field offset: 0xE8
	public float maxDistance; //Field offset: 0xF0
	public bool useAlpha; //Field offset: 0xF4

	internal event Action<int> 丑万丛上丛丙七丑丁
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event 世丌丘丒业丛丆丞丝 世丌丘丒业丛丆丞丝
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal int 不世丕东下丞一丗丆
	{
		 get { } //Length: 63
	}

	public SlidesScrollController() { }

	public void CenterOnByIndex(int 丒丐丑万丝丗七丕丑, bool 丝七丐丄一丒丐下业 = false) { }

	public void NextSlide() { }

	private void OnEnable() { }

	public void PrevSlide() { }

	private void Start() { }

	private void Update() { }

	internal void 七万丒丈与丗丅不上() { }

	private void 丄一丈丏丑丌与丄丛() { }

	private void 丄丘丈丕与丅业与丄() { }

	private void 丅丐万一丘丄与丑东() { }

	[CompilerGenerated]
	internal void 丆不丏丟三万丙丒七(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丈专业丄专丛丄下上(世丌丘丒业丛丆丞丝 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丐丅下丙丅丞与丙一(Action<int> 丁丗世下七丒丑丏丒) { }

	internal void 丑丐丂业丘七不丕丝() { }

	private void 丒丈丟丆丏世东世不() { }

	private void 专丄丌丏丄业丙不丐(GameObject 丛丒丟一丞丐与七丄) { }

	private void 专丄丌丏丄业丙不丐() { }

	private int 丗丞与七东丆丛丕三() { }

	internal int 丘丅丅丏七不丙七丛() { }

	[CompilerGenerated]
	internal void 东丞丞一丟丈七专万(世丌丘丒业丛丆丞丝 丁丗世下七丒丑丏丒) { }

	private void 丟丆万丝丑东丈万丗(int 万丘丐三东东上丂世) { }

}

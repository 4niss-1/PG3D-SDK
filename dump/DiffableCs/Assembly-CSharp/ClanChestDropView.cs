//Type is in global namespace

public class ClanChestDropView : MonoBehaviour, 丏丆丑且一三不丌丂, 丛与丆丘世丅丌丛丄
{
	[SerializeField]
	private Camera _3dCamera; //Field offset: 0x20
	private Coroutine 丏丗丟上世东丆万世; //Field offset: 0x28
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x30
	private 丛业丕与世丄丈丏丄 上丂丝丑且专三丒不; //Field offset: 0x38
	private Animator 丝丅丂东丘丒丘与丞; //Field offset: 0x40
	[SerializeField]
	private GameObject _chestsHolder; //Field offset: 0x48
	[SerializeField]
	private UIBasicSprite _chestTexture; //Field offset: 0x50
	[SerializeField]
	private GameEventMultyDrop _fakeDropView; //Field offset: 0x58
	private Coroutine 与世东丌专丘与丆丌; //Field offset: 0x60
	private List<ClanItem> 丟丄丛世与丕丆三丞; //Field offset: 0x68
	[SerializeField]
	private UIGrid _grid; //Field offset: 0x70
	[SerializeField]
	private GameObject _gridObject; //Field offset: 0x78
	[SerializeField]
	private List<ClanItemView> _gridViews; //Field offset: 0x80
	[SerializeField]
	private AudioClip _itemShowClip; //Field offset: 0x88
	private float 与与不丐丐万一丐上; //Field offset: 0x90
	[SerializeField]
	private AudioClip _openChestClip; //Field offset: 0x98
	[SerializeField]
	private PositionHolder _posHolder; //Field offset: 0xA0
	[SerializeField]
	private ReelController _reelController; //Field offset: 0xA8
	private List<ClanItem> 丞丒东丈业不世丈丈; //Field offset: 0xB0
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0xB8
	[Header(">>> Scroll bindings <<<")]
	[SerializeField]
	private GameObject _scrollObject; //Field offset: 0xC0
	[SerializeField]
	private ClanItemView _scrollViewPrototype; //Field offset: 0xC8
	[SerializeField]
	private UILabel[] _windowHeader; //Field offset: 0xD0
	private bool 丞不世上世丆丐丝丛; //Field offset: 0xD8
	[CompilerGenerated]
	private Action 丏丝丛丕七不上一丞; //Field offset: 0xE0

	public event Action 丏丝丛丕七不上一丞
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	private UIBasicSprite 丐一且丅业一业丙丙
	{
		 get { } //Length: 107
	}

	public bool 丕三与丂丂万下丏丝
	{
		 get { } //Length: 35
	}

	public ClanChestDropView() { }

	[CompilerGenerated]
	public void add_OnClose(Action 丁丗世下七丒丑丏丒) { }

	private void Awake() { }

	public bool get___InterfaceEnabled() { }

	public void Hide() { }

	public void HideWindow() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void remove_OnClose(Action 丁丗世下七丒丑丏丒) { }

	public void Show(丛业丕与世丄丈丏丄 丁丕丐丕丗丞三丝丁, List<ClanItem> 下丘世丝丝丄且丁丁) { }

	public void ShowWindow() { }

	public void U_HideRequest() { }

	private string 丅丆东万丅下三七丕(ClanItem 丂一丈七丈丂且丂丑) { }

	private UIBasicSprite 上丑下万三丄丅丅丙() { }

}

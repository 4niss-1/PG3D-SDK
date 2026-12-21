//Type is in global namespace

internal sealed class SimpleProgressBarWithAnimation : PGBehaviour
{
	public class 万丂七丌丏不丌丟丞
	{
		internal int 丒丂丐丘丂三丅丐丕; //Field offset: 0x10
		internal int 丈丞万丕专七丆丝丙; //Field offset: 0x14

		public 万丂七丌丏不丌丟丞() { }

		internal void 万下丈丈丈丕丒七与(万丂七丌丏不丌丟丞 丑丙与与万不世丈三) { }

		internal bool 专下丅丝三七丐丆专(万丂七丌丏不丌丟丞 丑丙与与万不世丈三) { }

		internal void 丝丏丈丏丂丛与丅三() { }

	}

	public bool showMaxValue; //Field offset: 0x50
	public float animationSpeed; //Field offset: 0x54
	public int initialValue; //Field offset: 0x58
	[SerializeField]
	internal UIWidget mainWidget; //Field offset: 0x60
	[SerializeField]
	private List<UISprite> startFill; //Field offset: 0x68
	[SerializeField]
	private List<UISprite> endFill; //Field offset: 0x70
	[SerializeField]
	private List<UISprite> animatedFill; //Field offset: 0x78
	[SerializeField]
	private List<UIProgressBar> startUIBar; //Field offset: 0x80
	[SerializeField]
	private List<UIProgressBar> endUIBar; //Field offset: 0x88
	[SerializeField]
	private List<UIProgressBar> animatedUIBar; //Field offset: 0x90
	[SerializeField]
	private string progressLocalizationKey; //Field offset: 0x98
	[SerializeField]
	private bool readableProgressNumber; //Field offset: 0xA0
	[SerializeField]
	private List<UILabel> countLabel; //Field offset: 0xA8
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0xB0
	[SerializeField]
	private AudioSource fillSound; //Field offset: 0xB8
	[SerializeField]
	private AudioClip fullSound; //Field offset: 0xC0
	[SerializeField]
	private float minPitch; //Field offset: 0xC8
	[SerializeField]
	private float maxPitch; //Field offset: 0xCC
	[SerializeField]
	internal BarFillPoint barFillPoint; //Field offset: 0xD0
	[SerializeField]
	private GameObject fullBarAnimation; //Field offset: 0xD8
	[SerializeField]
	public List<UIRect> rectsToUpdate; //Field offset: 0xE0
	public bool selectOnClick; //Field offset: 0xE8
	private int 一丗丏丂丑丘丆丄丄; //Field offset: 0xEC
	private int 丏专丂上不丑业丆丅; //Field offset: 0xF0
	private int 丞丞丐一三丙下东万; //Field offset: 0xF4
	internal Action 七与丅万丂丝丒丟丟; //Field offset: 0xF8
	internal Action 丈世丈丒丛丏一不丛; //Field offset: 0x100
	private float 不丌三东且丂丑一上; //Field offset: 0x108
	private bool 丆丆丕七丅丞丙与下; //Field offset: 0x10C
	private float 专丏丝专七丑丅丗业; //Field offset: 0x110
	private float 丘东一丁丕专下与丁; //Field offset: 0x114

	public float 东世丘丅不丙丄丞丏
	{
		 get { } //Length: 9
	}

	public SimpleProgressBarWithAnimation() { }

	private void Awake() { }

	public float get_AnimatedFillValue() { }

	private void Update() { }

	public void UpdateRects() { }

	private void 七丄七专且丛丂一丟() { }

	internal void 丈丑丏丘丄丙丈专丌(int 丆丕且与丂丈丂丌上, int 丙丌丅丙且丒丑丛专, int 丈丞万丕专七丆丝丙) { }

	internal void 下世丕丟丞万丑丈丐() { }

	private void 丌万下丗一丁不丈丅(int 丙丂与丘丂丁丂丛丈, int 丈丞万丕专七丆丝丙) { }

	private void 丌世丝与与丑丌丕丝() { }

	private void 丏万丐业专上万丕丗(string 丁业丞万丌丄丘丕上) { }

	private void 丗丞丈业东世东丄丞() { }

	internal void 丘丅业丅不丑丟丗丟(int 丆丕且与丂丈丂丌上, int 丙丌丅丙且丒丑丛专, int 丈丞万丕专七丆丝丙, bool 与世丛丝丕丅丄七丑 = true, bool 专且丘丈下丅丁三丌 = false) { }

	internal void 业不一与丅丈万丄丏() { }

}

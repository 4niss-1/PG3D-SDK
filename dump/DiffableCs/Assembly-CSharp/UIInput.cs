//Type is in global namespace

[AddComponentMenu("NGUI/UI/Input Field")]
public class UIInput : MonoBehaviour
{
	internal enum 丂上上与不业丐三业 : int
	{
		Default = 0,
		ASCIICapable = 1,
		NumbersAndPunctuation = 2,
		URL = 3,
		NumberPad = 4,
		PhonePad = 5,
		NamePhonePad = 6,
		EmailAddress = 7,
	}

	internal enum 丏万丘且七丒丁丌下 : int
	{
		None = 0,
		Integer = 1,
		Float = 2,
		Alphanumeric = 3,
		Username = 4,
		Name = 5,
		Filename = 6,
		ValidateSpaces = 7,
	}

	internal enum 丏东丝下不丙丐丄丙 : int
	{
		Default = 0,
		Submit = 1,
		NewLine = 2,
	}

	internal enum 丒丕丗丄丗丑专丕东 : int
	{
		Standard = 0,
		AutoCorrect = 1,
		Password = 2,
	}

	internal sealed class 专丐丒东丅七丘与与 : MulticastDelegate
	{

		public 专丐丒东丅七丘与与(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(string 丁业丞万丌丄丘丕上, int 专丝丁上且丐丆下上, char 专丛且丄专丆丆与不, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override char EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override char Invoke(string 丁业丞万丌丄丘丕上, int 专丝丁上且丐丆下上, char 专丛且丄专丆丆与不) { }

	}

	public static UIInput current; //Field offset: 0x0
	public static UIInput selection; //Field offset: 0x8
	protected static int 丄丘丝上丛丌东丛万; //Field offset: 0x10
	protected static string 丏丑一丑与丛下丆丌; //Field offset: 0x18
	private static int 业七丏丞万丁丌丟丙; //Field offset: 0x20
	[CompilerGenerated]
	private Action 万丝东丞丅丟丞不且; //Field offset: 0x20
	[CompilerGenerated]
	private Action 万丂丏三且丛上丁东; //Field offset: 0x28
	public UILabel label; //Field offset: 0x30
	public 丒丕丗丄丗丑专丕东 inputType; //Field offset: 0x38
	public 丏东丝下不丙丐丄丙 onReturnKey; //Field offset: 0x3C
	public 丂上上与不业丐三业 keyboardType; //Field offset: 0x40
	public bool hideInput; //Field offset: 0x44
	public bool selectAllTextOnFocus; //Field offset: 0x45
	public 丏万丘且七丒丁丌下 validation; //Field offset: 0x48
	public int characterLimit; //Field offset: 0x4C
	public string savedAs; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private GameObject selectOnTab; //Field offset: 0x58
	public Color activeTextColor; //Field offset: 0x60
	public Color caretColor; //Field offset: 0x70
	public Color selectionColor; //Field offset: 0x80
	public List<EventDelegate> onSubmit; //Field offset: 0x90
	public List<EventDelegate> onChange; //Field offset: 0x98
	public 专丐丒东丅七丘与与 onValidate; //Field offset: 0xA0
	[HideInInspector]
	[SerializeField]
	protected string mValue; //Field offset: 0xA8
	protected string 丛三下丂丙丛专丁上; //Field offset: 0xB0
	protected Color 与丙丞丄一东且丙丟; //Field offset: 0xB8
	protected float 万丁丏丐且万且丟三; //Field offset: 0xC8
	protected bool 丅丑丒丁丛专东世万; //Field offset: 0xCC
	protected 丑丂丑一上丛下丕丟 丞丄丛世且下业丌丄; //Field offset: 0xD0
	protected bool 下万且丈丂丏专丛丕; //Field offset: 0xD4
	protected int 与丂丛丅且不丝与丘; //Field offset: 0xD8
	protected int 丝不万东丌丞丂东且; //Field offset: 0xDC
	protected UITexture 下丑丘三丈丗业且丆; //Field offset: 0xE0
	protected UITexture 万丙上一丕丗丐丄丁; //Field offset: 0xE8
	protected Texture2D 下丟与业丘不丛丈丗; //Field offset: 0xF0
	protected float 丛三七下丑万上丗下; //Field offset: 0xF8
	protected float 世丗丝丅丏丘丏且丌; //Field offset: 0xFC
	protected string 丆不上丁丅丞丛一一; //Field offset: 0x100
	protected int 丒丟业一丕丆万丗丛; //Field offset: 0x108
	protected int 丐七下与丘丂丛丅丆; //Field offset: 0x10C
	private Char[] 丌万且专丑丙专三丌; //Field offset: 0x110
	private UIInputOnGUI 丒丕万丒丏一丁丂丗; //Field offset: 0x118
	private UICamera 丅业丂不丄丌丐丞三; //Field offset: 0x120
	private bool 丒丗且丆下东丌丒不; //Field offset: 0x128

	public event Action 万丂丏三且丛上丁东
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 万丝东丞丅丟丞不且
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	[Obsolete("Use UIInput.value instead")]
	public string 丁业丞万丌丄丘丕上
	{
		 get { } //Length: 51
		 set { } //Length: 8
	}

	public bool 万不三万丈东丙丏丗
	{
		 get { } //Length: 140
		 set { } //Length: 153
	}

	public int 上丅丕丈丗与丈丌万
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public bool 不万丐与丐丞业丟丑
	{
		 get { } //Length: 141
	}

	public string 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 51
		 set { } //Length: 435
	}

	public int 专丆丙与不万与丆丞
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public UITexture 专丙丑丈丕丞丈三丞
	{
		 get { } //Length: 8
	}

	public int 丕丐丘丏丂丗丕一且
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public string 丕世七丗上丌世专三
	{
		 get { } //Length: 51
		 set { } //Length: 74
	}

	public Color 世且丒丑不丐丕且与
	{
		 get { } //Length: 59
		 set { } //Length: 83
	}

	[Obsolete("Use UIInput.isSelected instead")]
	public bool 丝下丟专且业丆丌丕
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	private static UIInput() { }

	public UIInput() { }

	[CompilerGenerated]
	public void add_onDeselect(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_onSelect(Action 丒丂丐丘丂三丅丐丕) { }

	public UITexture get_caret() { }

	public int get_cursorPosition() { }

	public Color get_defaultColor() { }

	public string get_defaultText() { }

	public bool get_inputShouldBeHidden() { }

	public bool get_isSelected() { }

	public bool get_selected() { }

	public int get_selectionEnd() { }

	public int get_selectionStart() { }

	public string get_text() { }

	public string get_value() { }

	public void LoadValue() { }

	private void OnDisable() { }

	protected override void OnDrag(Vector2 世丙丅丙业丛七丆上) { }

	private void OnKey(KeyCode 一且丂业丕万且丆与) { }

	protected override void OnPress(bool 丘丟七丘一一丏丝业) { }

	protected override void OnSelect(bool 万不三万丈东丙丏丗) { }

	public override bool ProcessEvent(Event 丒丒丟丈专丕丂业与) { }

	[CompilerGenerated]
	public void remove_onDeselect(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_onSelect(Action 丒丂丐丘丂三丅丐丕) { }

	public void RemoveFocus() { }

	public void SaveValue() { }

	public void set_cursorPosition(int 丒丂丐丘丂三丅丐丕) { }

	public void set_defaultColor(Color 丒丂丐丘丂三丅丐丕) { }

	public void set_defaultText(string 丒丂丐丘丂三丅丐丕) { }

	public void set_isSelected(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_selected(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_selectionEnd(int 丒丂丐丘丂三丅丐丕) { }

	public void set_selectionStart(int 丒丂丐丘丂三丅丐丕) { }

	public void set_text(string 丒丂丐丘丂三丅丐丕) { }

	public void set_value(string 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	public override void Submit() { }

	protected override void Update() { }

	public void UpdateLabel() { }

	public string Validate(string 东万丝丗东丏七丅丆) { }

	protected void 丄丁一丒一丅业丝丒() { }

	protected void 丆且丘业丅丑业丂丑() { }

	protected override void 万丗丅丌丈丌丘丝三() { }

	protected string 下万丅丒上丈丗丝丟() { }

	protected int 下丘丝万且丁丕世与() { }

	protected string 下丛不丄丄丅丆业三() { }

	protected void 丏一下丛丑丗专丆东() { }

	protected string 丐丈万东丘与东上丌() { }

	protected void 丐三且东丗不丟丅丐() { }

	protected void 丗丒丈三一与万丂丆(string 东万丝丗东丏七丅丆) { }

	protected char 丘丝下七丞七丄丂丂(string 丁业丞万丌丄丘丕上, int 丈万一丗丕专丌丌丑, char 东丂丙上丞世丒下不) { }

	protected void 丙不丛万丌丛丛业东() { }

	protected override void 丙不丟上专丂丏丒丗(string 丁业丞万丌丄丘丕上) { }

}

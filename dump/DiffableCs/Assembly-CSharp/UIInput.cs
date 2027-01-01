//Type is in global namespace

[AddComponentMenu("NGUI/UI/Input Field")]
public class UIInput : MonoBehaviour
{
	public enum 丄丟且丕丄世一一丑
	{
		Default = 0,
		Submit = 1,
		NewLine = 2,
	}

	public delegate 三三三万丗且丝丞丌
	{

		public 三三三万丗且丝丞丌(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(string 丄七丏丝万万丈三且, int 世丟与丘丆不丘丆丁, char 丗丝丏丅丟丆三丟丑, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual char EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual char Invoke(string 丄七丏丝万万丈三且, int 世丟与丘丆不丘丆丁, char 丗丝丏丅丟丆三丟丑) { }

	}

	public enum 上丞丘七丐世丄且与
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

	public enum 与万世业丐上丈丕下
	{
		Standard = 0,
		AutoCorrect = 1,
		Password = 2,
	}

	public enum 丕丆丕丝丟专丗丑三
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

	public static UIInput current; //Field offset: 0x0
	public static UIInput selection; //Field offset: 0x8
	protected static int 丁丛丙丕业丁东丒且; //Field offset: 0x10
	protected static string 丘业东丆丛丘丌专业; //Field offset: 0x18
	private static int 丁丘丁世丂丈且丒丝; //Field offset: 0x20
	[CompilerGenerated]
	private Action 丒专丟丅世丒丈业世; //Field offset: 0x20
	[CompilerGenerated]
	private Action 丟三丄专丆七丂丟上; //Field offset: 0x28
	public UILabel label; //Field offset: 0x30
	public 与万世业丐上丈丕下 inputType; //Field offset: 0x38
	public 丄丟且丕丄世一一丑 onReturnKey; //Field offset: 0x3C
	public 丕丆丕丝丟专丗丑三 keyboardType; //Field offset: 0x40
	public bool hideInput; //Field offset: 0x44
	public bool selectAllTextOnFocus; //Field offset: 0x45
	public 上丞丘七丐世丄且与 validation; //Field offset: 0x48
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
	public 三三三万丗且丝丞丌 onValidate; //Field offset: 0xA0
	[HideInInspector]
	[SerializeField]
	protected string mValue; //Field offset: 0xA8
	protected string 不且下丕世丂丕与三; //Field offset: 0xB0
	protected Color 下丄与东丑丌丈丐丘; //Field offset: 0xB8
	protected float 三丏丗下业丂丄七世; //Field offset: 0xC8
	protected bool 丐丆丙且丗丌丅一七; //Field offset: 0xCC
	protected 丄万丘专丕世三丙东 与丌丅丗丌业丞下丆; //Field offset: 0xD0
	protected bool 丌专丑丙丕丛丏世三; //Field offset: 0xD4
	protected int 业丝丅丂七丅丑丑丒; //Field offset: 0xD8
	protected int 丐与一丅丒丝丄七丛; //Field offset: 0xDC
	protected UITexture 七丄丕七丒丂与丂丟; //Field offset: 0xE0
	protected UITexture 丗丈丕一丙丂世不丒; //Field offset: 0xE8
	protected Texture2D 万丐丅业丙丗一丂丘; //Field offset: 0xF0
	protected float 上丗丟不且世丌丞一; //Field offset: 0xF8
	protected float 丒丈且丞世万专下下; //Field offset: 0xFC
	protected string 东业丈丗丙丂丄丌丐; //Field offset: 0x100
	protected int 丅一丅丞且与不丈丙; //Field offset: 0x108
	protected int 丕丛万丛丝丐丏丏丐; //Field offset: 0x10C
	private char[] 丁丝不丈丝丙丟上丆; //Field offset: 0x110
	private UIInputOnGUI 与东万丌业丕丕丘专; //Field offset: 0x118
	private UICamera 专丂丕丕丁专一上东; //Field offset: 0x120
	private bool 丂万丅丝丌丘不下业; //Field offset: 0x128

	public event Action 丒专丟丅世丒丈业世
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event Action 丟三丄专丆七丂丟上
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public string 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 51
		 set { } //Length: 435
	}

	[Obsolete("Use UIInput.value instead")]
	public string 丄七丏丝万万丈三且
	{
		 get { } //Length: 51
		 set { } //Length: 8
	}

	[Obsolete("Use UIInput.isSelected instead")]
	public bool 丅万丈万丑丝丄丛丞
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public bool 丆下一三世丈丞丆东
	{
		 get { } //Length: 140
		 set { } //Length: 153
	}

	public bool 丑丈一与不东丅上丄
	{
		 get { } //Length: 141
	}

	public Color 丑丒专专丙专上丙丛
	{
		 get { } //Length: 59
		 set { } //Length: 83
	}

	public UITexture 世一丟丅丄且丈丘丛
	{
		 get { } //Length: 8
	}

	public int 世丈东丟上且世丈七
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public int 丘丁三丁与丟丌丏丛
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public int 丘上丘丟丄七丑丘丗
	{
		 get { } //Length: 77
		 set { } //Length: 53
	}

	public string 丝世专丙三丗一下下
	{
		 get { } //Length: 51
		 set { } //Length: 74
	}

	private static UIInput() { }

	public UIInput() { }

	[CompilerGenerated]
	public void add_onDeselect(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_onSelect(Action 丁丗世下七丒丑丏丒) { }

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

	protected virtual void OnDrag(Vector2 丝丛丑七丝丁丌三世) { }

	private void OnKey(KeyCode 丈丟丐与三丕丈万七) { }

	protected virtual void OnPress(bool 七丕业不丒丂且丑丘) { }

	protected virtual void OnSelect(bool 丆下一三世丈丞丆东) { }

	public virtual bool ProcessEvent(Event 世一丌三丕丌丌丆丑) { }

	[CompilerGenerated]
	public void remove_onDeselect(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_onSelect(Action 丁丗世下七丒丑丏丒) { }

	public void RemoveFocus() { }

	public void SaveValue() { }

	public void set_cursorPosition(int 丁丗世下七丒丑丏丒) { }

	public void set_defaultColor(Color 丁丗世下七丒丑丏丒) { }

	public void set_defaultText(string 丁丗世下七丒丑丏丒) { }

	public void set_isSelected(bool 丁丗世下七丒丑丏丒) { }

	public void set_selected(bool 丁丗世下七丒丑丏丒) { }

	public void set_selectionEnd(int 丁丗世下七丒丑丏丒) { }

	public void set_selectionStart(int 丁丗世下七丒丑丏丒) { }

	public void set_text(string 丁丗世下七丒丑丏丒) { }

	public void set_value(string 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	public virtual void Submit() { }

	protected virtual void Update() { }

	public void UpdateLabel() { }

	public string Validate(string 丝丁万丒七丄丈七丙) { }

	protected void 一七下专丛东丘丐且(string 丝丁万丒七丄丈七丙) { }

	protected string 一且丂丁丞下丁丐丑() { }

	protected void 一丟丂丁丂不丌丅三() { }

	protected void 七万丒丈与丗丅不上() { }

	protected void 丅丗丕丌丛三专丁丑() { }

	protected string 丆丑上七丏一丛下丗() { }

	protected virtual void 丈业丟丟世丂专丛丕() { }

	protected void 下一与上丑丐七丞丂() { }

	protected void 与丆丄丈丑上业丁丂() { }

	protected virtual void 世丕丙丕不丆一丈丛(string 丄七丏丝万万丈三且) { }

	protected int 丙世丙丟丝下丛丌丐() { }

	protected string 丙丙一丕丐丕丗不丟() { }

	protected char 丛丗丕丒丗且丑世丏(string 丄七丏丝万万丈三且, int 一一丛与丝丝丅丞丏, char 丑七丂丐世丞万丘三) { }

}

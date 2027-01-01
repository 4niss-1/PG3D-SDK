//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Toggle")]
[ExecuteInEditMode]
public class UIToggle : UIWidgetContainer
{
	public delegate 丛丗丕丒丗且丑世丏
	{

		public 丛丗丕丒丗且丑世丏(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(bool 丏丑丅丗丅丂丅丅丆, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual bool EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual bool Invoke(bool 丏丑丅丗丅丂丅丅丆) { }

	}

	public static 与丂一丂丄且下丂一<UIToggle> list; //Field offset: 0x0
	public static UIToggle current; //Field offset: 0x8
	public int group; //Field offset: 0x20
	public UIWidget activeSprite; //Field offset: 0x28
	public Animation activeAnimation; //Field offset: 0x30
	public Animator animator; //Field offset: 0x38
	public UITweener tween; //Field offset: 0x40
	public bool startsActive; //Field offset: 0x48
	public bool instantTween; //Field offset: 0x49
	public bool optionCanBeNone; //Field offset: 0x4A
	public List<EventDelegate> onChange; //Field offset: 0x50
	public 丛丗丕丒丗且丑世丏 validator; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private UISprite checkSprite; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private Animation checkAnimation; //Field offset: 0x68
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver; //Field offset: 0x70
	[HideInInspector]
	[SerializeField]
	private string functionName; //Field offset: 0x78
	[HideInInspector]
	[SerializeField]
	private bool startsChecked; //Field offset: 0x80
	private bool 世丝不上丒丁与丑与; //Field offset: 0x81
	private bool 一丐丟与丑三不下丂; //Field offset: 0x82

	public bool 丁丗世下七丒丑丏丒
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	public bool 丅丐丟丙丞下七丅丗
	{
		 get { } //Length: 243
	}

	[Obsolete("Use 'value' instead")]
	public bool 丆丗丑不丝丙丝丆丄
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	private static UIToggle() { }

	public UIToggle() { }

	public bool get_isChecked() { }

	public bool get_isColliderEnabled() { }

	public bool get_value() { }

	public static UIToggle GetActiveToggle(int 丘东丆丐丐与三业丗) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Set(bool 下上丞丐专三丁三丕) { }

	public void set_isChecked(bool 丁丗世下七丒丑丏丒) { }

	public void set_value(bool 丁丗世下七丒丑丏丒) { }

	private void Start() { }

}

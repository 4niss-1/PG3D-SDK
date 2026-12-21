//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Toggle")]
[ExecuteInEditMode]
public class UIToggle : UIWidgetContainer
{
	internal sealed class 丘丝下七丞七丄丂丂 : MulticastDelegate
	{

		public 丘丝下七丞七丄丂丂(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(bool 七万丆丝丟东与三丘, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override bool EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override bool Invoke(bool 七万丆丝丟东与三丘) { }

	}

	public static 丆不丆丐丈世丕东丏<UIToggle> list; //Field offset: 0x0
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
	public 丘丝下七丞七丄丂丂 validator; //Field offset: 0x58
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
	private bool 不丞下丁丗丂丁丒专; //Field offset: 0x81
	private bool 丒专丝不世丞业丐万; //Field offset: 0x82

	public bool 丒丂丐丘丂三丅丐丕
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	public bool 丗丙丒不丄丐丁丙下
	{
		 get { } //Length: 243
	}

	[Obsolete("Use 'value' instead")]
	public bool 世东丐丒丑且业丐东
	{
		 get { } //Length: 22
		 set { } //Length: 47
	}

	private static UIToggle() { }

	public UIToggle() { }

	public bool get_isChecked() { }

	public bool get_isColliderEnabled() { }

	public bool get_value() { }

	public static UIToggle GetActiveToggle(int 丞业丄业丅丘丕丈丌) { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Set(bool 且专丆丑与丂丟不与) { }

	public void set_isChecked(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_value(bool 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

}

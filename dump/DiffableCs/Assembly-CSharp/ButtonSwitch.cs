//Type is in global namespace

public class ButtonSwitch : MonoBehaviour
{
	[Header("GO to show when enabled")]
	[SerializeField]
	private GameObject enabledGo; //Field offset: 0x20
	[Header("GO to show when disabled")]
	[SerializeField]
	private GameObject disbledGo; //Field offset: 0x28
	[Header("Does button should play click sound?")]
	[SerializeField]
	private bool noSound; //Field offset: 0x30
	[Header("Должна ли кнопка нажиматься сама или активироваться из кода")]
	[SerializeField]
	private bool isAutomatic; //Field offset: 0x31
	[SerializeField]
	private UITweener tweenOn; //Field offset: 0x38
	[SerializeField]
	private UITweener tweenOff; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler 下丕丑丑业且一丛丘; //Field offset: 0x48

	public event EventHandler 下丕丑丑业且一丛丘
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private Collider 丈丒丘丒且且东一业
	{
		 get { } //Length: 77
	}

	private bool 不上不三七丙丒丌不
	{
		 get { } //Length: 240
		 set { } //Length: 251
	}

	public bool 东东专丑丈丗丗世丕
	{
		 get { } //Length: 9
	}

	public ButtonSwitch() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丁丗世下七丒丑丏丒) { }

	public void DoClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丁丗世下七丒丑丏丒) { }

	public void Switch(bool 丕丏东丈丘丏东丏一) { }

	private Collider 万与丐上丆丏丘丗丕() { }

	private bool 丌与丌世丂丕七世上() { }

	private void 丐东丈丁丈丂专丅丒(bool 丁丗世下七丒丑丏丒) { }

}

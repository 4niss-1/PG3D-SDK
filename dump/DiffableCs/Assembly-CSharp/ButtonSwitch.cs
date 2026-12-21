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
	private EventHandler 业丑丄东丄不丞丅丕; //Field offset: 0x48

	public event EventHandler 业丑丄东丄不丞丅丕
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丄不且万丑丁丗丝且
	{
		 get { } //Length: 9
	}

	private bool 丏一丝丙丄丒丟下不
	{
		private get { } //Length: 240
		private set { } //Length: 251
	}

	private Collider 业丈丈一丌丌丘三丑
	{
		private get { } //Length: 77
	}

	public ButtonSwitch() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丒丂丐丘丂三丅丐丕) { }

	public void DoClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丒丂丐丘丂三丅丐丕) { }

	public void Switch(bool 三且丘丆七东一丞一) { }

	private Collider 一丁丛世丕丘丒丝丒() { }

	private void 丐世业与丙丅丕丛业(bool 丒丂丐丘丂三丅丐丕) { }

	private bool 丛丐丁不下丕丁不丈() { }

}

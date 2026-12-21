namespace Rilisoft;

public sealed class ButtonHandler : PGBehaviour
{
	public bool isEnable; //Field offset: 0x50
	public bool noSound; //Field offset: 0x51
	[SerializeField]
	private AudioClip customSound; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 业丑丄东丄不丞丅丕; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 与丆丙丕丒一与丟且; //Field offset: 0x68
	[CompilerGenerated]
	private Action<Boolean> 丌丆丒丐丒上丅世丌; //Field offset: 0x70

	public event Action<Boolean> 丌丆丒丐丒上丅世丌
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler 与丆丙丕丒一与丟且
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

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

	public ButtonHandler() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OnPressed(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void add_OutUnPress(EventHandler 丒丂丐丘丂三丅丐丕) { }

	public void ClearEvents() { }

	public void DoClick() { }

	public void ForcedClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	private void OnPress(bool 丘丟七丘一一丏丝业) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OnPressed(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public void remove_OutUnPress(EventHandler 丒丂丐丘丂三丅丐丕) { }

	internal void 丞丄且丌丌与丟丑丏(bool 三且丘丆七东一丞一) { }

}

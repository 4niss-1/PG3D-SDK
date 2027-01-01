namespace Rilisoft;

public sealed class ButtonHandler : PGBehaviour
{
	public bool isEnable; //Field offset: 0x50
	public bool noSound; //Field offset: 0x51
	[SerializeField]
	private AudioClip customSound; //Field offset: 0x58
	[CompilerGenerated]
	private EventHandler 下丕丑丑业且一丛丘; //Field offset: 0x60
	[CompilerGenerated]
	private EventHandler 丌丕专丙丕丅专丑万; //Field offset: 0x68
	[CompilerGenerated]
	private Action<bool> 三一丅且专东丁一丞; //Field offset: 0x70

	public event Action<bool> 三一丅且专东丁一丞
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler 下丕丑丑业且一丛丘
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler 丌丕专丙丕丅专丑万
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 东东专丑丈丗丗世丕
	{
		 get { } //Length: 9
	}

	public ButtonHandler() { }

	[CompilerGenerated]
	public void add_Clicked(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnPressed(Action<bool> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OutUnPress(EventHandler 丁丗世下七丒丑丏丒) { }

	public void ClearEvents() { }

	public void DoClick() { }

	public void ForcedClick() { }

	public bool get_HasClickedHandlers() { }

	private void OnClick() { }

	private void OnPress(bool 七丕业不丒丂且丑丘) { }

	[CompilerGenerated]
	public void remove_Clicked(EventHandler 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnPressed(Action<bool> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OutUnPress(EventHandler 丁丗世下七丒丑丏丒) { }

	internal void 丘一万丌专一丕丝丈(bool 丕丏东丈丘丏东丏一) { }

}

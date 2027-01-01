namespace Facebook.Unity.Editor.Dialogs;

internal class EmptyMockDialog : EditorFacebookMockDialog
{
	[CompilerGenerated]
	private string <EmptyDialogTitle>k__BackingField; //Field offset: 0x48

	protected override string DialogTitle
	{
		 get { } //Length: 5
	}

	public string EmptyDialogTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EmptyMockDialog() { }

	protected override void DoGui() { }

	protected override string get_DialogTitle() { }

	[CompilerGenerated]
	public string get_EmptyDialogTitle() { }

	protected override void SendSuccessResult() { }

	[CompilerGenerated]
	public void set_EmptyDialogTitle(string value) { }

}

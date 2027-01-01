namespace Facebook.Unity.Editor.Dialogs;

internal class MockShareDialog : EditorFacebookMockDialog
{
	[CompilerGenerated]
	private string <SubTitle>k__BackingField; //Field offset: 0x48

	protected override string DialogTitle
	{
		 get { } //Length: 80
	}

	public string SubTitle
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MockShareDialog() { }

	protected override void DoGui() { }

	private string GenerateFakePostID() { }

	protected override string get_DialogTitle() { }

	[CompilerGenerated]
	private string get_SubTitle() { }

	protected override void SendCancelResult() { }

	protected override void SendSuccessResult() { }

	[CompilerGenerated]
	public void set_SubTitle(string value) { }

}

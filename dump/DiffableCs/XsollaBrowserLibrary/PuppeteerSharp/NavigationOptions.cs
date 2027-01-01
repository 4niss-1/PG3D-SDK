namespace PuppeteerSharp;

internal class NavigationOptions
{
	[CompilerGenerated]
	private Nullable<int> <Timeout>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private WaitUntilNavigation[] <WaitUntil>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Referer>k__BackingField; //Field offset: 0x20

	public string Referer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<int> Timeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public WaitUntilNavigation[] WaitUntil
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public NavigationOptions() { }

	[CompilerGenerated]
	public string get_Referer() { }

	[CompilerGenerated]
	public Nullable<int> get_Timeout() { }

	[CompilerGenerated]
	public WaitUntilNavigation[] get_WaitUntil() { }

	[CompilerGenerated]
	public void set_Timeout(Nullable<int> value) { }

	[CompilerGenerated]
	public void set_WaitUntil(WaitUntilNavigation[] value) { }

}

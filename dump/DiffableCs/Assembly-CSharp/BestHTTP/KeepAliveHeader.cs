namespace BestHTTP;

internal sealed class KeepAliveHeader
{
	[CompilerGenerated]
	private TimeSpan <TimeOut>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <MaxRequests>k__BackingField; //Field offset: 0x18

	public int MaxRequests
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TimeSpan TimeOut
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public KeepAliveHeader() { }

	[CompilerGenerated]
	public int get_MaxRequests() { }

	[CompilerGenerated]
	public TimeSpan get_TimeOut() { }

	public void Parse(List<string> headerValues) { }

	[CompilerGenerated]
	private void set_MaxRequests(int value) { }

	[CompilerGenerated]
	private void set_TimeOut(TimeSpan value) { }

}

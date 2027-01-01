namespace BestHTTP.ServerSentEvents;

public sealed class Message
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Event>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Data>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private TimeSpan <Retry>k__BackingField; //Field offset: 0x28

	public string Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string Event
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public TimeSpan Retry
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public Message() { }

	[CompilerGenerated]
	public string get_Data() { }

	[CompilerGenerated]
	public string get_Event() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public TimeSpan get_Retry() { }

	[CompilerGenerated]
	internal void set_Data(string value) { }

	[CompilerGenerated]
	internal void set_Event(string value) { }

	[CompilerGenerated]
	internal void set_Id(string value) { }

	[CompilerGenerated]
	internal void set_Retry(TimeSpan value) { }

	public override string ToString() { }

}

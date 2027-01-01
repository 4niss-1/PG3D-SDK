namespace BestHTTP.Logger;

public class DefaultLogger : ILogger
{
	[CompilerGenerated]
	private Loglevels <Level>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <FormatVerbose>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <FormatInfo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <FormatWarn>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <FormatErr>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <FormatEx>k__BackingField; //Field offset: 0x38

	public string FormatErr
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string FormatEx
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string FormatInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string FormatVerbose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string FormatWarn
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Loglevels Level
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DefaultLogger() { }

	public void Error(string division, string err) { }

	public void Exception(string division, string msg, Exception ex) { }

	[CompilerGenerated]
	public string get_FormatErr() { }

	[CompilerGenerated]
	public string get_FormatEx() { }

	[CompilerGenerated]
	public string get_FormatInfo() { }

	[CompilerGenerated]
	public string get_FormatVerbose() { }

	[CompilerGenerated]
	public string get_FormatWarn() { }

	[CompilerGenerated]
	public Loglevels get_Level() { }

	private string GetFormattedTime() { }

	public void Information(string division, string info) { }

	[CompilerGenerated]
	public void set_FormatErr(string value) { }

	[CompilerGenerated]
	public void set_FormatEx(string value) { }

	[CompilerGenerated]
	public void set_FormatInfo(string value) { }

	[CompilerGenerated]
	public void set_FormatVerbose(string value) { }

	[CompilerGenerated]
	public void set_FormatWarn(string value) { }

	[CompilerGenerated]
	public void set_Level(Loglevels value) { }

	public void Verbose(string division, string verb) { }

	public void Warning(string division, string warn) { }

}

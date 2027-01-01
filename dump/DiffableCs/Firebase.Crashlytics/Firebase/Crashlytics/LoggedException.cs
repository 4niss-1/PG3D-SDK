namespace Firebase.Crashlytics;

internal class LoggedException : Exception
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <Name>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <CustomStackTrace>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Dictionary<string, string>[] <ParsedStackTrace>k__BackingField; //Field offset: 0xA0

	public string CustomStackTrace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public Dictionary<string, string>[] ParsedStackTrace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public LoggedException(string name, string message, string stackTrace) { }

	public static LoggedException FromException(Exception exception) { }

	[CompilerGenerated]
	public string get_CustomStackTrace() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Dictionary<string, string>[] get_ParsedStackTrace() { }

	[CompilerGenerated]
	private void set_CustomStackTrace(string value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_ParsedStackTrace(Dictionary<string, string>[] value) { }

}

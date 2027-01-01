namespace UnityEngine;

public class Logger : ILogger, ILogHandler
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ILogHandler <logHandler>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <logEnabled>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private LogType <filterLogType>k__BackingField; //Field offset: 0x1C

	public LogType filterLogType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool logEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ILogHandler logHandler
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Logger(ILogHandler logHandler) { }

	[CompilerGenerated]
	public LogType get_filterLogType() { }

	[CompilerGenerated]
	public bool get_logEnabled() { }

	[CompilerGenerated]
	public ILogHandler get_logHandler() { }

	private static string GetString(object message) { }

	public bool IsLogTypeAllowed(LogType logType) { }

	public void Log(string tag, object message) { }

	public void Log(object message) { }

	public void Log(LogType logType, string tag, object message) { }

	public void Log(LogType logType, object message, Object context) { }

	public void Log(LogType logType, object message) { }

	public void LogError(string tag, object message) { }

	public void LogException(Exception exception) { }

	public void LogException(Exception exception, Object context) { }

	public void LogFormat(LogType logType, string format, object[] args) { }

	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	public void LogWarning(string tag, object message) { }

	[CompilerGenerated]
	public void set_filterLogType(LogType value) { }

	[CompilerGenerated]
	public void set_logEnabled(bool value) { }

	[CompilerGenerated]
	public void set_logHandler(ILogHandler value) { }

}

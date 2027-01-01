namespace System;

[ComVisible(True)]
public class Exception : ISerializable
{
	internal enum ExceptionMessageKind
	{
		ThreadAbort = 1,
		ThreadInterrupted = 2,
		OutOfMemory = 3,
	}

	[OptionalField]
	private static object s_EDILock; //Field offset: 0x0
	private const int _COMPlusExceptionCode; //Field offset: 0x0
	private string _className; //Field offset: 0x10
	internal string _message; //Field offset: 0x18
	private IDictionary _data; //Field offset: 0x20
	private Exception _innerException; //Field offset: 0x28
	private string _helpURL; //Field offset: 0x30
	private object _stackTrace; //Field offset: 0x38
	private string _stackTraceString; //Field offset: 0x40
	private string _remoteStackTraceString; //Field offset: 0x48
	private int _remoteStackIndex; //Field offset: 0x50
	private object _dynamicMethods; //Field offset: 0x58
	internal int _HResult; //Field offset: 0x60
	private string _source; //Field offset: 0x68
	[OptionalField(VersionAdded = 4)]
	private SafeSerializationManager _safeSerializationManager; //Field offset: 0x70
	internal StackTrace[] captured_traces; //Field offset: 0x78
	private nint[] native_trace_ips; //Field offset: 0x80
	private int caught_in_unmanaged; //Field offset: 0x88

	public virtual IDictionary Data
	{
		 get { } //Length: 105
	}

	public virtual string HelpLink
	{
		 get { } //Length: 5
	}

	public int HResult
	{
		 get { } //Length: 4
		protected set { } //Length: 4
	}

	public Exception InnerException
	{
		 get { } //Length: 5
	}

	public virtual string Message
	{
		 get { } //Length: 280
	}

	public virtual string Source
	{
		 get { } //Length: 327
		 set { } //Length: 13
	}

	public virtual string StackTrace
	{
		 get { } //Length: 63
	}

	private static Exception() { }

	public Exception() { }

	public Exception(string message) { }

	public Exception(string message, Exception innerException) { }

	protected Exception(SerializationInfo info, StreamingContext context) { }

	internal Exception FixRemotingException() { }

	public virtual IDictionary get_Data() { }

	public virtual string get_HelpLink() { }

	public int get_HResult() { }

	public Exception get_InnerException() { }

	public virtual string get_Message() { }

	public virtual string get_Source() { }

	public virtual string get_StackTrace() { }

	public virtual Exception GetBaseException() { }

	private string GetClassName() { }

	internal static string GetMessageFromNativeResources(ExceptionMessageKind kind) { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private string GetStackTrace(bool needFileInfo) { }

	public Type GetType() { }

	private void Init() { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext context) { }

	internal static void ReportUnhandledException(Exception exception) { }

	internal void RestoreExceptionDispatchInfo(ExceptionDispatchInfo exceptionDispatchInfo) { }

	protected void set_HResult(int value) { }

	public virtual void set_Source(string value) { }

	internal void SetErrorCode(int hr) { }

	private string StripFileInfo(string stackTrace, bool isRemoteStackTrace) { }

	private string ToString(bool needFileLineInfo, bool needMessage) { }

	public override string ToString() { }

}

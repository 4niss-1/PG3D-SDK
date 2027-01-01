namespace Firebase.Crashlytics;

internal class ExceptionHandler
{
	private bool isRegistered; //Field offset: 0x10

	public ExceptionHandler() { }

	private string[] getMessageParts(string message) { }

	internal void HandleException(object sender, UnhandledExceptionEventArgs eArgs) { }

	internal void HandleLog(string message, string stackTraceString, LogType type) { }

	internal virtual void LogException(LoggedException e) { }

	internal void Register() { }

}

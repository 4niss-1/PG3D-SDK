namespace GoogleMobileAds.Common;

public class GlobalExceptionHandler
{
	private static GlobalExceptionHandler _instance; //Field offset: 0x0

	public static GlobalExceptionHandler Instance
	{
		 get { } //Length: 424
	}

	public GlobalExceptionHandler() { }

	private void Awake() { }

	public static GlobalExceptionHandler get_Instance() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void OnLogMessageReceivedThreaded(string logString, string stackTrace, LogType type) { }

	public void ReportTrappedException(Exception e, string name = null) { }

	protected override void SendBatch(List<ExceptionReport> batch) { }

	private string Sha256Hash(string rawData) { }

}

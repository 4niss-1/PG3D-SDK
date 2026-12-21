//Type is in global namespace

public class LogsCollector : MonoBehaviour
{
	private List<LogsCollectorLog> 丄上专丌丄业丙丄上; //Field offset: 0x20
	private bool 丏业丈丙三丙丑不丆; //Field offset: 0x28
	public Action<LogsCollectorLog> OnLogDetected; //Field offset: 0x30
	private bool 与三丂丏丞丄丆丄上; //Field offset: 0x38
	private bool 丌丝丂丒丗丛且专丞; //Field offset: 0x39
	[SerializeField]
	private LogType[] logTypes; //Field offset: 0x40
	private bool 丙丕丏东丆丈丌一丑; //Field offset: 0x48

	public List<LogsCollectorLog> 下下丑与丏丗三丅丐
	{
		 get { } //Length: 5
	}

	public LogsCollector() { }

	private void Awake() { }

	public void ClearLogs() { }

	public void EndLogging() { }

	public List<LogsCollectorLog> get_logs() { }

	public List<LogsCollectorLog> logsOfType(LogType 丟丆丆丐丝丙万丑且) { }

	public List<LogsCollectorLog> logsOfTypes(LogType[] 上丄丂不一一丟与丐) { }

	private void OnDestroy() { }

	public void StartLogging(bool 丐丙丄丁丄丞丞丝业 = false) { }

	private void Update() { }

	private void 三世丌丈丆丙丑且丝(string 业丕丘丈三业丐丅丛, string 丈丂丝一丄丕七丑丝, LogType 丟丆丆丐丝丙万丑且) { }

}

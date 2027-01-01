//Type is in global namespace

public class LogsCollector : MonoBehaviour
{
	private List<LogsCollectorLog> 业与世世业丕七丟丌; //Field offset: 0x20
	private bool 丐丂丁丌丞世丕丆丌; //Field offset: 0x28
	public Action<LogsCollectorLog> OnLogDetected; //Field offset: 0x30
	private bool 丟丈丌丆且下丈丒七; //Field offset: 0x38
	private bool 丅丘丏丙丞丐丁东与; //Field offset: 0x39
	[SerializeField]
	private LogType[] logTypes; //Field offset: 0x40
	private bool 不丑一丏上丝丛丗丆; //Field offset: 0x48

	public List<LogsCollectorLog> 丆丟一丁丘丌丆丝丝
	{
		 get { } //Length: 5
	}

	public LogsCollector() { }

	private void Awake() { }

	public void ClearLogs() { }

	public void EndLogging() { }

	public List<LogsCollectorLog> get_logs() { }

	public List<LogsCollectorLog> logsOfType(LogType 丝下专丂下与丛东丏) { }

	public List<LogsCollectorLog> logsOfTypes(LogType[] 丛丑七丂丒丅万丐七) { }

	private void OnDestroy() { }

	public void StartLogging(bool 专丁不丈丅丟丘且丕 = false) { }

	private void Update() { }

	private void 且不丈上丙业下业丌(string 且七丗三丞上丂丅丙, string 丙业丒丁丈丕丁丈万, LogType 丝下专丂下与丛东丏) { }

}

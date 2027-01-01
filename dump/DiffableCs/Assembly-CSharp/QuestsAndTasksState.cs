//Type is in global namespace

public class QuestsAndTasksState
{
	public List<string> CompletedQuests; //Field offset: 0x10
	public List<string> CompletedTasks; //Field offset: 0x18
	public string CurrentTask; //Field offset: 0x20

	public QuestsAndTasksState() { }

}

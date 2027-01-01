namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Command (15))]
public abstract class CommandEventBase`1
{
	private string m_CommandName; //Field offset: 0x0

	public string commandName
	{
		 get { } //Length: 73
		protected set { } //Length: 13
	}

	protected CommandEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public string get_commandName() { }

	public static T GetPooled(Event systemEvent) { }

	public static T GetPooled(string commandName) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected void set_commandName(string value) { }

}

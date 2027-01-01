namespace UnityEngine.UIElements;

[EventCategory(EventCategory::ChangePanel (12))]
public abstract class PanelChangedEventBase`1
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private IPanel <originPanel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private IPanel <destinationPanel>k__BackingField; //Field offset: 0x0

	public IPanel destinationPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IPanel originPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected PanelChangedEventBase`1() { }

	[CompilerGenerated]
	public IPanel get_destinationPanel() { }

	[CompilerGenerated]
	public IPanel get_originPanel() { }

	public static T GetPooled(IPanel originPanel, IPanel destinationPanel) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_destinationPanel(IPanel value) { }

	[CompilerGenerated]
	private void set_originPanel(IPanel value) { }

}

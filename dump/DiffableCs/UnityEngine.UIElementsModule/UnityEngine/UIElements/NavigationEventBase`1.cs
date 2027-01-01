namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Navigation (14))]
public abstract class NavigationEventBase`1 : INavigationEvent
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private NavigationDeviceType <deviceType>k__BackingField; //Field offset: 0x0

	public bool altKey
	{
		 get { } //Length: 10
	}

	internal NavigationDeviceType deviceType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		protected set { } //Length: 4
	}

	public bool shiftKey
	{
		 get { } //Length: 10
	}

	protected NavigationEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public bool get_altKey() { }

	[CompilerGenerated]
	internal NavigationDeviceType get_deviceType() { }

	[CompilerGenerated]
	public EventModifiers get_modifiers() { }

	public bool get_shiftKey() { }

	internal static T GetPooled(NavigationDeviceType deviceType, EventModifiers modifiers = 0) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_deviceType(NavigationDeviceType value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

}

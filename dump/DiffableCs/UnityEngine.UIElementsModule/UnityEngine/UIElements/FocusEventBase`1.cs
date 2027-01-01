namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Focus (11))]
public abstract class FocusEventBase`1
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Focusable <relatedTarget>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private FocusChangeDirection <direction>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private FocusController <focusController>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <IsFocusDelegated>k__BackingField; //Field offset: 0x0

	public FocusChangeDirection direction
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected FocusController focusController
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool IsFocusDelegated
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public Focusable relatedTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected FocusEventBase`1() { }

	[CompilerGenerated]
	public FocusChangeDirection get_direction() { }

	[CompilerGenerated]
	protected FocusController get_focusController() { }

	[CompilerGenerated]
	internal bool get_IsFocusDelegated() { }

	[CompilerGenerated]
	public Focusable get_relatedTarget() { }

	public static T GetPooled(IEventHandler target, Focusable relatedTarget, FocusChangeDirection direction, FocusController focusController, bool bIsFocusDelegated = false) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_direction(FocusChangeDirection value) { }

	[CompilerGenerated]
	private void set_focusController(FocusController value) { }

	[CompilerGenerated]
	private void set_IsFocusDelegated(bool value) { }

	[CompilerGenerated]
	private void set_relatedTarget(Focusable value) { }

}

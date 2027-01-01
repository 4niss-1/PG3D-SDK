namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Pointer (1))]
public abstract class MouseEventBase`1 : IMouseEvent, IMouseEventInternal, IPointerOrMouseEvent
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector2 <mousePosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector2 <localMousePosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Vector2 <mouseDelta>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <clickCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private IPointerEvent <sourcePointerEvent>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <recomputeTopElementUnderMouse>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Nullable<Ray> <panelRay>k__BackingField; //Field offset: 0x0

	public int button
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		protected set { } //Length: 7
	}

	public int clickCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		protected set { } //Length: 7
	}

	public bool commandKey
	{
		 get { } //Length: 10
	}

	public bool ctrlKey
	{
		 get { } //Length: 10
	}

	public override IEventHandler currentTarget
	{
		 get { } //Length: 25
		internal set { } //Length: 265
	}

	public Vector2 localMousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		protected set { } //Length: 4
	}

	public Vector2 mouseDelta
	{
		[CompilerGenerated]
		 get { } //Length: 22
		[CompilerGenerated]
		protected set { } //Length: 5
	}

	public Vector2 mousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		protected set { } //Length: 5
	}

	internal Nullable<Ray> panelRay
	{
		[CompilerGenerated]
		 get { } //Length: 36
		[CompilerGenerated]
		 set { } //Length: 33
	}

	public int pressedButtons
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		protected set { } //Length: 7
	}

	internal bool recomputeTopElementUnderMouse
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal IPointerEvent sourcePointerEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	private IPointerEvent UnityEngine.UIElements.IMouseEventInternal.sourcePointerEvent
	{
		 get { } //Length: 8
	}

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.deltaPosition
	{
		 set { } //Length: 33
	}

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.panelRay
	{
		 get { } //Length: 36
	}

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.position
	{
		 get { } //Length: 29
	}

	protected MouseEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	[CompilerGenerated]
	public int get_button() { }

	[CompilerGenerated]
	public int get_clickCount() { }

	public bool get_commandKey() { }

	public bool get_ctrlKey() { }

	public override IEventHandler get_currentTarget() { }

	[CompilerGenerated]
	public Vector2 get_localMousePosition() { }

	[CompilerGenerated]
	public EventModifiers get_modifiers() { }

	[CompilerGenerated]
	public Vector2 get_mouseDelta() { }

	[CompilerGenerated]
	public Vector2 get_mousePosition() { }

	[CompilerGenerated]
	internal Nullable<Ray> get_panelRay() { }

	[CompilerGenerated]
	public int get_pressedButtons() { }

	[CompilerGenerated]
	internal bool get_recomputeTopElementUnderMouse() { }

	[CompilerGenerated]
	internal IPointerEvent get_sourcePointerEvent() { }

	public static T GetPooled(IMouseEvent triggerEvent) { }

	internal static T GetPooled(IMouseEvent triggerEvent, Vector2 mousePosition) { }

	public static T GetPooled(Event systemEvent) { }

	protected static T GetPooled(IPointerEvent pointerEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	protected internal override void PreDispatch(IPanel panel) { }

	[CompilerGenerated]
	protected void set_button(int value) { }

	[CompilerGenerated]
	protected void set_clickCount(int value) { }

	internal override void set_currentTarget(IEventHandler value) { }

	[CompilerGenerated]
	internal void set_localMousePosition(Vector2 value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

	[CompilerGenerated]
	protected void set_mouseDelta(Vector2 value) { }

	[CompilerGenerated]
	protected void set_mousePosition(Vector2 value) { }

	[CompilerGenerated]
	internal void set_panelRay(Nullable<Ray> value) { }

	[CompilerGenerated]
	protected void set_pressedButtons(int value) { }

	[CompilerGenerated]
	internal void set_recomputeTopElementUnderMouse(bool value) { }

	[CompilerGenerated]
	internal void set_sourcePointerEvent(IPointerEvent value) { }

	private IPointerEvent UnityEngine.UIElements.IMouseEventInternal.get_sourcePointerEvent() { }

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.get_panelRay() { }

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.get_position() { }

	private void UnityEngine.UIElements.IPointerOrMouseEvent.set_deltaPosition(Vector3 value) { }

}

namespace UnityEngine.UIElements;

[EventCategory(EventCategory::PointerMove (2))]
public sealed class PointerMoveEvent
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PointerMoveEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <isHandledByDraggable>k__BackingField; //Field offset: 0x120

	internal bool isHandledByDraggable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal bool isPointerDown
	{
		 get { } //Length: 94
	}

	internal bool isPointerUp
	{
		 get { } //Length: 96
	}

	private static PointerMoveEvent() { }

	public PointerMoveEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	[CompilerGenerated]
	internal bool get_isHandledByDraggable() { }

	internal bool get_isPointerDown() { }

	internal bool get_isPointerUp() { }

	internal override IMouseEvent GetPooledCompatibilityMouseEvent() { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	protected internal override void PreDispatch(IPanel panel) { }

	[CompilerGenerated]
	internal void set_isHandledByDraggable(bool value) { }

}

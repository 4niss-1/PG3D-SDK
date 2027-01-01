namespace System.Reflection;

public abstract class EventInfo : MemberInfo
{
	private delegate AddEventAdapter
	{

		public AddEventAdapter(object object, nint method) { }

		public virtual void Invoke(object _this, Delegate dele) { }

	}

	private AddEventAdapter cached_add_event; //Field offset: 0x10

	public abstract EventAttributes Attributes
	{
		 get { } //Length: 0
	}

	public virtual Type EventHandlerType
	{
		 get { } //Length: 305
	}

	public bool IsSpecialName
	{
		 get { } //Length: 36
	}

	public override MemberTypes MemberType
	{
		 get { } //Length: 6
	}

	protected EventInfo() { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual void AddEventHandler(object target, Delegate handler) { }

	public override bool Equals(object obj) { }

	public abstract EventAttributes get_Attributes() { }

	public virtual Type get_EventHandlerType() { }

	public bool get_IsSpecialName() { }

	public override MemberTypes get_MemberType() { }

	public MethodInfo GetAddMethod() { }

	public abstract MethodInfo GetAddMethod(bool nonPublic) { }

	internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType) { }

	public override int GetHashCode() { }

	public abstract MethodInfo GetRaiseMethod(bool nonPublic) { }

	public abstract MethodInfo GetRemoveMethod(bool nonPublic) { }

	public MethodInfo GetRemoveMethod() { }

	private static EventInfo internal_from_handle_type(nint event_handle, nint type_handle) { }

	public static bool op_Equality(EventInfo left, EventInfo right) { }

	public static bool op_Inequality(EventInfo left, EventInfo right) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual void RemoveEventHandler(object target, Delegate handler) { }

}

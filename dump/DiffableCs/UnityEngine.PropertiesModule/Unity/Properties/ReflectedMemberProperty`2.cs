namespace Unity.Properties;

public class ReflectedMemberProperty`2
{
	private delegate GetClassValueAction
	{

		public GetClassValueAction(object object, nint method) { }

		public virtual TValue Invoke(TContainer container) { }

	}

	private delegate GetStructValueAction
	{

		public GetStructValueAction(object object, nint method) { }

		public virtual TValue Invoke(ref TContainer container) { }

	}

	private delegate SetClassValueAction
	{

		public SetClassValueAction(object object, nint method) { }

		public virtual void Invoke(TContainer container, TValue value) { }

	}

	private delegate SetStructValueAction
	{

		public SetStructValueAction(object object, nint method) { }

		public virtual void Invoke(ref TContainer container, TValue value) { }

	}

	private readonly IMemberInfo m_Info; //Field offset: 0x0
	private readonly bool m_IsStructContainerType; //Field offset: 0x0
	private GetStructValueAction<TContainer, TValue> m_GetStructValueAction; //Field offset: 0x0
	private SetStructValueAction<TContainer, TValue> m_SetStructValueAction; //Field offset: 0x0
	private GetClassValueAction<TContainer, TValue> m_GetClassValueAction; //Field offset: 0x0
	private SetClassValueAction<TContainer, TValue> m_SetClassValueAction; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

	public override bool IsReadOnly
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal ReflectedMemberProperty`2(IMemberInfo info, string name) { }

	[CompilerGenerated]
	public override bool get_IsReadOnly() { }

	[CompilerGenerated]
	public override string get_Name() { }

	public override TValue GetValue(ref TContainer container) { }

	public override void SetValue(ref TContainer container, TValue value) { }

}

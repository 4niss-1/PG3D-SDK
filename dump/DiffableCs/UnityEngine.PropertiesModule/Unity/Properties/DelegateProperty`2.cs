namespace Unity.Properties;

public class DelegateProperty`2
{
	private readonly PropertyGetter<TContainer, TValue> m_Getter; //Field offset: 0x0
	private readonly PropertySetter<TContainer, TValue> m_Setter; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly string <Name>k__BackingField; //Field offset: 0x0

	public override bool IsReadOnly
	{
		 get { } //Length: 9
	}

	public override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DelegateProperty`2(string name, PropertyGetter<TContainer, TValue> getter, PropertySetter<TContainer, TValue> setter = null) { }

	public override bool get_IsReadOnly() { }

	[CompilerGenerated]
	public override string get_Name() { }

	public override TValue GetValue(ref TContainer container) { }

	public override void SetValue(ref TContainer container, TValue value) { }

}

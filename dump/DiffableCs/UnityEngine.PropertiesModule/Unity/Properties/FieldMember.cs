namespace Unity.Properties;

[IsReadOnly]
internal struct FieldMember : IMemberInfo
{
	internal readonly FieldInfo m_FieldInfo; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly string <Name>k__BackingField; //Field offset: 0x8

	public bool IsReadOnly
	{
		 get { } //Length: 28
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Type ValueType
	{
		 get { } //Length: 41
	}

	public FieldMember(FieldInfo fieldInfo) { }

	public bool get_IsReadOnly() { }

	[CompilerGenerated]
	public string get_Name() { }

	public Type get_ValueType() { }

	public IEnumerable<Attribute> GetCustomAttributes() { }

	public object GetValue(object obj) { }

	public void SetValue(object obj, object value) { }

}

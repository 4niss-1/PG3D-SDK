namespace MoonSharp.Interpreter.Interop;

internal class DynValueMemberDescriptor : IMemberDescriptor, IWireableDescriptor
{
	private DynValue m_Value; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private MemberDescriptorAccess <MemberAccess>k__BackingField; //Field offset: 0x20

	public bool IsStatic
	{
		 get { } //Length: 3
	}

	public MemberDescriptorAccess MemberAccess
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual DynValue Value
	{
		 get { } //Length: 5
	}

	protected DynValueMemberDescriptor(string name, string serializedTableValue) { }

	protected DynValueMemberDescriptor(string name) { }

	public DynValueMemberDescriptor(string name, DynValue value) { }

	public bool get_IsStatic() { }

	[CompilerGenerated]
	public MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public string get_Name() { }

	public virtual DynValue get_Value() { }

	public DynValue GetValue(Script script, object obj) { }

	public void PrepareForWiring(Table t) { }

	[CompilerGenerated]
	private void set_MemberAccess(MemberDescriptorAccess value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public void SetValue(Script script, object obj, DynValue value) { }

}

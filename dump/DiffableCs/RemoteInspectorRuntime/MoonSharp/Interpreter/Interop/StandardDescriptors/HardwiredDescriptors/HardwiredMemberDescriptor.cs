namespace MoonSharp.Interpreter.Interop.StandardDescriptors.HardwiredDescriptors;

internal abstract class HardwiredMemberDescriptor : IMemberDescriptor
{
	[CompilerGenerated]
	private Type <MemberType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsStatic>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private MemberDescriptorAccess <MemberAccess>k__BackingField; //Field offset: 0x28

	public bool IsStatic
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MemberDescriptorAccess MemberAccess
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Type MemberType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected HardwiredMemberDescriptor(Type memberType, string name, bool isStatic, MemberDescriptorAccess access) { }

	[CompilerGenerated]
	public bool get_IsStatic() { }

	[CompilerGenerated]
	public MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public Type get_MemberType() { }

	[CompilerGenerated]
	public string get_Name() { }

	public DynValue GetValue(Script script, object obj) { }

	protected virtual object GetValueImpl(Script script, object obj) { }

	[CompilerGenerated]
	private void set_IsStatic(bool value) { }

	[CompilerGenerated]
	private void set_MemberAccess(MemberDescriptorAccess value) { }

	[CompilerGenerated]
	private void set_MemberType(Type value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	public void SetValue(Script script, object obj, DynValue value) { }

	protected virtual void SetValueImpl(Script script, object obj, object value) { }

}

namespace MoonSharp.Interpreter.Interop;

internal class ValueTypeDefaultCtorMemberDescriptor : IOverloadableMemberDescriptor, IMemberDescriptor, IWireableDescriptor
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <ValueTypeDefaultCtor>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ParameterDescriptor[] <Parameters>k__BackingField; //Field offset: 0x20

	public Type ExtensionMethodType
	{
		 get { } //Length: 3
	}

	public bool IsStatic
	{
		 get { } //Length: 3
	}

	public MemberDescriptorAccess MemberAccess
	{
		 get { } //Length: 6
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ParameterDescriptor[] Parameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string SortDiscriminant
	{
		 get { } //Length: 44
	}

	public Type ValueTypeDefaultCtor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Type VarArgsArrayType
	{
		 get { } //Length: 3
	}

	public Type VarArgsElementType
	{
		 get { } //Length: 3
	}

	public ValueTypeDefaultCtorMemberDescriptor(Type valueType) { }

	public DynValue Execute(Script script, object obj, ScriptExecutionContext context, CallbackArguments args) { }

	public Type get_ExtensionMethodType() { }

	public bool get_IsStatic() { }

	public MemberDescriptorAccess get_MemberAccess() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public ParameterDescriptor[] get_Parameters() { }

	public string get_SortDiscriminant() { }

	[CompilerGenerated]
	public Type get_ValueTypeDefaultCtor() { }

	public Type get_VarArgsArrayType() { }

	public Type get_VarArgsElementType() { }

	public DynValue GetValue(Script script, object obj) { }

	public void PrepareForWiring(Table t) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Parameters(ParameterDescriptor[] value) { }

	[CompilerGenerated]
	private void set_ValueTypeDefaultCtor(Type value) { }

	public void SetValue(Script script, object obj, DynValue value) { }

}

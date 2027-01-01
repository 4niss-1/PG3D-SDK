namespace UnityEngine.Bindings;

[AttributeUsage(28)]
[VisibleToOtherModules]
internal class NativeTypeAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <IntermediateScriptingStructName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private CodegenOptions <CodegenOptions>k__BackingField; //Field offset: 0x20

	public CodegenOptions CodegenOptions
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Header
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string IntermediateScriptingStructName
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public NativeTypeAttribute() { }

	public NativeTypeAttribute(CodegenOptions codegenOptions) { }

	public NativeTypeAttribute(string header) { }

	public NativeTypeAttribute(CodegenOptions codegenOptions, string intermediateStructName) { }

	[CompilerGenerated]
	public void set_CodegenOptions(CodegenOptions value) { }

	[CompilerGenerated]
	public void set_Header(string value) { }

	[CompilerGenerated]
	public void set_IntermediateScriptingStructName(string value) { }

}

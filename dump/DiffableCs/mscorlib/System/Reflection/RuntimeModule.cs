namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Module))]
[ComVisible(True)]
internal class RuntimeModule : Module
{
	internal nint _impl; //Field offset: 0x10
	internal Assembly assembly; //Field offset: 0x18
	internal string fqname; //Field offset: 0x20
	internal string name; //Field offset: 0x28
	internal string scopename; //Field offset: 0x30
	internal bool is_resource; //Field offset: 0x38
	internal int token; //Field offset: 0x3C

	public override Assembly Assembly
	{
		 get { } //Length: 5
	}

	public override string FullyQualifiedName
	{
		 get { } //Length: 5
	}

	public override Guid ModuleVersionId
	{
		 get { } //Length: 48
	}

	public override string Name
	{
		 get { } //Length: 5
	}

	public override string ScopeName
	{
		 get { } //Length: 5
	}

	public RuntimeModule() { }

	public override Assembly get_Assembly() { }

	public override string get_FullyQualifiedName() { }

	public override Guid get_ModuleVersionId() { }

	public override string get_Name() { }

	public override string get_ScopeName() { }

	public override object[] GetCustomAttributes(bool inherit) { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	private static void GetGuidInternal(nint module, byte[] guid) { }

	internal override Guid GetModuleVersionId() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal RuntimeAssembly GetRuntimeAssembly() { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	public override bool IsResource() { }

	internal static nint[] ptrs_from_types(Type[] types) { }

	internal static Exception resolve_token_exception(string name, int metadataToken, ResolveTokenError error, string tokenType) { }

	internal static MemberInfo ResolveMember(Module module, nint monoModule, int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	public override MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments) { }

	internal static MemberInfo ResolveMemberToken(nint module, int token, nint[] type_args, nint[] method_args, out ResolveTokenError error) { }

}

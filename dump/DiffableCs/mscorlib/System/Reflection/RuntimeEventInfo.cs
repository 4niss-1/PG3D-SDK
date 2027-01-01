namespace System.Reflection;

internal sealed class RuntimeEventInfo : EventInfo, ISerializable
{
	private nint klass; //Field offset: 0x18
	private nint handle; //Field offset: 0x20

	public override EventAttributes Attributes
	{
		 get { } //Length: 46
	}

	internal BindingFlags BindingFlags
	{
		 get { } //Length: 363
	}

	public override Type DeclaringType
	{
		 get { } //Length: 47
	}

	public override int MetadataToken
	{
		 get { } //Length: 5
	}

	public override Module Module
	{
		 get { } //Length: 35
	}

	public override string Name
	{
		 get { } //Length: 47
	}

	public override Type ReflectedType
	{
		 get { } //Length: 47
	}

	private RuntimeType ReflectedTypeInternal
	{
		 get { } //Length: 125
	}

	public RuntimeEventInfo() { }

	public override EventAttributes get_Attributes() { }

	internal BindingFlags get_BindingFlags() { }

	public override Type get_DeclaringType() { }

	private static void get_event_info(RuntimeEventInfo ev, out MonoEventInfo info) { }

	internal static int get_metadata_token(RuntimeEventInfo monoEvent) { }

	public override int get_MetadataToken() { }

	public override Module get_Module() { }

	public override string get_Name() { }

	public override Type get_ReflectedType() { }

	private RuntimeType get_ReflectedTypeInternal() { }

	public override MethodInfo GetAddMethod(bool nonPublic) { }

	internal BindingFlags GetBindingFlags() { }

	public override object[] GetCustomAttributes(bool inherit) { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	internal RuntimeType GetDeclaringTypeInternal() { }

	internal static MonoEventInfo GetEventInfo(RuntimeEventInfo ev) { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override MethodInfo GetRaiseMethod(bool nonPublic) { }

	public override MethodInfo GetRemoveMethod(bool nonPublic) { }

	internal RuntimeModule GetRuntimeModule() { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	public override string ToString() { }

}

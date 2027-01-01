namespace Mono;

internal static class RuntimeStructs
{
	internal struct GenericParamInfo
	{
		internal MonoClass* pklass; //Field offset: 0x0
		internal nint name; //Field offset: 0x8
		internal ushort flags; //Field offset: 0x10
		internal uint token; //Field offset: 0x14
		internal MonoClass** constraints; //Field offset: 0x18

	}

	internal struct GPtrArray
	{
		internal nint* data; //Field offset: 0x0
		internal int len; //Field offset: 0x8

	}

	internal struct MonoClass
	{

	}

	internal struct RemoteClass
	{
		internal nint default_vtable; //Field offset: 0x0
		internal nint xdomain_vtable; //Field offset: 0x8
		internal MonoClass* proxy_class; //Field offset: 0x10
		internal nint proxy_class_name; //Field offset: 0x18
		internal uint interface_count; //Field offset: 0x20

	}


}

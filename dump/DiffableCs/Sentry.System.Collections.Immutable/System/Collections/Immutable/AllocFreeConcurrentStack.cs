namespace System.Collections.Immutable;

internal static class AllocFreeConcurrentStack
{
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[ThreadStatic]
	internal static Dictionary<Type, object> t_stacks; //Field offset: 0x80000000

}

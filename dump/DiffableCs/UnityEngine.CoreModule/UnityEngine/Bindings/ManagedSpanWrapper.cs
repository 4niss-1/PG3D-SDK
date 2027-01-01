namespace UnityEngine.Bindings;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[VisibleToOtherModules]
internal struct ManagedSpanWrapper
{
	public readonly void* begin; //Field offset: 0x0
	public readonly int length; //Field offset: 0x8

	public ManagedSpanWrapper(void* begin, int length) { }

	public static ReadOnlySpan<T> ToReadOnlySpan(ManagedSpanWrapper spanWrapper) { }

}

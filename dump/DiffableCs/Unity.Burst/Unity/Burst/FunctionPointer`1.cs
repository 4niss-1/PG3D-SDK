namespace Unity.Burst;

[IsReadOnly]
public struct FunctionPointer`1
{
	[NativeDisableUnsafePtrRestriction]
	private readonly nint _ptr; //Field offset: 0x0

	public T Invoke
	{
		 get { } //Length: 118
	}

	public FunctionPointer`1(nint ptr) { }

	public T get_Invoke() { }

}

namespace Mono.Btls;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal delegate MonoBtlsVerifyCallback
{

	public MonoBtlsVerifyCallback(object object, nint method) { }

	public virtual int Invoke(MonoBtlsX509StoreCtx ctx) { }

}

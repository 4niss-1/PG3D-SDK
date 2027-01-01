namespace Mono.Btls;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal delegate MonoBtlsServerNameCallback
{

	public MonoBtlsServerNameCallback(object object, nint method) { }

	public virtual int Invoke() { }

}

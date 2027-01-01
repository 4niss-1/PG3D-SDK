namespace Mono.Btls;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal delegate MonoBtlsSelectCallback
{

	public MonoBtlsSelectCallback(object object, nint method) { }

	public virtual int Invoke(string[] acceptableIssuers) { }

}

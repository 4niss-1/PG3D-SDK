namespace Mono.Btls;

internal abstract class MonoBtlsX509LookupMono : MonoBtlsObject
{
	internal class BoringX509LookupMonoHandle : MonoBtlsHandle
	{

		public BoringX509LookupMonoHandle(nint handle) { }

		protected override bool ReleaseHandle() { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate BySubjectFunc
	{

		public BySubjectFunc(object object, nint method) { }

		public virtual int Invoke(nint instance, nint name, out nint x509_ptr) { }

	}

	private GCHandle gch; //Field offset: 0x20
	private nint instance; //Field offset: 0x28
	private BySubjectFunc bySubjectFunc; //Field offset: 0x30
	private nint bySubjectFuncPtr; //Field offset: 0x38
	private MonoBtlsX509Lookup lookup; //Field offset: 0x40

	internal BoringX509LookupMonoHandle Handle
	{
		 get { } //Length: 113
	}

	internal MonoBtlsX509LookupMono() { }

	protected void AddCertificate(MonoBtlsX509 certificate) { }

	protected override void Close() { }

	internal BoringX509LookupMonoHandle get_Handle() { }

	internal void Install(MonoBtlsX509Lookup lookup) { }

	private static int mono_btls_x509_lookup_mono_free(nint handle) { }

	private static void mono_btls_x509_lookup_mono_init(nint handle, nint instance, nint by_subject_func) { }

	private static nint mono_btls_x509_lookup_mono_new() { }

	protected abstract MonoBtlsX509 OnGetBySubject(MonoBtlsX509Name name) { }

	[MonoPInvokeCallback(typeof(BySubjectFunc))]
	private static int OnGetBySubject(nint instance, nint name_ptr, out nint x509_ptr) { }

}

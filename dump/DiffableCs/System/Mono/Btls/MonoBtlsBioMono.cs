namespace Mono.Btls;

internal class MonoBtlsBioMono : MonoBtlsBio
{
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate BioControlFunc
	{

		public BioControlFunc(object object, nint method) { }

		public virtual long Invoke(nint bio, ControlCommand command, long arg) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate BioReadFunc
	{

		public BioReadFunc(object object, nint method) { }

		public virtual int Invoke(nint bio, nint data, int dataLength, out int wantMore) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	private delegate BioWriteFunc
	{

		public BioWriteFunc(object object, nint method) { }

		public virtual int Invoke(nint bio, nint data, int dataLength) { }

	}

	private enum ControlCommand
	{
		Flush = 1,
	}

	private GCHandle handle; //Field offset: 0x20
	private nint instance; //Field offset: 0x28
	private BioReadFunc readFunc; //Field offset: 0x30
	private BioWriteFunc writeFunc; //Field offset: 0x38
	private BioControlFunc controlFunc; //Field offset: 0x40
	private nint readFuncPtr; //Field offset: 0x48
	private nint writeFuncPtr; //Field offset: 0x50
	private nint controlFuncPtr; //Field offset: 0x58
	private IMonoBtlsBioMono backend; //Field offset: 0x60

	public MonoBtlsBioMono(IMonoBtlsBioMono backend) { }

	protected override void Close() { }

	private long Control(ControlCommand command, long arg) { }

	[MonoPInvokeCallback(typeof(BioControlFunc))]
	private static long Control(nint instance, ControlCommand command, long arg) { }

	private static void mono_btls_bio_mono_initialize(nint handle, nint instance, nint readFunc, nint writeFunc, nint controlFunc) { }

	private static nint mono_btls_bio_mono_new() { }

	private int OnRead(nint data, int dataLength, out int wantMore) { }

	[MonoPInvokeCallback(typeof(BioReadFunc))]
	private static int OnRead(nint instance, nint data, int dataLength, out int wantMore) { }

	private int OnWrite(nint data, int dataLength) { }

	[MonoPInvokeCallback(typeof(BioWriteFunc))]
	private static int OnWrite(nint instance, nint data, int dataLength) { }

}

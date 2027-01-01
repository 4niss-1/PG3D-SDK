namespace Mono.Btls;

internal abstract class MonoBtlsObject : IDisposable
{
	protected internal abstract class MonoBtlsHandle : SafeHandle
	{

		public override bool IsInvalid
		{
			 get { } //Length: 9
		}

		internal MonoBtlsHandle(nint handle, bool ownsHandle) { }

		public override bool get_IsInvalid() { }

	}

	private MonoBtlsHandle handle; //Field offset: 0x10
	private Exception lastError; //Field offset: 0x18

	internal MonoBtlsHandle Handle
	{
		 get { } //Length: 26
	}

	public bool IsValid
	{
		 get { } //Length: 51
	}

	internal MonoBtlsObject(MonoBtlsHandle handle) { }

	protected void CheckError(bool ok, string callerName = null) { }

	protected void CheckError(int ret, string callerName = null) { }

	protected internal void CheckLastError(string callerName = null) { }

	protected void CheckThrow() { }

	protected virtual void Close() { }

	protected void Dispose(bool disposing) { }

	public void Dispose() { }

	protected override void Finalize() { }

	protected void FreeDataPtr(nint data) { }

	internal MonoBtlsHandle get_Handle() { }

	public bool get_IsValid() { }

	private static void mono_btls_free(nint data) { }

	protected Exception SetException(Exception ex) { }

}

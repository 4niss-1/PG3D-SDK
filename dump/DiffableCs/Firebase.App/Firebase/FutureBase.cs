namespace Firebase;

internal class FutureBase : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	internal FutureBase(nint cPtr, bool cMemoryOwn) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	public int error() { }

	public string error_message() { }

	protected override void Finalize() { }

	public FutureStatus status() { }

}

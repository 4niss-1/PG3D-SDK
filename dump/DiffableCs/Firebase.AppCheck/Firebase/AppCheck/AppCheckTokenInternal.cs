namespace Firebase.AppCheck;

internal class AppCheckTokenInternal : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	public long expire_time_millis
	{
		 get { } //Length: 293
	}

	public string token
	{
		 get { } //Length: 321
	}

	internal AppCheckTokenInternal(nint cPtr, bool cMemoryOwn) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public long get_expire_time_millis() { }

	public string get_token() { }

}

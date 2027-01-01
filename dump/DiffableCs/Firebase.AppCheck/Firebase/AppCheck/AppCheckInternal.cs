namespace Firebase.AppCheck;

internal class AppCheckInternal : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	internal AppCheckInternal(nint cPtr, bool cMemoryOwn) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public Task<AppCheckTokenInternal> GetAppCheckTokenAsync(bool forceRefresh) { }

	internal static HandleRef getCPtr(AppCheckInternal obj) { }

	internal static AppCheckInternal GetInstance(FirebaseApp app) { }

	public void SetTokenAutoRefreshEnabled(bool isTokenAutoRefreshEnabled) { }

}

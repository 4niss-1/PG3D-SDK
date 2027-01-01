namespace Sentry.Unity;

public delegate Il2CppNativeStackTrace
{

	public Il2CppNativeStackTrace(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(nint exc, out nint addresses, out int numFrames, out string imageUUID, out string imageName, AsyncCallback callback, object object) { }

	[NullableContext(2)]
	public virtual void EndInvoke(out nint addresses, out int numFrames, out string imageUUID, out string imageName, IAsyncResult result) { }

	[NullableContext(2)]
	public virtual void Invoke(nint exc, out nint addresses, out int numFrames, out string imageUUID, out string imageName) { }

}

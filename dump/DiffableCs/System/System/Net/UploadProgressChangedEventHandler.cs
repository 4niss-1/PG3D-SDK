namespace System.Net;

public delegate UploadProgressChangedEventHandler
{

	public UploadProgressChangedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, UploadProgressChangedEventArgs e) { }

}

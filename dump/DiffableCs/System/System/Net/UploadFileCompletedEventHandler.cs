namespace System.Net;

public delegate UploadFileCompletedEventHandler
{

	public UploadFileCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, UploadFileCompletedEventArgs e) { }

}

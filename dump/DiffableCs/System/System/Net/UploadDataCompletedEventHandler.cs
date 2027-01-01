namespace System.Net;

public delegate UploadDataCompletedEventHandler
{

	public UploadDataCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, UploadDataCompletedEventArgs e) { }

}

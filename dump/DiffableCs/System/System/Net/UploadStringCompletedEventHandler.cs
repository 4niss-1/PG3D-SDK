namespace System.Net;

public delegate UploadStringCompletedEventHandler
{

	public UploadStringCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, UploadStringCompletedEventArgs e) { }

}

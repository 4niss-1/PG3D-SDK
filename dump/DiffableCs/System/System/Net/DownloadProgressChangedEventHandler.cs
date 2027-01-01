namespace System.Net;

public delegate DownloadProgressChangedEventHandler
{

	public DownloadProgressChangedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DownloadProgressChangedEventArgs e) { }

}

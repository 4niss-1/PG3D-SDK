namespace System.Net;

public delegate DownloadDataCompletedEventHandler
{

	public DownloadDataCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DownloadDataCompletedEventArgs e) { }

}

namespace System.Net;

public delegate DownloadStringCompletedEventHandler
{

	public DownloadStringCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DownloadStringCompletedEventArgs e) { }

}

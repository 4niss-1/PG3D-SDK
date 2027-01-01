namespace System.Net;

public delegate BindIPEndPoint
{

	public BindIPEndPoint(object object, nint method) { }

	public virtual IPEndPoint Invoke(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount) { }

}

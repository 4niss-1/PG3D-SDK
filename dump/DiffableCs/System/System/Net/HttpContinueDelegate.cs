namespace System.Net;

public delegate HttpContinueDelegate
{

	public HttpContinueDelegate(object object, nint method) { }

	public virtual void Invoke(int StatusCode, WebHeaderCollection httpHeaders) { }

}

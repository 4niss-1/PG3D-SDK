namespace System.Net;

public delegate OpenReadCompletedEventHandler
{

	public OpenReadCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, OpenReadCompletedEventArgs e) { }

}

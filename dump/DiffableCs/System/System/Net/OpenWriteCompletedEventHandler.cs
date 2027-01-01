namespace System.Net;

public delegate OpenWriteCompletedEventHandler
{

	public OpenWriteCompletedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, OpenWriteCompletedEventArgs e) { }

}

namespace System.Diagnostics;

public delegate DataReceivedEventHandler
{

	public DataReceivedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DataReceivedEventArgs e) { }

}

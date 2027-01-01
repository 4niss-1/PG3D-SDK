namespace BestHTTP.SocketIO.Events;

public delegate SocketIOAckCallback
{

	public SocketIOAckCallback(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(Socket socket, Packet packet, object[] args, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(Socket socket, Packet packet, object[] args) { }

}

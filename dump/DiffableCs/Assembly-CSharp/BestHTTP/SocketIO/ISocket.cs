namespace BestHTTP.SocketIO;

public interface ISocket
{

	public void Disconnect(bool remove) { }

	public void EmitError(SocketIOErrors errCode, string msg) { }

	public void EmitEvent(SocketIOEventTypes type, object[] args) { }

	public void EmitEvent(string eventName, object[] args) { }

	public void OnPacket(Packet packet) { }

	public void Open() { }

}

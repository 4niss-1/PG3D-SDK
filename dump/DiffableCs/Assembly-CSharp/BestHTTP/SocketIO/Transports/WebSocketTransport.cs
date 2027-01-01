namespace BestHTTP.SocketIO.Transports;

internal sealed class WebSocketTransport : ITransport
{
	[CompilerGenerated]
	private TransportStates <State>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SocketManager <Manager>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private WebSocket <Implementation>k__BackingField; //Field offset: 0x20
	private Packet PacketWithAttachment; //Field offset: 0x28
	private byte[] Buffer; //Field offset: 0x30

	public WebSocket Implementation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsPollingInProgress
	{
		 get { } //Length: 3
	}

	public bool IsRequestInProgress
	{
		 get { } //Length: 3
	}

	public SocketManager Manager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TransportStates State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TransportTypes Type
	{
		 get { } //Length: 6
	}

	public WebSocketTransport(SocketManager manager) { }

	public void Close() { }

	[CompilerGenerated]
	public WebSocket get_Implementation() { }

	public bool get_IsPollingInProgress() { }

	public bool get_IsRequestInProgress() { }

	[CompilerGenerated]
	public SocketManager get_Manager() { }

	[CompilerGenerated]
	public TransportStates get_State() { }

	public TransportTypes get_Type() { }

	private void LogRecieve(Packet packet) { }

	private void LogSend(Packet packet, StringBuilder sendLog) { }

	private void OnBinary(WebSocket ws, byte[] data) { }

	private void OnClosed(WebSocket ws, ushort code, string message) { }

	private void OnError(WebSocket ws, Exception ex) { }

	private void OnMessage(WebSocket ws, string message) { }

	private void OnOpen(WebSocket ws) { }

	private void OnPacket(Packet packet) { }

	public void Open() { }

	public void Poll() { }

	public void Send(Packet packet) { }

	public void Send(List<Packet> packets) { }

	[CompilerGenerated]
	private void set_Implementation(WebSocket value) { }

	[CompilerGenerated]
	private void set_Manager(SocketManager value) { }

	[CompilerGenerated]
	private void set_State(TransportStates value) { }

}

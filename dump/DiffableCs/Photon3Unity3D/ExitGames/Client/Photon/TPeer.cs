namespace ExitGames.Client.Photon;

internal class TPeer : PeerBase
{
	internal static readonly byte[] tcpFramedMessageHead; //Field offset: 0x0
	internal static readonly byte[] tcpMsgHead; //Field offset: 0x8
	private Queue<byte[]> incomingList; //Field offset: 0x128
	internal List<byte[]> outgoingStream; //Field offset: 0x130
	private int lastPingResult; //Field offset: 0x138
	private byte[] pingRequest; //Field offset: 0x140
	internal byte[] messageHeader; //Field offset: 0x148
	protected internal bool DoFraming; //Field offset: 0x150

	private static TPeer() { }

	internal TPeer() { }

	internal override bool Connect(string serverAddress, string appID, object customData = null) { }

	internal override void Disconnect() { }

	internal override bool DispatchIncomingCommands() { }

	private void EnqueueInit(byte[] data) { }

	internal bool EnqueueMessageAsPayload(bool sendReliable, byte[] opMessage, byte channelId) { }

	internal override bool EnqueueOperation(Dictionary<byte, object> parameters, byte opCode, bool sendReliable, byte channelId, bool encrypt, EgMessageType messageType) { }

	internal override void FetchServerTimestamp() { }

	internal override void InitPeerBase() { }

	public override void OnConnect() { }

	private void ReadPingResult(byte[] inbuff) { }

	protected internal void ReadPingResult(OperationResponse operationResponse) { }

	internal override void ReceiveIncomingCommands(byte[] inbuff, int dataLength) { }

	internal override bool SendAcksOnly() { }

	internal void SendData(byte[] data, int length = -1) { }

	internal override bool SendOutgoingCommands() { }

	internal void SendPing() { }

	internal override byte[] SerializeOperationToMessage(byte opc, Dictionary<byte, object> parameters, EgMessageType messageType, bool encrypt) { }

	internal override void StopConnection() { }

}
